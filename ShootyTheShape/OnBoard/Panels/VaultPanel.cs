using System.Collections.Generic;
using ShootyTheShape.Items;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Moves items in and out of the storage which survives the universe collapsing.
/// </summary>
internal sealed class VaultPanel : ItemTransferPanel
{
	private readonly NotificationFeed _notifications;

	protected override string OtherTitle => DescribeContainer(Ship.Vault);
	protected override string Hint => "[Click] Store / withdraw. Vault items survive the collapse";

	public VaultPanel(ShipState ship, UiCanvas canvas, IInputService inputService, NotificationFeed notifications)
		: base(ship, canvas, inputService)
	{
		_notifications = notifications;
	}

	protected override IReadOnlyList<ItemRow> GetOtherRows()
	{
		return GetContainerRows(Ship.Vault);
	}

	protected override void OnCargoItemClicked(ItemInstance item)
	{
		if (Ship.Cargo.TryMoveTo(Ship.Vault, item))
		{
			return;
		}

		string reason = Ship.Vault.Accepts(item) ? "The vault is full" : $"The vault rejects the {item.Definition.Name}";
		_notifications.Post(reason, Color.Orange);
	}

	protected override void OnOtherRowClicked(int row)
	{
		if (row < Ship.Vault.Items.Count)
		{
			Ship.Vault.TryMoveTo(Ship.Cargo, Ship.Vault.Items[row]);
		}
	}
}
