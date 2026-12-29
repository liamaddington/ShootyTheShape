using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;

namespace ShootyTheShape.Ship;

public sealed class EquipmentSlot
{
	public string Name { get; }
	public EquipmentSlotType Type { get; }
	public ItemInstance Item { get; internal set; }
	public bool IsEmpty => Item == null;

	public EquipmentSlot(string name, EquipmentSlotType type)
	{
		Name = name;
		Type = type;
	}

	public bool Accepts(ItemInstance item)
	{
		return item.Definition.Category == ItemCategory.Equipment && item.Definition.Slot == Type;
	}
}
