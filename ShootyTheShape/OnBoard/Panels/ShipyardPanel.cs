using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Builds the ship by picking up parts from the cargo hold and attaching them to the core.
/// </summary>
internal sealed class ShipyardPanel : IShipPanel
{
	private const int Padding = 40;

	private static readonly Rectangle Bounds = new Rectangle(100, 130, 1720, 830);

	private readonly ShipState _ship;
	private readonly UiCanvas _canvas;
	private readonly IInputService _inputService;
	private readonly NotificationFeed _notifications;
	private readonly ItemListView _partsView;
	private readonly ItemListView _slotsView;
	private readonly ShipBlueprintView _blueprintView;
	private readonly ItemDetailsView _detailsView;

	private ItemInstance heldPart;

	private IReadOnlyList<ItemInstance> Parts => _ship.Cargo.Items
		.Where(item => item.Definition.Category == ItemCategory.ShipPart)
		.ToList();

	public ShipyardPanel(ShipState ship, UiCanvas canvas, IInputService inputService, NotificationFeed notifications)
	{
		_ship = ship;
		_canvas = canvas;
		_inputService = inputService;
		_notifications = notifications;

		int top = Bounds.Top + Padding;
		_partsView = new ItemListView(canvas, new Rectangle(Bounds.Left + Padding, top, 500, 620));
		_blueprintView = new ShipBlueprintView(canvas, ship.Hull, new Point(Bounds.Left + 575, top));
		_slotsView = new ItemListView(canvas, new Rectangle(Bounds.Right - Padding - 480, top, 480, 620));
		_detailsView = new ItemDetailsView(canvas);
	}

	public void Open()
	{
		heldPart = null;
	}

	public void Update()
	{
		if (_inputService.SecondaryFirePressed())
		{
			heldPart = null;
		}

		if (!_inputService.PrimaryFirePressed())
		{
			return;
		}

		ItemInstance clickedPart = GetHoveredPart();
		HullSlot clickedSlot = GetHoveredSlot();

		if (clickedPart != null)
		{
			heldPart = clickedPart;
		}
		else if (clickedSlot != null)
		{
			ClickSlot(clickedSlot);
		}
	}

	public void Draw()
	{
		_canvas.Fill(UiCanvas.ScreenBounds, Color.Black * .5f);
		_canvas.Fill(Bounds, new Color(18, 22, 34));
		_canvas.Outline(Bounds, Color.SlateGray, 3);

		HullSlot hoveredSlot = GetHoveredSlot();
		ItemInstance hoveredPart = GetHoveredPart();

		DrawParts(hoveredPart);
		DrawBlueprint(hoveredSlot);
		DrawSlots(hoveredSlot);
		DrawFooter(hoveredPart, hoveredSlot);
	}

	private void ClickSlot(HullSlot slot)
	{
		int storedDecorations = _ship.Decorations.Items.Count;
		ChangePart(slot);
		int returnedDecorations = _ship.Decorations.Items.Count - storedDecorations;

		if (returnedDecorations > 0)
		{
			_notifications.Post($"Decorations returned to storage: {returnedDecorations}", Color.White);
		}
	}

	private void ChangePart(HullSlot slot)
	{
		if (heldPart != null)
		{
			if (_ship.TryFitPart(heldPart, slot))
			{
				heldPart = null;
			}
		}
		else if (!slot.IsStandard && !_ship.TryRemovePart(slot))
		{
			_notifications.Post("Cargo hold full", Color.Orange);
		}
	}

	private ItemInstance GetHoveredPart()
	{
		IReadOnlyList<ItemInstance> parts = Parts;
		int row = _partsView.GetRowAt(_inputService.MousePosition, parts.Count);
		return row < 0 ? null : parts[row];
	}

	private HullSlot GetHoveredSlot()
	{
		int row = _slotsView.GetRowAt(_inputService.MousePosition, _ship.Hull.Slots.Count);
		return row < 0 ? _blueprintView.GetSlotAt(_inputService.MousePosition) : _ship.Hull.Slots[row];
	}

	private void DrawParts(ItemInstance hoveredPart)
	{
		List<ItemInstance> parts = Parts.ToList();
		List<ItemRow> rows = parts
			.Select(part => new ItemRow(part, part == heldPart ? "Holding" : part.Definition.Part.Segment.GetName()))
			.ToList();

		if (rows.Count == 0)
		{
			rows.Add(new ItemRow(null, "Enemies drop ship parts"));
		}

		_partsView.Draw("Parts in cargo", rows, parts.IndexOf(hoveredPart));
	}

	private void DrawBlueprint(HullSlot hoveredSlot)
	{
		if (heldPart == null)
		{
			_blueprintView.Draw();

			if (hoveredSlot != null)
			{
				_blueprintView.Highlight(hoveredSlot, Color.White);
			}

			return;
		}

		HullSlot previewSlot = hoveredSlot != null && hoveredSlot.Accepts(heldPart) ? hoveredSlot : null;
		_blueprintView.Draw(previewSlot, heldPart.Definition.Part);

		foreach (HullSlot slot in _ship.Hull.Slots.Where(slot => slot.Accepts(heldPart)))
		{
			_blueprintView.Highlight(slot, slot == previewSlot ? Color.White : Color.LimeGreen);
		}
	}

	private void DrawSlots(HullSlot hoveredSlot)
	{
		List<HullSlot> slots = _ship.Hull.Slots.ToList();
		List<ItemRow> rows = slots
			.Select(slot => new ItemRow(slot.Item, slot.IsStandard ? $"{slot.Name}: standard" : slot.Name))
			.ToList();

		_slotsView.Draw("Fitted", rows, slots.IndexOf(hoveredSlot));
	}

	private void DrawFooter(ItemInstance hoveredPart, HullSlot hoveredSlot)
	{
		var position = new Vector2(Bounds.Left + Padding, Bounds.Bottom - 150);
		ItemInstance item = hoveredPart ?? heldPart ?? hoveredSlot?.Item;

		if (item != null)
		{
			_detailsView.Draw(item, position);
		}
		else if (hoveredSlot != null)
		{
			_canvas.Text("A standard part. Dependable, but it does nothing special.", position, Color.White);
		}

		string hint = heldPart == null
			? "[Click] Pick up a part, or take one off the ship"
			: "[Click] Attach to a highlighted side   [Right click] Put down";
		_canvas.Text($"{hint}   [E] Close", new Vector2(position.X, Bounds.Bottom - 55), Color.Gray, UiCanvas.SmallText);
	}
}
