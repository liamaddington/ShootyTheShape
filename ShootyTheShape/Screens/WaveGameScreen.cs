using System;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Enums;
using ShootyTheShape.Managers;
using ShootyTheShape.PlayAreas;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Screens;

/// <summary>
/// The original wave game mode. To play it, register this and <see cref="LevelManager"/> in the bootstrapper
/// then change the game's state to <see cref="GameState.Playing"/>.
/// </summary>
[Obsolete("The wave game mode has been replaced by the rogue-like mode. See SpaceFlightScreen.")]
internal sealed class WaveGameScreen : IGameScreen
{
	private readonly LevelManager _levelManager;
	private readonly IRenderService _renderService;

	public GameState State => GameState.Playing;

	public WaveGameScreen(LevelManager levelManager, IRenderService renderService)
	{
		_levelManager = levelManager;
		_renderService = renderService;
	}

	public void Enter()
	{
		GameRoot.PlayArea = new BoundedPlayArea(GameRoot.ArenaSize);
		_levelManager.LoadCurrentLevel();
	}

	public void Update()
	{
		EntityManager.Update();
		_levelManager.Update();
		_renderService.SetCameraPosition(PlayerShip.Instance.Position);
	}

	public void Draw()
	{
		EntityManager.Draw();
	}
}
