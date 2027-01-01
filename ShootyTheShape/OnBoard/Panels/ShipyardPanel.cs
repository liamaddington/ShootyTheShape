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
/// Builds the ship by picking up parts from the cargo hold and attaching them to the core, then choosing which of
/// their stat blocks the core powers.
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
	private readonly CorePowerView _corePowerView;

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
		_corePowerView = new CorePowerView(canvas, ship.Hull, new Rectangle(Bounds.Right - Padding - 480, top + 256, 480, 380));
	}

	public void Open()
	{
		heldPart = null;
	}

	public void Update()
	{
		if (_inputService.SecondaryFirePressed())
		{
			PutDownOrRemovePart();
		}
		else if (_inputService.PrimaryFirePressed())
		{
			Click();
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
		_corePowerView.Draw();
		DrawFooter(hoveredPart, hoveredSlot);
	}

	private void PutDownOrRemovePart()
	{
		HullSlot slot = GetHoveredSlot();

		if (heldPart != null)
		{
			heldPart = null;
		}
		else if (slot != null && !slot.IsStandard)
		{
			RemovePart(slot);
		}
	}

	private void Click()
	{
		ItemInstance part = GetHoveredPart();
		HullSlot slot = GetHoveredSlot();

		if (part != null)
		{
			heldPart = part;
		}
		else if (heldPart != null && slot != null)
		{
			FitHeldPart(slot);
		}
		else if (heldPart == null && GetHoveredBlock() is StatBlock block)
		{
			TogglePower(block, slot.Segment);
		}
	}

	private void TogglePower(StatBlock block, HullSegment segment)
	{
		if (!_ship.Hull.TryTogglePower(block, segment))
		{
			_notifications.Post(
				$"The core can only power {_ship.Hull.GetCapacity(segment)} blocks for the {segment.GetPartitionName()}",
				Color.Orange);
		}
	}

	private void FitHeldPart(HullSlot slot)
	{
		int storedDecorations = _ship.Decorations.Items.Count;

		if (_ship.TryFitPart(heldPart, slot))
		{
			heldPart = null;
			ReportReturnedDecorations(storedDecorations);
		}
	}

	private void RemovePart(HullSlot slot)
	{
		int storedDecorations = _ship.Decorations.Items.Count;

		if (_ship.TryRemovePart(slot))
		{
			ReportReturnedDecorations(storedDecorations);
		}
		else
		{
			_notifications.Post("Cargo hold full", Color.Orange);
		}
	}

	private void ReportReturnedDecorations(int previouslyStored)
	{
		int returned = _ship.Decorations.Items.Count - previouslyStored;

		if (returned > 0)
		{
			_notifications.Post($"Decorations returned to storage: {returned}", Color.White);
		}
	}

	private StatBlock GetHoveredBlock()
	{
		return _blueprintView.GetBlockAt(_inputService.MousePosition);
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
		_blueprintView.Draw(previewSlot, heldPart);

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
		StatBlock block = heldPart == null ? GetHoveredBlock() : null;
		ItemInstance item = hoveredPart ?? heldPart ?? hoveredSlot?.Item;

		if (block != null)
		{
			DrawBlockDetails(block, position);
		}
		else if (item != null)
		{
			_detailsView.Draw(item, position);
		}
		else if (hoveredSlot != null)
		{
			_canvas.Text("A standard part. Dependable, but it has no stat blocks.", position, Color.White);
		}

		string hint = heldPart == null
			? "[Click] Pick up a part, or switch a block on or off   [Right click] Take a part off"
			: "[Click] Attach to a highlighted side   [Right click] Put down";
		_canvas.Text($"{hint}   [E] Close", new Vector2(position.X, Bounds.Bottom - 55), Color.Gray, UiCanvas.SmallText);
	}

	private void DrawBlockDetails(StatBlock block, Vector2 position)
	{
		string state = block.IsPowered ? "Powered by the core" : "Not powered, so it has no effect";

		_canvas.Text($"Level {block.Level} block: {block.Modifier.Describe()}", position, block.Stat.ToColor());
		_canvas.Text(state, position + new Vector2(0, 38), Color.LightGray, UiCanvas.SmallText);
	}
}
