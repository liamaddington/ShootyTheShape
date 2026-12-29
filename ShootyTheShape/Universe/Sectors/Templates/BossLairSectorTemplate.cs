using System.Collections.Generic;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Services.Spawning;

namespace ShootyTheShape.Universe.Sectors.Templates;

/// <summary>
/// Home to a boss, and never found right next to the home sector.
/// </summary>
internal sealed class BossLairSectorTemplate : ISectorTemplate
{
	private const int MinimumDangerLevel = 2;

	public int GetWeight(int dangerLevel)
	{
		return dangerLevel < MinimumDangerLevel ? 0 : 15;
	}

	public Sector Create(SectorContext context)
	{
		return new Sector
		{
			Coordinate = context.Coordinate,
			Bounds = context.Bounds,
			Name = $"{SectorScenery.CreateName(context.Random)} (Lair)",
			Type = SectorType.BossLair,
			DangerLevel = context.DangerLevel,
			BackgroundColor = new Color(36, 6, 8),
			Features = SectorScenery.CreateFeatures(context, Color.Crimson, nebulaCount: 14, asteroidCount: 40),
			EnemySpawns = new List<EnemySpawnObject> { new EnemySpawnObject(spawnChance: 60, EnemyName.Seeker) },
			BossSpawns = new List<EnemySpawnObject> { new EnemySpawnObject(EnemyName.Zain) },
			SpawnLimit = 4,
			RemainingEnemies = 8,
			IsBossAlive = true
		};
	}
}
