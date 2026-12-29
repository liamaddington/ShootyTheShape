using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Entities.Player.Weapons.Enums;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Items;

/// <summary>
/// Every item in the game. Adding a definition here is all that is needed for it to start dropping.
/// </summary>
public sealed class ItemCatalog : IItemCatalog
{
	public const string PottedFern = "potted-fern";

	private readonly Dictionary<string, ItemDefinition> _definitions;

	public IReadOnlyCollection<ItemDefinition> Definitions => _definitions.Values;

	public ItemCatalog() : this(CreateDefaultDefinitions())
	{
	}

	public ItemCatalog(IEnumerable<ItemDefinition> definitions)
	{
		_definitions = definitions.ToDictionary(definition => definition.Id);
	}

	public ItemInstance Create(string itemId)
	{
		return new ItemInstance(_definitions[itemId]);
	}

	private static IEnumerable<ItemDefinition> CreateDefaultDefinitions()
	{
		yield return new ItemDefinition
		{
			Id = "plasma-overcharger",
			Name = "Plasma Overcharger",
			Description = "Overfills every plasma cell. Probably safe.",
			Rarity = ItemRarity.Uncommon,
			Slot = EquipmentSlotType.WeaponModule,
			Modifiers = new[] { new StatModifier(StatType.WeaponDamage, .5f, WeaponName.HomingPlasmaBurstCannon) }
		};

		yield return new ItemDefinition
		{
			Id = "plasma-coolant",
			Name = "Plasma Coolant Loop",
			Description = "Keeps the plasma cannon cold enough to fire faster.",
			Rarity = ItemRarity.Common,
			Slot = EquipmentSlotType.WeaponModule,
			Modifiers = new[] { new StatModifier(StatType.WeaponFireRate, .25f, WeaponName.HomingPlasmaBurstCannon) }
		};

		yield return new ItemDefinition
		{
			Id = "plasma-accelerator",
			Name = "Plasma Accelerator",
			Description = "Plasma bolts chase their target harder.",
			Rarity = ItemRarity.Common,
			Slot = EquipmentSlotType.WeaponModule,
			Modifiers = new[] { new StatModifier(StatType.WeaponShotSpeed, .4f, WeaponName.HomingPlasmaBurstCannon) }
		};

		yield return new ItemDefinition
		{
			Id = "heavy-rounds",
			Name = "Heavy Rounds",
			Description = "Twice the mass, twice the hole.",
			Rarity = ItemRarity.Uncommon,
			Slot = EquipmentSlotType.WeaponModule,
			Modifiers = new[] { new StatModifier(StatType.WeaponDamage, 1f, WeaponName.BasicShot) }
		};

		yield return new ItemDefinition
		{
			Id = "ion-thrusters",
			Name = "Ion Thrusters",
			Description = "Outrun your problems, if not the end of everything.",
			Rarity = ItemRarity.Rare,
			Slot = EquipmentSlotType.Engine,
			Modifiers = new[] { new StatModifier(StatType.ShipSpeed, .3f) }
		};

		yield return new ItemDefinition
		{
			Id = "unstable-core",
			Name = "Unstable Core",
			Description = "Doubles all weapon damage. Too volatile for the vault.",
			Rarity = ItemRarity.Epic,
			Slot = EquipmentSlotType.Reactor,
			CanPersist = false,
			Modifiers = new[] { new StatModifier(StatType.WeaponDamage, 1f) }
		};

		yield return new ItemDefinition
		{
			Id = PottedFern,
			Name = "Potted Fern",
			Description = "The last fern in the universe. Again.",
			Category = ItemCategory.Decoration,
			Rarity = ItemRarity.Common,
			Shape = PlaceholderShape.Circle,
			Tint = Color.ForestGreen
		};

		yield return new ItemDefinition
		{
			Id = "lava-lamp",
			Name = "Lava Lamp",
			Description = "Smells faintly of plasma.",
			Category = ItemCategory.Decoration,
			Rarity = ItemRarity.Uncommon,
			Shape = PlaceholderShape.Diamond,
			Tint = Color.OrangeRed
		};

		yield return new ItemDefinition
		{
			Id = "orbital-rug",
			Name = "Orbital Rug",
			Description = "Really ties the ship together.",
			Category = ItemCategory.Decoration,
			Rarity = ItemRarity.Rare,
			Shape = PlaceholderShape.Ring,
			Tint = Color.MediumPurple
		};
	}
}
