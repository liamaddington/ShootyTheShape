using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Enums;
using ShootyTheShape.Runtime;
using ShootyTheShape.Screens;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Ui;

namespace ShootyTheShape.Managers;

public class ScreenStateManager
{
	private GameSession _gameSession { get; }
	private IRenderService _renderService { get; }
	private BoardingTransition _transition { get; }
	private Dictionary<GameState, IGameScreen> _screens { get; }

	private IGameScreen currentScreen;

	public ScreenStateManager(
		GameSession gameSession,
		IRenderService renderService,
		BoardingTransition transition,
		IEnumerable<IGameScreen> screens)
	{
		_gameSession = gameSession;
		_renderService = renderService;
		_transition = transition;
		_screens = screens.ToDictionary(screen => screen.State);
	}

	public void Update(TimeSpan elapsed)
	{
		_renderService.StartRenderer();

		if (_transition.IsActive)
		{
			//Screens are only drawn while transitioning, so neither time nor enemies can move
			_transition.Update(elapsed);
		}
		else
		{
			ChangeScreenIfNeeded();

			if (!_transition.IsActive)
			{
				currentScreen?.Update();
			}
		}

		//Updating can change the state, in which case the new screen has to be entered before it is drawn
		ChangeScreenIfNeeded();
		currentScreen?.Draw();
		DrawTransition();

		_renderService.StopRenderer();
	}

	private void ChangeScreenIfNeeded()
	{
		//TODO: Create the pause menu. States without a screen show nothing until then
		_screens.TryGetValue(_gameSession.CurrentGameState, out IGameScreen screen);

		if (screen == currentScreen || _transition.IsLeaving)
		{
			return;
		}

		if (!_transition.IsActive && ShouldTransitionTo(screen))
		{
			_transition.Begin(screen.State);
			return;
		}

		currentScreen = screen;
		currentScreen?.Enter();
	}

	private bool ShouldTransitionTo(IGameScreen screen)
	{
		return currentScreen != null && screen != null && BoardingTransition.AppliesTo(currentScreen.State, screen.State);
	}

	private void DrawTransition()
	{
		_renderService.ScreenZoom = _transition.Zoom;

		if (_transition.IsActive)
		{
			_renderService.FillRectangle(UiCanvas.ScreenBounds, Color.Black * _transition.Blackout);
		}
	}
}
