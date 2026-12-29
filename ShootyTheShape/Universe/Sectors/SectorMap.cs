using System.Collections.Generic;

namespace ShootyTheShape.Universe.Sectors;

/// <summary>
/// The sectors of one iteration, generated the first time each is needed.
/// </summary>
public sealed class SectorMap
{
	private readonly Dictionary<SectorCoordinate, Sector> _sectors = new();
	private readonly ISectorGenerator _generator;
	private readonly int _seed;
	private readonly Point _sectorSize;

	public SectorMap(int seed, Point sectorSize, ISectorGenerator generator)
	{
		_seed = seed;
		_sectorSize = sectorSize;
		_generator = generator;
	}

	public Sector GetSector(SectorCoordinate coordinate)
	{
		if (!_sectors.TryGetValue(coordinate, out Sector sector))
		{
			sector = _generator.Generate(coordinate, _seed, _sectorSize);
			_sectors.Add(coordinate, sector);
		}

		return sector;
	}

	public Sector GetSectorAt(Vector2 worldPosition)
	{
		return GetSector(SectorCoordinate.FromWorldPosition(worldPosition, _sectorSize));
	}

	/// <summary>Whether the player has visited a sector. Does not generate it.</summary>
	public bool IsDiscovered(SectorCoordinate coordinate)
	{
		return _sectors.TryGetValue(coordinate, out Sector sector) && sector.IsDiscovered;
	}
}
