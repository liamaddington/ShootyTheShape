using System.Collections.Generic;

namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// Paints the ship's bricks into the pixels of a square texture, with the middle of the core at its centre.
/// Textures face right, as that is the direction of an entity which has not been rotated.
/// </summary>
internal static class HullPainter
{
	public const int TextureSize = ShipHull.MaximumSize * BrickSize;

	private const int BrickSize = 4;
	private const float EdgeContrast = .3f;

	public static Color[] Paint(IEnumerable<HullBrick> bricks)
	{
		var pixels = new Color[TextureSize * TextureSize];

		foreach (HullBrick brick in bricks)
		{
			int left = (ShipHull.CoreSize - 1 - brick.Cell.Y + ShipPart.MaximumReach) * BrickSize;
			int top = (brick.Cell.X + ShipPart.MaximumReach) * BrickSize;

			for (int i = 0; i < BrickSize * BrickSize; i++)
			{
				int x = i % BrickSize;
				int y = i / BrickSize;
				pixels[(top + y) * TextureSize + left + x] = Shade(brick.Color, x, y);
			}
		}

		return pixels;
	}

	//Light and dark edges keep the individual bricks visible
	private static Color Shade(Color color, int x, int y)
	{
		if (x == BrickSize - 1 || y == BrickSize - 1)
		{
			return Color.Lerp(color, Color.Black, EdgeContrast);
		}

		return x == 0 || y == 0 ? Color.Lerp(color, Color.White, EdgeContrast) : color;
	}
}
