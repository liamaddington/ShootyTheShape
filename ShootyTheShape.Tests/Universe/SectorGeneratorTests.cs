using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ShootyTheShape.Universe.Sectors;
using ShootyTheShape.Universe.Sectors.Templates;
using Xunit;

namespace ShootyTheShape.Tests.Universe;

public class SectorGeneratorTests
{
	private static readonly Point SectorSize = new Point(1000, 500);

	private SectorGenerator _generator { get; } = new(new ISectorTemplate[]
	{
		new DriftSectorTemplate(),
		new SkirmishSectorTemplate(),
		new BossLairSectorTemplate()
	});

	[Fact]
	public void HomeSectorIsTheSameInEveryUniverse()
	{
		Sector first = _generator.Generate(SectorCoordinate.Home, 1, SectorSize);
		Sector second = _generator.Generate(SectorCoordinate.Home, 2, SectorSize);

		Assert.Equal(SectorType.Home, first.Type);
		Assert.Equal(first.Features, second.Features);
		Assert.Equal(first.RemainingEnemies, second.RemainingEnemies);
	}

	[Fact]
	public void OtherSectorsDependOnTheSeed()
	{
		var coordinate = new SectorCoordinate(3, -2);
		Sector sector = _generator.Generate(coordinate, 1, SectorSize);

		Assert.Equal(sector.Features, _generator.Generate(coordinate, 1, SectorSize).Features);
		Assert.NotEqual(sector.Features, _generator.Generate(coordinate, 2, SectorSize).Features);
	}

	[Fact]
	public void UniverseHasAMixOfSectorsWithNoBossesBesideHome()
	{
		List<Sector> sectors = (
			from x in Enumerable.Range(-10, 21)
			from y in Enumerable.Range(-10, 21)
			select _generator.Generate(new SectorCoordinate(x, y), 1234, SectorSize)).ToList();

		Assert.Single(sectors, sector => sector.Type == SectorType.Home);
		Assert.InRange(sectors.Count(sector => sector.Type == SectorType.Drift), 45, 160);
		Assert.InRange(sectors.Count(sector => sector.Type == SectorType.Skirmish), 200, 350);
		Assert.InRange(sectors.Count(sector => sector.Type == SectorType.BossLair), 30, 130);
		Assert.DoesNotContain(sectors, sector => sector.Type == SectorType.BossLair && sector.DangerLevel < 2);
	}

	[Theory]
	[InlineData(0, 0, 0, 0)]
	[InlineData(999, 499, 0, 0)]
	[InlineData(1000, 500, 1, 1)]
	[InlineData(-1, -1, -1, -1)]
	public void WorldPositionsMapToTheSectorContainingThem(float x, float y, int sectorX, int sectorY)
	{
		var position = new Vector2(x, y);
		SectorCoordinate coordinate = SectorCoordinate.FromWorldPosition(position, SectorSize);

		Assert.Equal(new SectorCoordinate(sectorX, sectorY), coordinate);
		Assert.True(coordinate.GetBounds(SectorSize).Contains(position));
	}

	[Fact]
	public void SectorsRememberWhatHappenedInThem()
	{
		var sectors = new SectorMap(1, SectorSize, _generator);
		var coordinate = new SectorCoordinate(1, 0);
		Assert.False(sectors.IsDiscovered(coordinate));

		sectors.GetSector(coordinate).IsDiscovered = true;

		Assert.True(sectors.IsDiscovered(coordinate));
		Assert.Same(sectors.GetSector(coordinate), sectors.GetSectorAt(new Vector2(1500, 100)));
	}
}
