using System;
using System.Collections.Generic;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Services.Spawning;

namespace ShootyTheShape.Universe.Sectors.Templates;

/// <summary>
/// The standard hostile sector, with more enemies the further it is from home.
/// </summary>
internal sealed class SkirmishSectorTemplate : ISectorTemplate
{
	public int GetWeight(int dangerLevel)
	{
		return 60;
	}

	public Sector Create(SectorContext context)
	{
		return new Sector
		{
			Coordinate = context.Coordinate,
			Bounds = context.Bounds,
			Name = SectorScenery.CreateName(context.Random),
			Type = SectorType.Skirmish,
			DangerLevel = context.DangerLevel,
			BackgroundColor = new Color(24, 10, 28),
			Features = SectorScenery.CreateFeatures(context, Color.MediumOrchid, nebulaCount: 10, asteroidCount: 25),
			EnemySpawns = new List<EnemySpawnObject>
			{
				new EnemySpawnObject(spawnChance: 20, EnemyName.Seeker),
				new EnemySpawnObject(spawnChance: 40, EnemyName.Dasher)
			},
			SpawnLimit = Math.Min(4 + context.DangerLevel * 2, 14),
			RemainingEnemies = 10 + context.DangerLevel * 4 + context.Random.Next(6)
		};
	}
}
