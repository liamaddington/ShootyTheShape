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
				HullSide.Front => new Rectangle(0, -reach, core, reach),
				HullSide.Rear => new Rectangle(0, core, core, reach),
				HullSide.Port => new Rectangle(-reach, -reach, reach, core + reach * 2),
				HullSide.Starboard => new Rectangle(core, -reach, reach, core + reach * 2),
				_ => throw new InvalidOperationException($"Unknown side {Side}.")
			};
		}
	}

	/// <summary>The bricks of the current part, where they are on the ship.</summary>
	public IEnumerable<HullBrick> Bricks => Attach(Part);

	/// <summary>The bricks of the current part with their stat blocks, which are null on the standard part.</summary>
	public IEnumerable<(HullBrick Brick, StatBlock Block)> Blocks => AttachBlocks(Item);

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
			HullSide.Front => new Point(centredX, area.Bottom - part.Size.Y),
			HullSide.Rear => new Point(centredX, area.Top),
			HullSide.Port => new Point(area.Right - part.Size.X, centredY),
			_ => new Point(area.Left, centredY)
		};

		return part.Bricks.Select(brick => brick with { Cell = origin + Flip(brick.Cell, part) });
	}

	/// <summary>Where an item's bricks and stat blocks end up when attached here. Null attaches the standard part.</summary>
	public IEnumerable<(HullBrick Brick, StatBlock Block)> AttachBlocks(ItemInstance item)
	{
		ShipPart part = item?.Definition.Part ?? StandardParts.Get(Segment);
		return Attach(part).Select((brick, i) => (brick, i < item?.Blocks.Count ? item.Blocks[i] : null));
	}

	private Point Flip(Point cell, ShipPart part)
	{
		return Side == HullSide.Starboard ? new Point(part.Size.X - 1 - cell.X, cell.Y) : cell;
	}
}
