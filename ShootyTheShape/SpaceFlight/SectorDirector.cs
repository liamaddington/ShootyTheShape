using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Services.Spawning;
using ShootyTheShape.Ui;
using ShootyTheShape.Universe;
using ShootyTheShape.Universe.Sectors;

namespace ShootyTheShape.SpaceFlight;

/// <summary>
/// Tracks which sector the player is in and keeps it populated until it has been cleared.
/// </summary>
internal sealed class SectorDirector
{
	private const float HitPointsPerDangerLevel = .25f;

	//Enemies this close carry on chasing the player into the next sector
	private const float PursuitRange = 1600;

	//Keeps enemies which are only partly on screen from vanishing
	private const int ViewMargin = 200;

	private readonly IterationManager _iterationManager;
	private readonly ISpawnService _spawnService;
	private readonly IContentService _contentService;
	private readonly IRenderService _renderService;
	private readonly NotificationFeed _notifications;

	public Sector CurrentSector { get; private set; }

	//Bosses can chase the player out of the sector they belong to
	private Sector _bossSector;

	public SectorDirector(
		IterationManager iterationManager,
		ISpawnService spawnService,
		IContentService contentService,
		IRenderService renderService,
		NotificationFeed notifications)
	{
		_iterationManager = iterationManager;
		_spawnService = spawnService;
		_contentService = contentService;
		_renderService = renderService;
		_notifications = notifications;

		EntityManager.EnemyKilled += RecordKill;
		_iterationManager.IterationStarted += _ => CurrentSector = null;
	}

	public void Update()
	{
		Sector sector = _iterationManager.Current.Sectors.GetSectorAt(PlayerShip.Instance.Position);

		if (sector != CurrentSector)
		{
			EnterSector(sector);
		}

		if (!PlayerShip.Instance.IsDead)
		{
			SpawnEnemies();
		}
	}

	private void EnterSector(Sector sector)
	{
		CurrentSector = sector;
		sector.IsDiscovered = true;

		RemoveDistantEnemies();

		_contentService.LoadEnemies(sector.EnemySpawns.Concat(sector.BossSpawns).Select(spawn => spawn.EnemyType).ToList());
		_spawnService.SpawnBounds = sector.Bounds;
		_spawnService.BossSpawnPosition = sector.Bounds.Center.ToVector2();
		_spawnService.HitPointMultiplier = 1 + sector.DangerLevel * HitPointsPerDangerLevel;
		_spawnService.PopulateSpawnList(sector.EnemySpawns);
		_spawnService.PopulateBossSpawnList(sector.BossSpawns);

		_notifications.Post($"Entering {sector.Name}", Color.White);
	}

	private void SpawnEnemies()
	{
		if (EntityManager.EnemyCount < Math.Min(CurrentSector.SpawnLimit, CurrentSector.RemainingEnemies))
		{
			_spawnService.SpawnEnemiesUsingSpawnLists();
		}

		if (CurrentSector.IsBossAlive && EntityManager.BossCount == 0)
		{
			_spawnService.SpawnBossesUsingSpawnList();
			_bossSector = CurrentSector;
			_notifications.Post("Something huge lurks at the heart of this sector", Color.Red);
		}
	}

	private void RecordKill(Enemy enemy)
	{
		Sector sector = enemy.IsBoss ? _bossSector : CurrentSector;

		if (sector == null || sector.IsCleared)
		{
			return;
		}

		if (enemy.IsBoss)
		{
			sector.IsBossAlive = false;
		}
		else
		{
			sector.RemainingEnemies = Math.Max(sector.RemainingEnemies - 1, 0);
		}

		if (sector.IsCleared)
		{
			_notifications.Post($"{sector.Name} cleared", Color.LimeGreen);
		}
	}

	private void RemoveDistantEnemies()
	{
		Rectangle view = _renderService.VisibleWorldBounds;
		view.Inflate(ViewMargin, ViewMargin);
		IEnumerable<Enemy> enemies = EntityManager.Enemies.Values.Concat(EntityManager.Bosses.Values);

		foreach (Enemy enemy in enemies)
		{
			bool isInPursuit = Vector2.Distance(enemy.Position, PlayerShip.Instance.Position) <= PursuitRange;

			if (!isInPursuit && !view.Contains(enemy.Position))
			{
				enemy.IsExpired = true;
			}
		}
	}
}
