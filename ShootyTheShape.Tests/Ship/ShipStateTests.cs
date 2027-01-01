using System;
using System.Linq;
using Microsoft.Xna.Framework;
using ShootyTheShape.Entities.Player.Weapons.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.OnBoard;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.Universe;
using Xunit;

namespace ShootyTheShape.Tests.Ship;

public class ShipStateTests
{
	private static readonly Point FloorTile = new Point(1, 3);

	private ItemCatalog _catalog { get; } = new(new Random(1));
	private ShipLoadout _loadout { get; } = new();
	private ShipHull _hull { get; } = new();
	private ShipInterior _interior { get; }
	private ShipState _ship { get; }

	public ShipStateTests()
	{
		_interior = new ShipInterior(_hull);
		_ship = new ShipState(new RogueLikeSettings(), _loadout, _hull, _interior);
	}

	[Fact]
	public void EquippedModuleOnlyAffectsItsOwnWeapon()
	{
		var stats = new ShipStats(new[] { _loadout });

		_ship.TryEquip(AddToShip("plasma-overcharger"));

		Assert.Equal(1.5f, stats.GetMultiplier(StatType.WeaponDamage, WeaponName.HomingPlasmaBurstCannon));
		Assert.Equal(1f, stats.GetMultiplier(StatType.WeaponDamage, WeaponName.BasicShot));
		Assert.Equal(1f, stats.GetMultiplier(StatType.WeaponFireRate, WeaponName.HomingPlasmaBurstCannon));
	}

	[Fact]
	public void BonusesAddTogetherAndStopWhenUnequipped()
	{
		var stats = new ShipStats(new[] { _loadout });
		_ship.TryEquip(AddToShip("plasma-overcharger"));
		_ship.TryEquip(AddToShip("unstable-core"));

		Assert.Equal(2.5f, stats.GetMultiplier(StatType.WeaponDamage, WeaponName.HomingPlasmaBurstCannon));
		Assert.Equal(2f, stats.GetMultiplier(StatType.WeaponDamage, WeaponName.BasicShot));

		foreach (EquipmentSlot slot in _loadout.Slots)
		{
			_ship.TryUnequip(slot);
		}

		Assert.Equal(1f, stats.GetMultiplier(StatType.WeaponDamage, WeaponName.HomingPlasmaBurstCannon));
	}

	[Fact]
	public void CrewProficienciesAffectTheShip()
	{
		var crew = new CrewMember(_interior);
		var stats = new ShipStats(new IStatModifierSource[] { _loadout, crew });

		crew.Proficiencies.Add(new Proficiency("Pilot", "Flies fast", new[] { new StatModifier(StatType.ShipSpeed, .1f) }));

		Assert.Equal(1.1f, stats.GetMultiplier(StatType.ShipSpeed));
	}

	[Fact]
	public void EquippingWithEverythingFullSwapsItemsWithoutLosingAny()
	{
		_ship.TryEquip(AddToShip("heavy-rounds"));
		_ship.TryEquip(AddToShip("heavy-rounds"));
		ItemInstance replacement = AddToShip("plasma-coolant");

		while (!_ship.Cargo.IsFull)
		{
			AddToShip("plasma-accelerator");
		}

		Assert.True(_ship.TryEquip(replacement));
		Assert.Contains(_loadout.Slots, slot => slot.Item == replacement);
		Assert.True(_ship.Cargo.IsFull);
		Assert.Single(_ship.Cargo.Items, item => item.Definition.Id == "heavy-rounds");
	}

	[Fact]
	public void UnequippingWithAFullCargoHoldKeepsTheItemEquipped()
	{
		ItemInstance item = AddToShip("ion-thrusters");
		_ship.TryEquip(item);

		while (!_ship.Cargo.IsFull)
		{
			AddToShip("plasma-accelerator");
		}

		EquipmentSlot engine = _loadout.Slots.Single(slot => slot.Type == EquipmentSlotType.Engine);

		Assert.False(_ship.TryUnequip(engine));
		Assert.Same(item, engine.Item);
	}

