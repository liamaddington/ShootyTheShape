using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Ship;

/// <summary>
/// The items currently equipped to the ship.
/// </summary>
public sealed class ShipLoadout : IStatModifierSource
{
	public IReadOnlyList<EquipmentSlot> Slots { get; } = new[]
	{
		new EquipmentSlot("Weapon Module 1", EquipmentSlotType.WeaponModule),
		new EquipmentSlot("Weapon Module 2", EquipmentSlotType.WeaponModule),
		new EquipmentSlot("Engine", EquipmentSlotType.Engine),
		new EquipmentSlot("Reactor", EquipmentSlotType.Reactor)
	};

	public IEnumerable<StatModifier> Modifiers => Slots
		.Where(slot => !slot.IsEmpty)
		.SelectMany(slot => slot.Item.Definition.Modifiers);

	/// <summary>Finds where an item would be equipped, preferring an empty slot over replacing another item.</summary>
	/// <returns>The slot, or null when the item cannot be equipped.</returns>
	public EquipmentSlot FindSlotFor(ItemInstance item)
	{
		return Slots
			.Where(slot => slot.Accepts(item))
			.OrderByDescending(slot => slot.IsEmpty)
			.FirstOrDefault();
	}

	public void Clear()
	{
		foreach (EquipmentSlot slot in Slots)
		{
			slot.Item = null;
		}
	}
}
