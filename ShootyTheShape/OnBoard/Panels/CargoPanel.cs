using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Moves items between the cargo hold and the ship's equipment slots, and uses repair kits.
/// </summary>
internal sealed class CargoPanel : ItemColumnsPanel
{
	public CargoPanel(ShipState ship, UiCanvas canvas, IInputService inputService, NotificationFeed notifications)
		: base(
			canvas,
			inputService,
			"[Click] Equip, unequip or use",
			ItemColumn.ForSlots(ship.Cargo, item => Use(ship, item, notifications)),
			new ItemColumn(() => "Equipped", () => GetEquipmentRows(ship), row => ship.TryUnequip(ship.Loadout.Slots[row])))
	{
	}

	private static void Use(ShipState ship, ItemInstance item, NotificationFeed notifications)
	{
		if (item.Definition.Category == ItemCategory.ShipPart)
		{
			notifications.Post("Ship parts are fitted at the Shipyard", Color.Orange);
			return;
		}

		if (item.Definition.Category == ItemCategory.Repair)
		{
			if (!ship.TryRepair(item))
			{
				notifications.Post("The hull is not damaged", Color.Orange);
			}

			return;
		}

		ship.TryEquip(item);
	}

	private static IReadOnlyList<ItemRow> GetEquipmentRows(ShipState ship)
	{
		return ship.Loadout.Slots.Select(slot => new ItemRow(slot.Item, slot.Name)).ToList();
	}
}
