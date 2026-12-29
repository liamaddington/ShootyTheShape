using System;
using ShootyTheShape.Enums;
using ShootyTheShape.Managers;

namespace ShootyTheShape.Runtime;

public sealed class GameSession
{
	public GameState CurrentGameState { get; set; } = GameState.OnBoard;

	[Obsolete("Only used by the wave game mode. IterationManager resets the rogue-like mode.")]
	public void Reset()
	{
		EntityManager.RemoveAllEnemies();
		EntityManager.RemoveAllBosses();
		CurrentGameStats.KillCounter = 0;
		CurrentGameStats.RemainingLives = 3;
		CurrentGameStats.BossWave = false;
		CurrentGameStats.GameTimer.Restart();
	}
}
