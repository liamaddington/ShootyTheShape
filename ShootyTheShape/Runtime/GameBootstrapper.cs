using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Entities.Projectiles.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.Managers;
using ShootyTheShape.Menus.MainMenu;
using ShootyTheShape.OnBoard;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.OnBoard.Panels;
using ShootyTheShape.Screens;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Services.Spawning;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.SpaceFlight;
using ShootyTheShape.Ui;
using ShootyTheShape.Universe;
using ShootyTheShape.Universe.Sectors;
using ShootyTheShape.Universe.Sectors.Templates;

namespace ShootyTheShape.Runtime;

public sealed class GameBootstrapper
{
	private const string ContentRoot = "Content";

	private GameRoot _game { get; }
	private IServiceProvider _serviceProvider { get; }

	public IInputService Input { get; private set; }
	public ScreenStateManager ScreenStateManager { get; private set; }

	public GameBootstrapper(GameRoot game, GameSession gameSession)
	{
		_game = game;
		_serviceProvider = BuildServiceProvider(gameSession);
	}

	public void Initialize()
	{
		IContentService contentService = _serviceProvider.GetRequiredService<IContentService>();
		IAudioService audioService = _serviceProvider.GetRequiredService<IAudioService>();
		IRenderService renderService = _serviceProvider.GetRequiredService<IRenderService>();
		IInputService inputService = _serviceProvider.GetRequiredService<IInputService>();

		LoadAssets(contentService, audioService);
		ConfigureAudio();

		var playerShip = PlayerShip.Create(
			contentService,
			audioService,
			renderService,
			inputService,
			_serviceProvider.GetRequiredService<IShipStats>(),
			_serviceProvider.GetRequiredService<ShipHull>(),
			_serviceProvider.GetRequiredService<ShipState>().Defences);
		EntityManager.Add(playerShip);
		renderService.SetCameraPosition(playerShip.Position);

		Input = _serviceProvider.GetRequiredService<IInputService>();
		ScreenStateManager = _serviceProvider.GetRequiredService<ScreenStateManager>();

		//The screens must exist first, as they and their systems listen for iterations starting
		_serviceProvider.GetRequiredService<IterationManager>().BeginNextIteration();
	}

	public void Dispose()
	{
		if (_serviceProvider is IDisposable disposableServiceProvider)
		{
			disposableServiceProvider.Dispose();
		}
	}

	private IServiceProvider BuildServiceProvider(GameSession gameSession)
	{
		var services = new ServiceCollection();
		services.AddSingleton(gameSession);
		services.AddSingleton<IContentService>(_ => new ContentService(_game.Services, ContentRoot));
		services.AddSingleton<IAudioService>(_ => new AudioService(_game.Services, ContentRoot));
		services.AddSingleton<IRenderService>(_ => CreateRenderService());
		services.AddSingleton<IInputService>(serviceProvider => new InputService(
			_game,
			serviceProvider.GetRequiredService<IRenderService>()));
		services.AddSingleton<ISpawnService, SpawnService>();
		services.AddSingleton<MainMenu>(serviceProvider => new MainMenu(
			serviceProvider.GetRequiredService<IInputService>(),
			serviceProvider.GetRequiredService<IContentService>(),
			serviceProvider.GetRequiredService<IRenderService>(),
			serviceProvider.GetRequiredService<GameSession>(),
			_game.Exit));
		services.AddSingleton<BoardingTransition>();
		services.AddSingleton<ScreenStateManager>();

		AddUniverse(services);
		AddShip(services);
		AddUi(services);
		AddScreens(services);

		return services.BuildServiceProvider();
	}

	private static void AddUniverse(IServiceCollection services)
	{
		services.AddSingleton(new Random());
		services.AddSingleton(new RogueLikeSettings());
		services.AddSingleton<IterationManager>();

		//Add new kinds of sector here
		services.AddSingleton<ISectorTemplate, DriftSectorTemplate>();
		services.AddSingleton<ISectorTemplate, SkirmishSectorTemplate>();
		services.AddSingleton<ISectorTemplate, BossLairSectorTemplate>();
		services.AddSingleton<ISectorGenerator, SectorGenerator>();

		services.AddSingleton<SectorDirector>();
		services.AddSingleton<SectorRenderer>();
		services.AddSingleton<LootDirector>();
		services.AddSingleton<Radar>();
		services.AddSingleton(new ViewSettings());
		services.AddSingleton<ViewZoom>();
	}

	private static void AddShip(IServiceCollection services)
	{
		services.AddSingleton<IItemCatalog>(serviceProvider => new ItemCatalog(serviceProvider.GetRequiredService<Random>()));
		services.AddSingleton<LootTable>();

		services.AddSingleton<ShipInterior>();
		services.AddSingleton<ShipLoadout>();
		services.AddSingleton<ShipHull>();
		services.AddSingleton<ShipState>();
		services.AddSingleton<CrewMember>();

		//Add anything else which should affect the ship's stats here
		services.AddSingleton<IStatModifierSource>(serviceProvider => serviceProvider.GetRequiredService<ShipLoadout>());
		services.AddSingleton<IStatModifierSource>(serviceProvider => serviceProvider.GetRequiredService<ShipHull>());
		services.AddSingleton<IStatModifierSource>(serviceProvider => serviceProvider.GetRequiredService<CrewMember>());
		services.AddSingleton<IShipStats, ShipStats>();
	}

	private static void AddUi(IServiceCollection services)
	{
		services.AddSingleton<UiCanvas>();
		services.AddSingleton<NotificationFeed>();
		services.AddSingleton<CollapseClockView>();
		services.AddSingleton<ShipDefencesView>();
		services.AddSingleton<RadarView>();
		services.AddSingleton<FlightHud>();
		services.AddSingleton<ShipInteriorView>();
		services.AddSingleton<DecorationTool>();
		services.AddSingleton<CargoPanel>();
		services.AddSingleton<DecorationPanel>();
		services.AddSingleton<VaultPanel>();
		services.AddSingleton<ShipyardPanel>();
	}

	private static void AddScreens(IServiceCollection services)
	{
		services.AddSingleton<IGameScreen, MainMenuScreen>();
		services.AddSingleton<IGameScreen, SpaceFlightScreen>();
		services.AddSingleton<IGameScreen, OnBoardScreen>();
		services.AddSingleton<IGameScreen, UniverseCollapseScreen>();
	}

	private IRenderService CreateRenderService()
	{
		PresentationParameters presentationParameters = _game.GraphicsDevice.PresentationParameters;

		return new RenderService(
			_game,
			_game.GraphicsDevice,
			presentationParameters.BackBufferWidth,
			presentationParameters.BackBufferHeight,
			false,
			presentationParameters.BackBufferFormat,
			DepthFormat.Depth24,
			new SpriteBatch(_game.GraphicsDevice));
	}

	private static void LoadAssets(IContentService contentService, IAudioService audioService)
	{
		contentService.LoadBackgrounds();
		contentService.LoadButtons();
		contentService.LoadFonts();
		contentService.LoadHudElements();
		contentService.LoadBulletType(BulletTypes.Bullet);
		audioService.LoadBgm();
		audioService.LoadSfx();
	}

	private static void ConfigureAudio()
	{
		SoundEffect.MasterVolume = 0.5f;
		MediaPlayer.IsRepeating = true;
		MediaPlayer.Volume = 0.5f;
	}
}
