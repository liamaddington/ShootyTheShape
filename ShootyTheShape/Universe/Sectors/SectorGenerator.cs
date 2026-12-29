using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Universe.Sectors.Templates;

namespace ShootyTheShape.Universe.Sectors;

/// <summary>
/// Picks a weighted <see cref="ISectorTemplate"/> for each coordinate. The home sector ignores the
/// universe's seed, so it is the same in every iteration.
/// </summary>
public sealed class SectorGenerator : ISectorGenerator
{
	private const int HomeSeed = 1;

	private readonly HomeSectorTemplate _homeTemplate = new();
	private readonly List<ISectorTemplate> _templates;

	public SectorGenerator(IEnumerable<ISectorTemplate> templates)
	{
		_templates = templates.ToList();
	}

	public Sector Generate(SectorCoordinate coordinate, int universeSeed, Point sectorSize)
	{
		int seed = coordinate.IsHome ? HomeSeed : CombineSeed(universeSeed, coordinate);
		var context = new SectorContext(coordinate, coordinate.GetBounds(sectorSize), new Random(seed));

		return coordinate.IsHome
			? _homeTemplate.Create(context)
			: PickTemplate(context).Create(context);
	}

	private ISectorTemplate PickTemplate(SectorContext context)
	{
		int roll = context.Random.Next(_templates.Sum(template => template.GetWeight(context.DangerLevel)));

		foreach (ISectorTemplate template in _templates)
		{
			roll -= template.GetWeight(context.DangerLevel);

			if (roll < 0)
			{
				return template;
			}
		}

		throw new InvalidOperationException("Sector template weights must not change between calls.");
	}

	//HashCode.Combine is randomised each time the game starts, which would stop seeds from being reproducible
	private static int CombineSeed(int universeSeed, SectorCoordinate coordinate)
	{
		unchecked
		{
			int hash = universeSeed;
			hash = (hash ^ coordinate.X) * 16777619;
			hash = (hash ^ (hash >> 15) ^ coordinate.Y) * 16777619;
			return hash ^ (hash >> 13);
		}
	}
}
