using System;
using System.Collections.Generic;
using System.Linq;

namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// The shape of something which attaches to the ship's core, drawn as rows of bricks with the front facing up.
/// # is plating, = is trim, o is glass, * is glowing and . is empty.
/// Wings are drawn as the port wing, with the right column touching the core, and get flipped for the other side.
/// </summary>
public sealed class ShipPart
{
	/// <summary>How far, in bricks, a part can reach out from the core.</summary>
	public const int MaximumReach = 8;

	private const int MaximumWingLength = ShipHull.CoreSize + MaximumReach * 2;

	private static readonly Color TrimColor = new Color(74, 144, 200);
	private static readonly Color GlassColor = new Color(150, 225, 245);
	private static readonly Color GlowColor = new Color(255, 150, 50);

	public HullSegment Segment { get; }
	public Point Size { get; }

	/// <summary>The bricks which make up the part, relative to its own top left corner.</summary>
	public IReadOnlyList<HullBrick> Bricks { get; }

	public ShipPart(HullSegment segment, Color plating, params string[] rows)
	{
		Segment = segment;
		Size = new Point(rows[0].Length, rows.Length);

		if (rows.Any(row => row.Length != Size.X))
		{
			throw new ArgumentException("Every row of a ship part must be the same length.", nameof(rows));
		}

		Point limit = segment == HullSegment.Wing
			? new Point(MaximumReach, MaximumWingLength)
			: new Point(ShipHull.CoreSize, MaximumReach);

		if (Size.X > limit.X || Size.Y > limit.Y)
		{
			throw new ArgumentException($"A {segment} can be at most {limit.X} by {limit.Y} bricks.", nameof(rows));
		}

		Bricks = CreateBricks(rows, plating);
	}

	internal static IReadOnlyList<HullBrick> CreateBricks(IReadOnlyList<string> rows, Color plating)
	{
		var bricks = new List<HullBrick>();

		for (int y = 0; y < rows.Count; y++)
		{
			for (int x = 0; x < rows[y].Length; x++)
			{
				if (rows[y][x] != '.')
				{
					bricks.Add(new HullBrick(new Point(x, y), GetColor(rows[y][x], plating)));
				}
			}
		}

		return bricks;
	}

	private static Color GetColor(char symbol, Color plating)
	{
		return symbol switch
		{
			'#' => plating,
			'=' => TrimColor,
			'o' => GlassColor,
			'*' => GlowColor,
			_ => throw new ArgumentException($"'{symbol}' is not a kind of brick.", nameof(symbol))
		};
	}
}
