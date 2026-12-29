namespace ShootyTheShape.Universe.Sectors;

public interface ISectorGenerator
{
	/// <summary>Creates a sector. The same arguments always give the same sector.</summary>
	Sector Generate(SectorCoordinate coordinate, int universeSeed, Point sectorSize);
}
