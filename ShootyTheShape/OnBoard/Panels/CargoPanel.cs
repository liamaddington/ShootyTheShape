using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Moves items between the cargo hold and the ship's equipment slots.
/// </summary>
internal sealed class CargoPanel : ItemColumnsPanel
{
	public CargoPanel(ShipState ship, UiCanvas canvas, IInputService inputService)
		: base(
			canvas,
			inputService,
			"[Click] Equip / unequip",
			ItemColumn.ForSlots(ship.Cargo, item => ship.TryEquip(item)),
			new ItemColumn(() => "Equipped", () => GetEquipmentRows(ship), row => ship.TryUnequip(ship.Loadout.Slots[row])))
	{
	}

	private static IReadOnlyList<ItemRow> GetEquipmentRows(ShipState ship)
	{
		return ship.Loadout.Slots.Select(slot => new ItemRow(slot.Item, slot.Name)).ToList();
	}
}
