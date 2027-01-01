using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// Draws the ship as large bricks with their stat blocks, and finds what is being pointed at.
/// </summary>
internal sealed class ShipBlueprintView
{
	private const int BrickSize = 26;
	private const int StudSize = 14;
	private const int PoweredStudSize = 22;
	private const float LevelTextScale = .32f;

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

	/// <returns>The stat block under a point, or null.</returns>
	public StatBlock GetBlockAt(Vector2 position)
	{
		return GetSlotAt(position)?.Blocks
			.FirstOrDefault(placed => GetBounds(placed.Brick).Contains(position))
			.Block;
	}

	/// <param name="previewSlot">A slot to draw a different part in, or null.</param>
	public void Draw(HullSlot previewSlot = null, ItemInstance previewPart = null)
	{
		foreach (HullBrick brick in _hull.Core)
		{
			DrawPlainBrick(brick);
		}

		foreach (HullSlot slot in _hull.Slots)
		{
			ItemInstance item = slot == previewSlot ? previewPart : slot.Item;

			foreach ((HullBrick brick, StatBlock block) in slot.AttachBlocks(item))
			{
				if (block == null)
				{
					DrawPlainBrick(brick);
				}
				else
				{
					DrawStatBlock(brick, block);
				}
			}
		}
	}

	public void Highlight(HullSlot slot, Color color)
	{
		Rectangle bounds = GetBounds(slot);
		_canvas.Fill(bounds, color * .1f);
		_canvas.Outline(bounds, color * .7f);
	}

	private void DrawPlainBrick(HullBrick brick)
	{
		DrawBrick(brick, brick.Color);
		DrawStud(brick, StudSize, Color.Lerp(brick.Color, Color.White, .35f));
	}

	private void DrawStatBlock(HullBrick brick, StatBlock block)
	{
		Color statColor = block.Stat.ToColor();

		if (block.IsPowered)
		{
			DrawBrick(brick, Color.White);
			DrawStud(brick, PoweredStudSize, statColor);
		}
		else
		{
			DrawBrick(brick, Color.Lerp(brick.Color, Color.Black, .55f));
			DrawStud(brick, StudSize, Color.Lerp(statColor, Color.Black, .25f));
		}

		Vector2 centre = GetBounds(brick).Center.ToVector2();
		_canvas.CentredText(block.Level.ToString(), centre - new Vector2(0, 10), Color.Black, LevelTextScale);
	}

	private void DrawBrick(HullBrick brick, Color color)
	{
		Rectangle bounds = GetBounds(brick);
		_canvas.Fill(bounds, Color.Lerp(color, Color.Black, .35f));
		_canvas.Fill(new Rectangle(bounds.X, bounds.Y, bounds.Width - 2, bounds.Height - 2), color);
	}

	private void DrawStud(HullBrick brick, float size, Color color)
	{
		_canvas.Shape(PlaceholderShape.Circle, GetBounds(brick).Center.ToVector2(), size, color);
	}

	private Rectangle GetBounds(HullSlot slot)
	{
		return ToScreen(slot.Area);
	}

	private Rectangle GetBounds(HullBrick brick)
	{
		return ToScreen(new Rectangle(brick.Cell, new Point(1)));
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
