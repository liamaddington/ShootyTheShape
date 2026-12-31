using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// Draws the ship as large bricks, and finds which of its slots is being pointed at.
/// </summary>
internal sealed class ShipBlueprintView
{
	public const int Size = ShipHull.MaximumSize * BrickSize;

	private const int BrickSize = 26;
	private const int StudSize = 14;

	private readonly UiCanvas _canvas;
	private readonly ShipHull _hull;
	private readonly Point _origin;

	/// <param name="topLeft">The top left of the square the ship is drawn in.</param>
	public ShipBlueprintView(UiCanvas canvas, ShipHull hull, Point topLeft)
	{
		_canvas = canvas;
		_hull = hull;
		_origin = topLeft + new Point(ShipPart.MaximumReach * BrickSize);
	}

	/// <returns>The slot under a point, or null.</returns>
	public HullSlot GetSlotAt(Vector2 position)
	{
		return _hull.Slots.FirstOrDefault(slot => GetBounds(slot).Contains(position));
	}

	/// <param name="previewSlot">A slot to draw a different part in, or null.</param>
	public void Draw(HullSlot previewSlot = null, ShipPart previewPart = null)
	{
		DrawBricks(_hull.Core, 1);

		foreach (HullSlot slot in _hull.Slots)
		{
			bool isPreview = slot == previewSlot;
			DrawBricks(isPreview ? slot.Attach(previewPart) : slot.Bricks, isPreview ? .7f : 1);
		}
	}

	public void Highlight(HullSlot slot, Color color)
	{
		Rectangle bounds = GetBounds(slot);
		_canvas.Fill(bounds, color * .1f);
		_canvas.Outline(bounds, color * .7f);
	}

	private void DrawBricks(IEnumerable<HullBrick> bricks, float opacity)
	{
		foreach (HullBrick brick in bricks)
		{
			Rectangle bounds = ToScreen(new Rectangle(brick.Cell, new Point(1)));
			_canvas.Fill(bounds, Color.Lerp(brick.Color, Color.Black, .35f) * opacity);
			_canvas.Fill(new Rectangle(bounds.X, bounds.Y, bounds.Width - 2, bounds.Height - 2), brick.Color * opacity);
			_canvas.Shape(PlaceholderShape.Circle, bounds.Center.ToVector2(), StudSize, Color.Lerp(brick.Color, Color.White, .35f) * opacity);
		}
	}

	private Rectangle GetBounds(HullSlot slot)
	{
		return ToScreen(slot.Area);
	}

	private Rectangle ToScreen(Rectangle cells)
	{
		return new Rectangle(
			_origin.X + cells.X * BrickSize,
			_origin.Y + cells.Y * BrickSize,
			cells.Width * BrickSize,
			cells.Height * BrickSize);
	}
}
