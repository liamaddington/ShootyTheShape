using System;
using System.Collections.Generic;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Items;

/// <summary>
/// Describes a kind of item. The copies the player owns are <see cref="ItemInstance"/>s.
/// </summary>
public sealed class ItemDefinition
{
	public string Id { get; init; }
	public string Name { get; init; }
	public string Description { get; init; }
	public ItemCategory Category { get; init; }
	public ItemRarity Rarity { get; init; }

	/// <summary>The slot this item fits in. Only used by <see cref="ItemCategory.Equipment"/>.</summary>
	public EquipmentSlotType Slot { get; init; }

	/// <summary>What this item looks like on the ship. Only used by <see cref="ItemCategory.ShipPart"/>.</summary>
	public ShipPart Part { get; init; }

	/// <summary>The stat a ship part's blocks are most likely to have.</summary>
	public StatType? FavouredStat { get; init; }

	public IReadOnlyList<StatModifier> Modifiers { get; init; } = Array.Empty<StatModifier>();

	/// <summary>The hull health restored by using this up. Only used by <see cref="ItemCategory.Repair"/>.</summary>
	public float RepairAmount { get; init; }

	/// <summary>How many times more likely this is to drop than other items of the same rarity.</summary>
	public int DropWeight { get; init; } = 1;

	/// <summary>Whether the item can be placed in the vault and so survive the universe collapsing.</summary>
	public bool CanPersist { get; init; } = true;

	//Placeholder visuals until items have their own art
	public PlaceholderShape Shape { get; init; } = PlaceholderShape.Diamond;
	public Color Tint { get; init; } = Color.White;
}
