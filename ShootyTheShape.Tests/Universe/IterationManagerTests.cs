using System;
using Microsoft.Xna.Framework;
using NSubstitute;
using ShootyTheShape.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.OnBoard;
using ShootyTheShape.Runtime;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Universe;
using ShootyTheShape.Universe.Sectors;
using Xunit;

namespace ShootyTheShape.Tests.Universe;

public class IterationManagerTests
{
	private ItemCatalog _catalog { get; } = new(new Random(1));
	private GameSession _session { get; } = new();
	private ShipState _ship { get; }
	private IterationManager _iterationManager { get; }

	public IterationManagerTests()
	{
		var settings = new RogueLikeSettings();
		var hull = new ShipHull();
		_ship = new ShipState(settings, new ShipLoadout(), hull, new ShipInterior(hull));
		_iterationManager = new IterationManager(
			settings, _ship, _catalog, Substitute.For<ISectorGenerator>(), _session, new Random(1));
		_iterationManager.BeginNextIteration();
	}

	[Fact]
	public void IterationLastsThirtyMinutes()
	{
		_iterationManager.Tick(TimeSpan.FromMinutes(30) - TimeSpan.FromSeconds(1));
		Assert.Equal(GameState.OnBoard, _session.CurrentGameState);

		_iterationManager.Tick(TimeSpan.FromSeconds(1));
		Assert.Equal(GameState.UniverseCollapse, _session.CurrentGameState);
		Assert.Equal(CollapseReason.TimeExpired, _iterationManager.LastCollapseReason);
	}

	[Fact]
	public void OnlyVaultItemsAndDecorationsSurviveTheCollapse()
	{
		ItemInstance stored = _catalog.Create("plasma-overcharger");
		ItemInstance equipped = _catalog.Create("ion-thrusters");
		ItemInstance placed = _catalog.Create("lava-lamp");
		_ship.TryStore(stored);
		_ship.TryStore(equipped);
		_ship.TryStore(placed);
		_ship.TryStore(_catalog.Create("heavy-rounds"));
		_ship.Cargo.TryMoveTo(_ship.Vault, stored);
		_ship.TryEquip(equipped);
		_ship.TryPlaceDecoration(placed, new Point(1, 3));

		_iterationManager.CollapseUniverse(CollapseReason.TimeExpired);
		_iterationManager.BeginNextIteration();

		Assert.Same(stored, Assert.Single(_ship.Vault.Items));
		Assert.Empty(_ship.Cargo.Items);
		Assert.Equal(ItemCatalog.PottedFern, Assert.Single(_ship.Decorations.Items).Definition.Id);
		Assert.All(_ship.Loadout.Slots, slot => Assert.True(slot.IsEmpty));
		Assert.Same(placed, _ship.Decor.Placements[new Point(1, 3)]);
	}

	[Fact]
	public void NextIterationHasAFreshUniverse()
	{
		Iteration first = _iterationManager.Current;
		_iterationManager.Tick(TimeSpan.FromMinutes(30));

		_iterationManager.BeginNextIteration();

		Assert.Equal(2, _iterationManager.Current.Number);
		Assert.Equal(TimeSpan.FromMinutes(30), _iterationManager.Current.Clock.Remaining);
		Assert.NotSame(first.Sectors, _iterationManager.Current.Sectors);
		Assert.Equal(GameState.OnBoard, _session.CurrentGameState);
	}

	[Fact]
	public void FirstCollapseReasonIsKept()
	{
		_iterationManager.CollapseUniverse(CollapseReason.ShipDestroyed);
		_iterationManager.Tick(TimeSpan.FromHours(1));

		Assert.Equal(CollapseReason.ShipDestroyed, _iterationManager.LastCollapseReason);
	}
}
