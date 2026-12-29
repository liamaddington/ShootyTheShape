using ShootyTheShape.Items;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Moves items in and out of the storage which survives the universe collapsing.
/// </summary>
internal sealed class VaultPanel : ItemColumnsPanel
{
	public VaultPanel(ShipState ship, UiCanvas canvas, IInputService inputService, NotificationFeed notifications)
		: base(
			canvas,
			inputService,
			"[Click] Store / withdraw. Vault items survive the collapse",
			ItemColumn.ForSlots(ship.Cargo, item => Store(ship, item, notifications)),
			ItemColumn.ForSlots(ship.Vault, item => Withdraw(ship, item, notifications)))
	{
	}

	private static void Store(ShipState ship, ItemInstance item, NotificationFeed notifications)
	{
		if (ship.Cargo.TryMoveTo(ship.Vault, item))
		{
			return;
		}

		string reason = ship.Vault.Accepts(item) ? "The vault is full" : $"The vault rejects the {item.Definition.Name}";
		notifications.Post(reason, Color.Orange);
	}

	private static void Withdraw(ShipState ship, ItemInstance item, NotificationFeed notifications)
	{
		if (!ship.Vault.TryMoveTo(ship.Cargo, item))
		{
			notifications.Post("Cargo hold full", Color.Orange);
		}
	}
}
