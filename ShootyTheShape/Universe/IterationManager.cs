using System;
using ShootyTheShape.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.Runtime;
using ShootyTheShape.Ship;
using ShootyTheShape.Universe.Sectors;

namespace ShootyTheShape.Universe;

/// <summary>
/// Owns the rogue-like loop: begin an iteration, count it down, collapse the universe, repeat.
/// </summary>
public sealed class IterationManager
{
	private readonly RogueLikeSettings _settings;
	private readonly ShipState _ship;
	private readonly IItemCatalog _itemCatalog;
	private readonly ISectorGenerator _sectorGenerator;
	private readonly GameSession _gameSession;
	private readonly Random _random;

	/// <summary>Raised after the ship and universe have been reset, so other systems can reset too.</summary>
	public event Action<Iteration> IterationStarted;

	public Iteration Current { get; private set; }
	public CollapseReason LastCollapseReason { get; private set; }

	public IterationManager(
		RogueLikeSettings settings,
		ShipState ship,
		IItemCatalog itemCatalog,
		ISectorGenerator sectorGenerator,
		GameSession gameSession,
		Random random)
	{
		_settings = settings;
		_ship = ship;
		_itemCatalog = itemCatalog;
		_sectorGenerator = sectorGenerator;
		_gameSession = gameSession;
		_random = random;
	}

	public void BeginNextIteration()
	{
		int number = (Current?.Number ?? 0) + 1;
		var clock = new IterationClock(_settings.IterationDuration, _settings.CollapseWarningDuration);
		var sectors = new SectorMap(_random.Next(), _settings.SectorSize, _sectorGenerator);
		Current = new Iteration(number, clock, sectors);

		_ship.ResetForNewIteration();

		if (number == 1)
		{
			AddStartingItems();
		}

		IterationStarted?.Invoke(Current);
		_gameSession.CurrentGameState = GameState.OnBoard;
	}

	private void AddStartingItems()
	{
		foreach (string itemId in _settings.StartingItemIds)
		{
			_ship.TryStore(_itemCatalog.Create(itemId));
		}
	}

	public void Tick(TimeSpan elapsed)
	{
		Current.Clock.Tick(elapsed);

		if (Current.Clock.IsExpired)
		{
			CollapseUniverse(CollapseReason.TimeExpired);
		}
	}

	public void CollapseUniverse(CollapseReason reason)
	{
		if (_gameSession.CurrentGameState == GameState.UniverseCollapse)
		{
			return;
		}

		LastCollapseReason = reason;
		_gameSession.CurrentGameState = GameState.UniverseCollapse;
	}
}
