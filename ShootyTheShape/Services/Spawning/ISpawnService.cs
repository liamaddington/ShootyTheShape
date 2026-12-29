using System.Collections.Generic;

namespace ShootyTheShape.Services.Spawning;

public interface ISpawnService
{
	/// <summary>The area of the world enemies currently spawn in.</summary>
	Rectangle SpawnBounds { get; set; }

	Vector2 BossSpawnPosition { get; set; }

	/// <summary>Scales the hit points of newly spawned enemies.</summary>
	float HitPointMultiplier { get; set; }

	void PopulateSpawnList(IList<EnemySpawnObject> enemySpawnList);
	void PopulateBossSpawnList(IList<EnemySpawnObject> bossSpawnObjects);
	void SpawnEnemiesUsingSpawnLists();
	void SpawnBossesUsingSpawnList();
	Vector2 GetRandomSpawnPosition();
	Vector2 GetSpawnWithinBounds(Rectangle bounds);
}
