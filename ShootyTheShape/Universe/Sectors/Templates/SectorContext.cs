using System;

namespace ShootyTheShape.Universe.Sectors.Templates;

/// <summary>
/// What a template needs to build a sector. Only use this random, otherwise sectors stop being reproducible.
/// </summary>
public sealed record SectorContext(SectorCoordinate Coordinate, Rectangle Bounds, Random Random)
{
	public int DangerLevel => Coordinate.DistanceFromHome;
}
