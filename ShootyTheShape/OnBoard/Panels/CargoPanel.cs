using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Equips items from the cargo hold and picks decorations to place.
/// </summary>
internal sealed class CargoPanel : ItemTransferPanel
{
	protected override string OtherTitle => "Equipped";
	protected override string Hint => "[Click] Equip / unequip, or place a decoration";

	/// <summary>Raised when the player chooses a decoration to place.</summary>
	public event Action<ItemInstance> DecorationChosen;

	public CargoPanel(ShipState ship, UiCanvas canvas, IInputService inputService)
		: base(ship, canvas, inputService)
	{
	}

	protected override IReadOnlyList<ItemRow> GetOtherRows()
	{
		return Ship.Loadout.Slots.Select(slot => new ItemRow(slot.Item, slot.Name)).ToList();
	}

	protected override void OnCargoItemClicked(ItemInstance item)
	{
		if (item.Definition.Category == ItemCategory.Decoration)
		{
			DecorationChosen?.Invoke(item);
			return;
		}

		Ship.TryEquip(item);
	}

	protected override void OnOtherRowClicked(int row)
	{
		Ship.TryUnequip(Ship.Loadout.Slots[row]);
	}
}
