using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;

namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// A side of the core which one part attaches to. It holds the standard part until another is fitted.
/// </summary>
public sealed class HullSlot
{
	public string Name { get; }
	public HullSide Side { get; }
	public HullSegment Segment { get; }

	/// <summary>The fitted part's item, or null while the standard part is being used.</summary>
	public ItemInstance Item { get; internal set; }

	public bool IsStandard => Item == null;
	public ShipPart Part => Item?.Definition.Part ?? StandardParts.Get(Segment);

	/// <summary>The space available to parts, in bricks relative to the core.</summary>
	public Rectangle Area
	{
		get
		{
			const int core = ShipHull.CoreSize;
			const int reach = ShipPart.MaximumReach;

			return Side switch
			{
				HullSide.Front => new Rectangle(core, 0, reach, core),
				HullSide.Rear => new Rectangle(-reach, 0, reach, core),
				HullSide.Port => new Rectangle(-reach, -reach, core + reach * 2, reach),
				HullSide.Starboard => new Rectangle(-reach, core, core + reach * 2, reach),
				_ => throw new InvalidOperationException($"Unknown side {Side}.")
			};
		}
	}

	public HullSlot(string name, HullSide side, HullSegment segment)
	{
		Name = name;
		Side = side;
		Segment = segment;
	}

	public bool Accepts(ItemInstance item)
	{
		return item.Definition.Category == ItemCategory.ShipPart && item.Definition.Part.Segment == Segment;
	}

	/// <summary>Where a part's bricks end up when attached here, centred against the side of the core.</summary>
	public IEnumerable<HullBrick> Attach(ShipPart part)
	{
		Rectangle area = Area;
		int centredX = area.X + (area.Width - part.Size.X) / 2;
		int centredY = area.Y + (area.Height - part.Size.Y) / 2;

		Point origin = Side switch
		{
			HullSide.Front => new Point(area.Left, centredY),
			HullSide.Rear => new Point(area.Right - part.Size.X, centredY),
			HullSide.Port => new Point(centredX, area.Bottom - part.Size.Y),
			_ => new Point(centredX, area.Top)
		};

		return part.Bricks.Select(brick => brick with { Cell = origin + Flip(brick.Cell, part) });
	}

	private Point Flip(Point cell, ShipPart part)
	{
		return Side == HullSide.Starboard ? new Point(cell.X, part.Size.Y - 1 - cell.Y) : cell;
	}
}
