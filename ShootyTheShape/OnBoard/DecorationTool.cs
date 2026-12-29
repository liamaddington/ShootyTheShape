using ShootyTheShape.Items;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// Places and picks up decorations using the mouse.
/// </summary>
internal sealed class DecorationTool
{
	private readonly ShipState _ship;
	private readonly ShipInteriorView _view;
	private readonly IInputService _inputService;

	private ItemInstance heldItem;

	private Point HoveredTile => _view.GetTileAt(_inputService.MousePosition);

	public bool IsPlacing => heldItem != null;

	public DecorationTool(ShipState ship, ShipInteriorView view, IInputService inputService)
	{
		_ship = ship;
		_view = view;
		_inputService = inputService;
	}

	public void BeginPlacing(ItemInstance item)
	{
		heldItem = item;
	}

	public void Cancel()
	{
		heldItem = null;
	}

	public void Update()
	{
		if (IsPlacing)
		{
			UpdatePlacement();
		}
		else if (_inputService.SecondaryFirePressed())
		{
			_ship.TryPickUpDecoration(HoveredTile);
		}
	}

	public void Draw()
	{
		if (IsPlacing)
		{
			_view.DrawPlacementPreview(HoveredTile, heldItem, _ship.Decor.CanPlaceAt(HoveredTile));
		}
		else if (_ship.Decor.Placements.ContainsKey(HoveredTile))
		{
			_view.HighlightTile(HoveredTile);
		}
	}

	private void UpdatePlacement()
	{
		bool wasPlaced = _inputService.PrimaryFirePressed() && _ship.TryPlaceDecoration(heldItem, HoveredTile);

		if (wasPlaced || _inputService.SecondaryFirePressed())
		{
			Cancel();
		}
	}
}
