using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Enums;
using ShootyTheShape.Runtime;
using ShootyTheShape.Screens;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Managers;

public class ScreenStateManager
{
	private GameSession _gameSession { get; }
	private IRenderService _renderService { get; }
	private Dictionary<GameState, IGameScreen> _screens { get; }

	private IGameScreen currentScreen;

	public ScreenStateManager(GameSession gameSession, IRenderService renderService, IEnumerable<IGameScreen> screens)
	{
		_gameSession = gameSession;
		_renderService = renderService;
		_screens = screens.ToDictionary(screen => screen.State);
	}

	public void Update()
	{
		_renderService.StartRenderer();

		ChangeScreenIfNeeded();
		currentScreen?.Update();

		//Updating can change the state, in which case the new screen has to be entered before it is drawn
		ChangeScreenIfNeeded();
		currentScreen?.Draw();

		_renderService.StopRenderer();
	}

	private void ChangeScreenIfNeeded()
	{
		//TODO: Create the pause menu. States without a screen show nothing until then
		_screens.TryGetValue(_gameSession.CurrentGameState, out IGameScreen screen);

		if (screen == currentScreen)
		{
			return;
		}

		currentScreen = screen;
		currentScreen?.Enter();
	}
}
