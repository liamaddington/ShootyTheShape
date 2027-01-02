using System;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.Managers;
using ShootyTheShape.PlayAreas;
using ShootyTheShape.Runtime;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Ship;
using ShootyTheShape.SpaceFlight;
using ShootyTheShape.Ui;
using ShootyTheShape.Universe;
using ShootyTheShape.Universe.Sectors;

namespace ShootyTheShape.Screens;

/// <summary>
/// Flying around the universe and shooting things. Space is frozen while the player is elsewhere.
/// </summary>
internal sealed class SpaceFlightScreen : IGameScreen
{
	private const float DespawnRange = 4000;

	private readonly RogueLikeSettings _settings;
	private readonly GameSession _gameSession;
	private readonly IterationManager _iterationManager;
	private readonly SectorDirector _sectorDirector;
	private readonly SectorRenderer _sectorRenderer;
	private readonly LootDirector _lootDirector;
	private readonly ShipState _ship;
	private readonly ViewZoom _viewZoom;
	private readonly FlightHud _hud;
	private readonly NotificationFeed _notifications;
	private readonly IInputService _inputService;
	private readonly IRenderService _renderService;

	public GameState State => GameState.SpaceFlight;

	public SpaceFlightScreen(
		RogueLikeSettings settings,
		GameSession gameSession,
		IterationManager iterationManager,
		SectorDirector sectorDirector,
		SectorRenderer sectorRenderer,
		LootDirector lootDirector,
		ShipState ship,
		ViewZoom viewZoom,
		FlightHud hud,
		NotificationFeed notifications,
		IInputService inputService,
		IRenderService renderService)
	{
		_settings = settings;
		_gameSession = gameSession;
		_iterationManager = iterationManager;
		_sectorDirector = sectorDirector;
		_sectorRenderer = sectorRenderer;
		_lootDirector = lootDirector;
		_ship = ship;
		_viewZoom = viewZoom;
		_hud = hud;
		_notifications = notifications;
		_inputService = inputService;
		_renderService = renderService;

		_iterationManager.IterationStarted += _ => ResetSpace();
	}

	public void Enter()
	{
		GameRoot.PlayArea = new OpenPlayArea(() => PlayerShip.Instance.Position, DespawnRange);
		_renderService.ViewDistance = _viewZoom.ViewDistance;
		_renderService.SnapCameraPosition(PlayerShip.Instance.Position);

		//The transition draws space before it starts updating, so the sector has to be known already
		_sectorDirector.Update();
	}

	public void Update()
	{
		TimeSpan elapsed = GameRoot.GameTime.ElapsedGameTime;

		_sectorDirector.Update();
		EntityManager.Update();
		_notifications.Update(elapsed);
		_viewZoom.Update(_inputService.GetZoomInput());
		_renderService.ViewDistance = _viewZoom.ViewDistance;
		_renderService.SetCameraPosition(PlayerShip.Instance.Position);

		if (GameRoot.DebugModeStats)
		{
			RunDebugCommands();
		}

		if (_inputService.SwitchViewPressed() && !PlayerShip.Instance.IsDead)
		{
			_gameSession.CurrentGameState = GameState.OnBoard;
		}

		if (_inputService.RepairPressed() && !PlayerShip.Instance.IsDead)
		{
			UseRepairKit();
		}

		if (PlayerShip.Instance.IsLost)
		{
			_iterationManager.CollapseUniverse(CollapseReason.ShipDestroyed);
		}

		_iterationManager.Tick(elapsed);
	}

	public void Draw()
	{
		_sectorRenderer.Draw(_iterationManager.Current.Sectors);
		EntityManager.Draw();
		_hud.Draw();
		_notifications.Draw();
	}

	private void UseRepairKit()
	{
		ItemInstance kit = _ship.FindRepairKit();

		if (kit == null)
		{
			_notifications.Post("No repair kits in the cargo hold", Color.Orange);
			return;
		}

		bool wasUsed = _ship.TryRepair(kit);
		_notifications.Post(
			wasUsed ? $"Used {kit.Definition.Name}" : "The hull is not damaged",
			wasUsed ? Color.LightGreen : Color.Orange);
	}

	private void RunDebugCommands()
	{
		if (_inputService.DebugSkipTimePressed())
		{
			_iterationManager.Current.Clock.SkipTo(TimeSpan.FromSeconds(15));
		}

		if (_inputService.DebugSpawnLootPressed())
		{
			_lootDirector.DropRandomItem(PlayerShip.Instance.Position + new Vector2(150, 0));
		}
	}

	private void ResetSpace()
	{
		EntityManager.RemoveAllExceptPlayers();
		_notifications.Clear();
		CurrentGameStats.KillCounter = 0;
		CurrentGameStats.BossKillCounter = 0;

		Vector2 homeCentre = SectorCoordinate.Home.GetBounds(_settings.SectorSize).Center.ToVector2();
		PlayerShip.Instance.Reset(homeCentre);
	}
}
