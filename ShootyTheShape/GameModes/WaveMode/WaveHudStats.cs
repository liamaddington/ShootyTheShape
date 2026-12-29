using System;

namespace ShootyTheShape.GameModes.WaveMode;

[Obsolete("The wave game mode has been replaced by the rogue-like mode. See IterationManager and SpaceFlightScreen.")]
public static class WaveHudStats
{
	public static int KillsUntilNextWave = 0;
	public static int WaveCount = 0;
	public static int CurrentWave = 0;

	public static int BossCurrentHP = 0;
}
