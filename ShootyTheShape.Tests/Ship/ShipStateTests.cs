using System.Linq;
using Microsoft.Xna.Framework;
using ShootyTheShape.Entities.Player.Weapons.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.OnBoard;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.Universe;
using Xunit;

namespace ShootyTheShape.Tests.Ship;

public class ShipStateTests
{
	private static readonly Point FloorTile = new Point(5, 5);

	private ItemCatalog _catalog { get; } = new();
	private ShipLoadout _loadout { get; } = new();
	private ShipInterior _interior { get; } = new();
	private ShipState _ship { get; }

	public ShipStateTests()
	{
		_ship = new ShipState(new RogueLikeSettings(), _loadout, _interior);
	}

	[Fact]
	public void EquippedModuleOnlyAffectsItsOwnWeapon()
	{
		var stats = new ShipStats(new[] { _loadout });

		_ship.TryEquip(AddToCargo("plasma-overcharger"));

		Assert.Equal(1.5f, stats.GetMultiplier(StatType.WeaponDamage, WeaponName.HomingPlasmaBurstCannon));
		Assert.Equal(1f, stats.GetMultiplier(StatType.WeaponDamage, WeaponName.BasicShot));
		Assert.Equal(1f, stats.GetMultiplier(StatType.WeaponFireRate, WeaponName.HomingPlasmaBurstCannon));
	}

	[Fact]
	public void BonusesAddTogetherAndStopWhenUnequipped()
	{
		var stats = new ShipStats(new[] { _loadout });
		_ship.TryEquip(AddToCargo("plasma-overcharger"));
		_ship.TryEquip(AddToCargo("unstable-core"));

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
		_ship.TryEquip(AddToCargo("heavy-rounds"));
		_ship.TryEquip(AddToCargo("heavy-rounds"));
		ItemInstance replacement = AddToCargo("plasma-coolant");

		while (!_ship.Cargo.IsFull)
		{
			AddToCargo("lava-lamp");
		}

		Assert.True(_ship.TryEquip(replacement));
		Assert.Contains(_loadout.Slots, slot => slot.Item == replacement);
		Assert.True(_ship.Cargo.IsFull);
		Assert.Single(_ship.Cargo.Items, item => item.Definition.Id == "heavy-rounds");
	}

	[Fact]
	public void UnequippingWithAFullCargoHoldKeepsTheItemEquipped()
	{
		ItemInstance item = AddToCargo("ion-thrusters");
		_ship.TryEquip(item);

		while (!_ship.Cargo.IsFull)
		{
			AddToCargo("lava-lamp");
		}

		EquipmentSlot engine = _loadout.Slots.Single(slot => slot.Type == EquipmentSlotType.Engine);

		Assert.False(_ship.TryUnequip(engine));
		Assert.Same(item, engine.Item);
	}

	[Fact]
	public void DecorationsCanBePlacedAndPickedUp()
	{
		ItemInstance fern = AddToCargo(ItemCatalog.PottedFern);

		Assert.True(_ship.TryPlaceDecoration(fern, FloorTile));
		Assert.Empty(_ship.Cargo.Items);
		Assert.Same(fern, _ship.Decor.Placements[FloorTile]);

		Assert.True(_ship.TryPickUpDecoration(FloorTile));
		Assert.Same(fern, Assert.Single(_ship.Cargo.Items));
		Assert.Empty(_ship.Decor.Placements);
	}

	[Fact]
	public void DecorationsCannotGoOutsideOnStationsOrOnEachOther()
	{
		ItemInstance fern = AddToCargo(ItemCatalog.PottedFern);
		_ship.TryPlaceDecoration(AddToCargo("lava-lamp"), FloorTile);

		Assert.False(_ship.TryPlaceDecoration(fern, FloorTile));
		Assert.False(_ship.TryPlaceDecoration(fern, new Point(-1, 0)));
		Assert.False(_ship.TryPlaceDecoration(fern, _interior.Stations[0].Tiles.Location));
		Assert.Contains(fern, _ship.Cargo.Items);
	}

	[Fact]
	public void EquipmentCannotBePlacedAsADecoration()
	{
		ItemInstance item = AddToCargo("ion-thrusters");

		Assert.False(_ship.TryPlaceDecoration(item, FloorTile));
		Assert.Contains(item, _ship.Cargo.Items);
	}

	[Fact]
	public void VaultRejectsItemsWhichCannotPersist()
	{
		ItemInstance core = AddToCargo("unstable-core");

		Assert.False(_ship.Cargo.TryMoveTo(_ship.Vault, core));
		Assert.Contains(core, _ship.Cargo.Items);
	}

	private ItemInstance AddToCargo(string itemId)
	{
		ItemInstance item = _catalog.Create(itemId);
		Assert.True(_ship.Cargo.TryAdd(item));
		return item;
	}
}