	[Fact]
	public void DecorationsCanBePlacedAndPickedUp()
	{
		ItemInstance fern = AddToShip(ItemCatalog.PottedFern);

		Assert.True(_ship.TryPlaceDecoration(fern, FloorTile));
		Assert.Empty(_ship.Decorations.Items);
		Assert.Same(fern, _ship.Decor.Placements[FloorTile]);

		Assert.True(_ship.TryPickUpDecoration(FloorTile));
		Assert.Same(fern, Assert.Single(_ship.Decorations.Items));
		Assert.Empty(_ship.Decor.Placements);
	}

	[Fact]
	public void DecorationsCannotGoOutsideOnStationsOrOnEachOther()
	{
		ItemInstance fern = AddToShip(ItemCatalog.PottedFern);
		_ship.TryPlaceDecoration(AddToShip("lava-lamp"), FloorTile);

		Assert.False(_ship.TryPlaceDecoration(fern, FloorTile));
		Assert.False(_ship.TryPlaceDecoration(fern, new Point(-8, -8)));
		Assert.False(_ship.TryPlaceDecoration(fern, _interior.Stations[0].Tiles.Location));
		Assert.Contains(fern, _ship.Decorations.Items);
	}

	[Fact]
	public void EquipmentCannotBePlacedAsADecoration()
	{
		ItemInstance item = AddToShip("ion-thrusters");

		Assert.False(_ship.TryPlaceDecoration(item, FloorTile));
		Assert.Contains(item, _ship.Cargo.Items);
	}

	[Fact]
	public void DecorationsAreUnlimitedAndDoNotUseCargoSpace()
	{
		for (int i = 0; i < 500; i++)
		{
			AddToShip("lava-lamp");
		}

		Assert.Equal(500, _ship.Decorations.Items.Count);
		Assert.Empty(_ship.Cargo.Items);
	}

	[Fact]
	public void DecorationsCanStillBeCollectedWhenTheCargoHoldIsFull()
	{
		while (!_ship.Cargo.IsFull)
		{
			AddToShip("plasma-accelerator");
		}

		Assert.True(_ship.CanStore(_catalog.Create("lava-lamp")));
		Assert.False(_ship.CanStore(_catalog.Create("heavy-rounds")));
		Assert.False(_ship.TryStore(_catalog.Create("heavy-rounds")));
	}

	[Fact]
	public void VaultSpaceIsNotWastedOnDecorations()
	{
		ItemInstance lamp = AddToShip("lava-lamp");

		Assert.False(_ship.Decorations.TryMoveTo(_ship.Vault, lamp));
		Assert.Contains(lamp, _ship.Decorations.Items);
	}

	[Fact]
	public void VaultRejectsItemsWhichCannotPersist()
	{
		ItemInstance core = AddToShip("unstable-core");

		Assert.False(_ship.Cargo.TryMoveTo(_ship.Vault, core));
		Assert.Contains(core, _ship.Cargo.Items);
	}

	[Fact]
	public void RepairKitsAreOnlyUsedUpWhenTheHullIsDamaged()
	{
		ItemInstance kit = AddToShip("patch-kit");

		Assert.False(_ship.TryRepair(kit));
		Assert.Contains(kit, _ship.Cargo.Items);

		_ship.Defences.TakeDamage(ShipDefences.MaximumShield + 40);

		Assert.True(_ship.TryRepair(kit));
		Assert.Equal(85, _ship.Defences.Health);
		Assert.Empty(_ship.Cargo.Items);
		Assert.False(_ship.TryRepair(kit));
	}

	[Theory]
	[InlineData(10, "patch-kit")]
	[InlineData(60, "hull-welder")]
	[InlineData(99, "hull-welder")]
	public void RepairsPreferTheStrongestKitThatIsNotWasted(float healthLost, string expectedKit)
	{
		AddToShip("nanite-swarm");
		AddToShip("patch-kit");
		AddToShip("hull-welder");
		AddToShip("heavy-rounds");
		_ship.Defences.TakeDamage(ShipDefences.MaximumShield + healthLost);

		Assert.Equal(expectedKit, _ship.FindRepairKit().Definition.Id);
	}

	[Fact]
	public void NewIterationRestoresTheShip()
	{
		_ship.Defences.TakeDamage(1000);

		_ship.ResetForNewIteration();

		Assert.False(_ship.Defences.IsDestroyed);
		Assert.False(_ship.Defences.IsDamaged);
	}

	private ItemInstance AddToShip(string itemId)
	{
		ItemInstance item = _catalog.Create(itemId);
		Assert.True(_ship.TryStore(item));
		return item;
	}
}
