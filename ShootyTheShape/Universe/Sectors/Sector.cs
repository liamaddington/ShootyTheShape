using System;
using System.Collections.Generic;
using ShootyTheShape.Services.Spawning;

namespace ShootyTheShape.Universe.Sectors;

/// <summary>
/// An area of space, including what the player has done to it during this iteration.
/// </summary>
public sealed class Sector
{
	public SectorCoordinate Coordinate { get; init; }
	public Rectangle Bounds { get; init; }
	public string Name { get; init; }
	public SectorType Type { get; init; }
	public int DangerLevel { get; init; }
	public Color BackgroundColor { get; init; }
	public IReadOnlyList<SectorFeature> Features { get; init; } = Array.Empty<SectorFeature>();

	public IList<EnemySpawnObject> EnemySpawns { get; init; } = new List<EnemySpawnObject>();
	public IList<EnemySpawnObject> BossSpawns { get; init; } = new List<EnemySpawnObject>();

	/// <summary>The most enemies which can be alive at once.</summary>
	public int SpawnLimit { get; init; }

	/// <summary>How many more enemies have to be destroyed before the sector is safe.</summary>
	public int RemainingEnemies { get; set; }

	public bool IsBossAlive { get; set; }
	public bool IsDiscovered { get; set; }
	public bool IsCleared => RemainingEnemies == 0 && !IsBossAlive;
}
