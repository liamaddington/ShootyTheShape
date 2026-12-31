using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Entities.Player.Weapons.Enums;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Hull;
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
		return CreateEquipment().Concat(CreateShipParts()).Concat(CreateRepairKits()).Concat(CreateDecorations());
	}

	private static IEnumerable<ItemDefinition> CreateShipParts()
	{
		yield return new ItemDefinition
		{
			Id = "needle-cockpit",
			Name = "Needle Cockpit",
			Description = "All nose. Shots leave it in a hurry.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Common,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(214, 186, 110),
			Modifiers = new[]
			{
				new StatModifier(StatType.WeaponShotSpeed, .25f)
			},
			Part = new ShipPart(
				HullSegment.Cockpit,
				new Color(214, 186, 110),
				"..##..",
				"..##..",
				"..##..",
				"..##..",
				"..oo..",
				".=oo=.",
				".####.",
				"######")
		};

		yield return new ItemDefinition
		{
			Id = "gunner-cockpit",
			Name = "Gunner Cockpit",
			Description = "More triggers than windows.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Uncommon,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(150, 120, 90),
			Modifiers = new[]
			{
				new StatModifier(StatType.WeaponFireRate, .3f),
				new StatModifier(StatType.ShipSpeed, -.1f)
			},
			Part = new ShipPart(
				HullSegment.Cockpit,
				new Color(150, 120, 90),
				"=....=",
				"=.oo.=",
				"=#oo#=",
				"##oo##",
				"######")
		};

		yield return new ItemDefinition
		{
			Id = "command-canopy",
			Name = "Command Canopy",
			Description = "You can see exactly where to hit them.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Rare,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(120, 90, 170),
			Modifiers = new[]
			{
				new StatModifier(StatType.WeaponDamage, .3f)
			},
			Part = new ShipPart(
				HullSegment.Cockpit,
				new Color(120, 90, 170),
				"..##..",
				".#oo#.",
				".oooo.",
				"#oooo#",
				"#oooo#",
				"######")
		};

		yield return new ItemDefinition
		{
			Id = "swept-wing",
			Name = "Swept Wing",
			Description = "Leans into the turns for you.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Common,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(110, 170, 130),
			Modifiers = new[]
			{
				new StatModifier(StatType.ShipHandling, .1f),
				new StatModifier(StatType.ShipSpeed, .05f)
			},
			Part = new ShipPart(
				HullSegment.Wing,
				new Color(110, 170, 130),
				"........",
				"........",
				"......##",
				".....=##",
				".....###",
				"....####",
				"..=#####",
				".#######",
				"####....",
				"##......")
		};

		yield return new ItemDefinition
		{
			Id = "gun-wing",
			Name = "Gun Wing",
			Description = "Mostly gun, some wing.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Uncommon,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(170, 90, 80),
			Modifiers = new[]
			{
				new StatModifier(StatType.WeaponDamage, .2f),
				new StatModifier(StatType.ShipHandling, -.05f)
			},
			Part = new ShipPart(
				HullSegment.Wing,
				new Color(170, 90, 80),
				"=..=..",
				"#..###",
				"######",
				"######",
				"######",
				"######",
				"....##",
				"......")
		};

		yield return new ItemDefinition
		{
			Id = "razor-wing",
			Name = "Razor Wing",
			Description = "Points forwards, which is asking for trouble.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Rare,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(70, 78, 100),
			Modifiers = new[]
			{
				new StatModifier(StatType.ShipHandling, .25f)
			},
			Part = new ShipPart(
				HullSegment.Wing,
				new Color(70, 78, 100),
				"##......",
				"=##.....",
				".=###.##",
				"..######",
				"...#####",
				"....####",
				".....###",
				"......##",
				"........",
				"........")
		};

		yield return new ItemDefinition
		{
			Id = "twin-thrusters",
			Name = "Twin Thrusters",
			Description = "Two engines are better than one.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Common,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(200, 140, 80),
			Modifiers = new[]
			{
				new StatModifier(StatType.ShipSpeed, .15f)
			},
			Part = new ShipPart(
				HullSegment.EngineBay,
				new Color(200, 140, 80),
				"######",
				"######",
				"##..##",
				"==..==",
				"**..**")
		};

		yield return new ItemDefinition
		{
			Id = "freight-engine",
			Name = "Freight Engine",
			Description = "Built to haul moons. Corners are optional.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Uncommon,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(140, 130, 60),
			Modifiers = new[]
			{
				new StatModifier(StatType.ShipSpeed, .35f),
				new StatModifier(StatType.ShipHandling, -.15f)
			},
			Part = new ShipPart(
				HullSegment.EngineBay,
				new Color(140, 130, 60),
				"######",
				"######",
				"##==##",
				"######",
				"=****=",
				".****.")
		};

		yield return new ItemDefinition
		{
			Id = "vector-engine",
			Name = "Vector Engine",
			Description = "Pushes in whichever direction you had in mind.",
			Category = ItemCategory.ShipPart,
			Rarity = ItemRarity.Rare,
			Shape = PlaceholderShape.Brick,
			Tint = new Color(80, 150, 170),
			Modifiers = new[]
			{
				new StatModifier(StatType.ShipSpeed, .2f),
				new StatModifier(StatType.ShipHandling, .2f)
			},
			Part = new ShipPart(
				HullSegment.EngineBay,
				new Color(80, 150, 170),
				"######",
				"######",
				"=####=",
				"*#==#*",
				"*.**.*")
		};
	}

	private static IEnumerable<ItemDefinition> CreateEquipment()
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
	}

	private static IEnumerable<ItemDefinition> CreateRepairKits()
	{
		yield return new ItemDefinition
		{
			Id = "patch-kit",
			Name = "Patch Kit",
			Description = "Holes are only a problem while you can see through them.",
			Category = ItemCategory.Repair,
			Rarity = ItemRarity.Common,
			RepairAmount = 25,
			DropWeight = 3,
			Shape = PlaceholderShape.Cross,
			Tint = Color.LightGreen
		};

		yield return new ItemDefinition
		{
			Id = "hull-welder",
			Name = "Hull Welder",
			Description = "Turns two broken things into one working thing.",
			Category = ItemCategory.Repair,
			Rarity = ItemRarity.Uncommon,
			RepairAmount = 50,
			DropWeight = 2,
			Shape = PlaceholderShape.Cross,
			Tint = Color.MediumSeaGreen
		};

		yield return new ItemDefinition
		{
			Id = "nanite-swarm",
			Name = "Nanite Swarm",
			Description = "Rebuilds the entire hull, then politely switches off.",
			Category = ItemCategory.Repair,
			Rarity = ItemRarity.Rare,
			RepairAmount = 100,
			DropWeight = 1,
			Shape = PlaceholderShape.Cross,
			Tint = Color.SpringGreen
		};
	}

	private static IEnumerable<ItemDefinition> CreateDecorations()
	{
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
