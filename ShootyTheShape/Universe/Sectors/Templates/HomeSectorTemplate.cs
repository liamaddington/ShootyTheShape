using System.Collections.Generic;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Services.Spawning;

namespace ShootyTheShape.Universe.Sectors.Templates;

/// <summary>
/// The gentle sector every iteration begins in.
/// </summary>
internal sealed class HomeSectorTemplate
{
	public Sector Create(SectorContext context)
	{
		return new Sector
		{
			Coordinate = context.Coordinate,
			Bounds = context.Bounds,
			Name = "The Cradle",
			Type = SectorType.Home,
			DangerLevel = context.DangerLevel,
			BackgroundColor = new Color(8, 12, 32),
			Features = SectorScenery.CreateFeatures(context, Color.CornflowerBlue, nebulaCount: 8, asteroidCount: 12),
			EnemySpawns = new List<EnemySpawnObject> { new EnemySpawnObject(spawnChance: 60, EnemyName.Seeker) },
			SpawnLimit = 3,
			RemainingEnemies = 8
		};
	}
}
