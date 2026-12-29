using System;

namespace ShootyTheShape.Universe.Sectors;

/// <summary>
/// A sector's place on the endless grid of space, where the starting sector is 0, 0.
/// </summary>
public readonly record struct SectorCoordinate(int X, int Y)
{
	public static readonly SectorCoordinate Home = new(0, 0);

	public bool IsHome => this == Home;
	public int DistanceFromHome => Math.Max(Math.Abs(X), Math.Abs(Y));

	public static SectorCoordinate FromWorldPosition(Vector2 position, Point sectorSize)
	{
		return new SectorCoordinate(
			(int)Math.Floor(position.X / sectorSize.X),
			(int)Math.Floor(position.Y / sectorSize.Y));
	}

	public Rectangle GetBounds(Point sectorSize)
	{
		return new Rectangle(X * sectorSize.X, Y * sectorSize.Y, sectorSize.X, sectorSize.Y);
	}
}
