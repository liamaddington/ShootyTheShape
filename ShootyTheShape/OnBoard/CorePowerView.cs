using System;
using System.Linq;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// Lists how much of the core's power each partition uses, and what the ship gets for it.
/// </summary>
internal sealed class CorePowerView
{
	private const int HeaderHeight = 32;
	private const int LineHeight = 25;
	private const int PartitionSpacing = 8;

	private readonly UiCanvas _canvas;
	private readonly ShipHull _hull;
	private readonly Rectangle _bounds;

	public CorePowerView(UiCanvas canvas, ShipHull hull, Rectangle bounds)
	{
		_canvas = canvas;
		_hull = hull;
		_bounds = bounds;
	}

	public void Draw()
	{
		int top = _bounds.Top;

		foreach (HullSegment segment in Enum.GetValues<HullSegment>())
		{
			DrawHeader(segment, top);
			top += HeaderHeight;

			foreach (StatType stat in segment.GetStats())
			{
				DrawStat(segment, stat, top);
				top += LineHeight;
			}

			top += PartitionSpacing;
		}
	}

	private void DrawHeader(HullSegment segment, int top)
	{
		int powered = _hull.GetPoweredCount(segment);
		int capacity = _hull.GetCapacity(segment);

		_canvas.Text(segment.GetPartitionName(), new Vector2(_bounds.Left, top), Color.White);
		_canvas.RightAlignedText(
			$"{powered} / {capacity} blocks",
			new Vector2(_bounds.Right, top), powered == capacity ? Color.LimeGreen : Color.LightGray);
	}

	private void DrawStat(HullSegment segment, StatType stat, int top)
	{
		float bonus = _hull.GetBlocks(segment)
			.Where(block => block.IsPowered && block.Stat == stat)
			.Sum(block => block.Modifier.Bonus);
		Color textColor = bonus > 0 ? Color.White : Color.Gray;

		_canvas.Shape(PlaceholderShape.Circle, new Vector2(_bounds.Left + 12, top + 12), 16, stat.ToColor());
		_canvas.Text(stat.GetName(), new Vector2(_bounds.Left + 32, top), textColor, UiCanvas.SmallText);
		_canvas.RightAlignedText($"+{bonus * 100:0.#}%", new Vector2(_bounds.Right, top), textColor, UiCanvas.SmallText);
	}
}
