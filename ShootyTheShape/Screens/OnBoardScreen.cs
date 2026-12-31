using System;
using ShootyTheShape.Enums;
using ShootyTheShape.OnBoard;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.OnBoard.Panels;
using ShootyTheShape.Runtime;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;
using ShootyTheShape.Universe;

namespace ShootyTheShape.Screens;

/// <summary>
/// The player's home base, where they walk around the ship to manage and decorate it.
/// </summary>
internal sealed class OnBoardScreen : IGameScreen
{
	private readonly RogueLikeSettings _settings;
	private readonly GameSession _gameSession;
	private readonly IterationManager _iterationManager;
	private readonly ShipState _ship;
	private readonly ShipInterior _interior;
	private readonly ShipInteriorView _interiorView;
	private readonly CrewMember _crew;
	private readonly DecorationTool _decorationTool;
	private readonly CargoPanel _cargoPanel;
	private readonly DecorationPanel _decorationPanel;
	private readonly VaultPanel _vaultPanel;
	private readonly ShipyardPanel _shipyardPanel;
	private readonly CollapseClockView _clockView;
	private readonly ShipDefencesView _defencesView;
	private readonly NotificationFeed _notifications;
	private readonly IInputService _inputService;
	private readonly UiCanvas _canvas;

	private IShipPanel openPanel;

	public GameState State => GameState.OnBoard;

	public OnBoardScreen(
		RogueLikeSettings settings,
		GameSession gameSession,
		IterationManager iterationManager,
		ShipState ship,
		ShipInterior interior,
		ShipInteriorView interiorView,
		CrewMember crew,
		DecorationTool decorationTool,
		CargoPanel cargoPanel,
		DecorationPanel decorationPanel,
		VaultPanel vaultPanel,
		ShipyardPanel shipyardPanel,
		CollapseClockView clockView,
		ShipDefencesView defencesView,
		NotificationFeed notifications,
		IInputService inputService,
		UiCanvas canvas)
	{
		_settings = settings;
		_gameSession = gameSession;
		_iterationManager = iterationManager;
		_ship = ship;
		_interior = interior;
		_interiorView = interiorView;
		_crew = crew;
		_decorationTool = decorationTool;
		_cargoPanel = cargoPanel;
		_decorationPanel = decorationPanel;
		_vaultPanel = vaultPanel;
		_shipyardPanel = shipyardPanel;
		_clockView = clockView;
		_defencesView = defencesView;
		_notifications = notifications;
		_inputService = inputService;
		_canvas = canvas;
	}

	public void Enter()
	{
		openPanel = null;
		_decorationTool.Cancel();
		_crew.ReturnToEntry();
	}

	public void Update()
	{
		TimeSpan elapsed = GameRoot.GameTime.ElapsedGameTime;
		_notifications.Update(elapsed);

		if (_inputService.SwitchViewPressed())
		{
			Launch();
		}
		else if (openPanel != null)
		{
			UpdateOpenPanel();
		}
		else
		{
			UpdateRoom();
		}

		if (_settings.ClockRunsOnBoard)
		{
			_iterationManager.Tick(elapsed);
		}
	}

	public void Draw()
	{
		_interiorView.Draw(_ship.Decor, _crew);

		if (openPanel == null)
		{
			_decorationTool.Draw();
			DrawPrompt();
		}

		_clockView.Draw(_iterationManager.Current, isPaused: !_settings.ClockRunsOnBoard);

		if (openPanel == null)
		{
			_notifications.Draw();
		}
		else
		{
			openPanel.Draw();
			_notifications.DrawAboveWindow();
		}

		_defencesView.Draw();
	}

	private void UpdateOpenPanel()
	{
		if (_inputService.InteractPressed())
		{
			openPanel = null;
			return;
		}

		openPanel.Update();

		if (_decorationTool.IsPlacing)
		{
			openPanel = null;
		}
	}

	private void UpdateRoom()
	{
		_crew.Walk(new Vector2(_inputService.GetSteeringInput(), -_inputService.GetThrottleInput()));
		_decorationTool.Update();

		ShipStation station = _interior.GetStationInReach(_crew.Position);

		if (station != null && !_decorationTool.IsPlacing && _inputService.InteractPressed())
		{
			UseStation(station.Type);
		}
	}

	private void UseStation(StationType station)
	{
		switch (station)
		{
			case StationType.Helm:
				Launch();
				break;
			case StationType.CargoHold:
				OpenPanel(_cargoPanel);
				break;
			case StationType.Decorations:
				OpenPanel(_decorationPanel);
				break;
			case StationType.Vault:
				OpenPanel(_vaultPanel);
				break;
			case StationType.Shipyard:
				OpenPanel(_shipyardPanel);
				break;
			default:
				throw new ArgumentOutOfRangeException(nameof(station), station, null);
		}
	}

	private void OpenPanel(IShipPanel panel)
	{
		openPanel = panel;
		openPanel.Open();
	}

	private void Launch()
	{
		_gameSession.CurrentGameState = GameState.SpaceFlight;
	}

	private void DrawPrompt()
	{
		var position = new Vector2(UiCanvas.ScreenSize.X / 2f, 970);

		if (_decorationTool.IsPlacing)
		{
			_canvas.CentredText("[Left click] Place   [Right click] Cancel", position, Color.White);
			return;
		}

		ShipStation station = _interior.GetStationInReach(_crew.Position);
		string prompt = station == null
			? "[WASD] Walk   [E] Use a station   [Right click] Pick up a decoration   [Tab] Launch"
			: $"[E] {station.Prompt}   [Tab] Launch";

		_canvas.CentredText(prompt, position, station == null ? Color.Gray : Color.White);
	}
}
