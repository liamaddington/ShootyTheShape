using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Picks a stored decoration to place in the ship.
/// </summary>
internal sealed class DecorationPanel : ItemColumnsPanel
{
	public DecorationPanel(ShipState ship, DecorationTool decorationTool, UiCanvas canvas, IInputService inputService)
		: base(
			canvas,
			inputService,
			"[Click] Place",
			ItemColumn.ForStacks(ship.Decorations, decorationTool.BeginPlacing))
	{
	}
}
