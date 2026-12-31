using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.OnBoard;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.Universe;
using Xunit;

namespace ShootyTheShape.Tests.Ship;

public class ShipHullTests
{
	private readonly ItemCatalog _catalog = new();
	private readonly ShipHull _hull = new();
	private readonly ShipInterior _interior;
	private readonly ShipState _ship;

	private HullSlot Cockpit => GetSlot(HullSide.Front);
	private HullSlot PortWing => GetSlot(HullSide.Port);
	private HullSlot StarboardWing => GetSlot(HullSide.Starboard);

	public ShipHullTests()
	{
		_interior = new ShipInterior(_hull);
		_ship = new ShipState(new RogueLikeSettings(), new ShipLoadout(), _hull, _interior);
	}

	[Fact]
	public void DefaultShipIsCompleteAndHasNoBonuses()
	{
		Assert.Equal(36, _hull.Core.Count);
		Assert.All(_hull.Slots, slot => Assert.True(slot.IsStandard));
		Assert.Empty(_hull.Modifiers);
		AssertIsOnePiece();
		AssertCrewCanWalkEverywhere();
	}

	[Fact]
	public void EveryPartAttachesToTheShipInItsSlots()
	{
		foreach (ItemDefinition definition in _catalog.Definitions.Where(definition => definition.Category == ItemCategory.ShipPart))
		{
			foreach (HullSlot slot in _hull.Slots.Where(slot => slot.Segment == definition.Part.Segment))
			{
				Assert.True(_ship.TryFitPart(AddToShip(definition.Id), slot));
				AssertIsOnePiece();
				AssertCrewCanWalkEverywhere();
				_ship.ResetForNewIteration();
			}
		}
	}

	[Fact]
	public void EverySegmentHasPartsToFind()
	{
		foreach (HullSegment segment in Enum.GetValues<HullSegment>())
		{
			Assert.Contains(_catalog.Definitions, definition => definition.Part?.Segment == segment);
		}
	}

	[Fact]
	public void ShipFacesUpInsideAndRightInItsTexture()
	{
		Assert.All(GetCells(Cockpit), cell => Assert.True(cell.Y < 0));
		Assert.All(GetCells(PortWing), cell => Assert.True(cell.X < 0));

		Color[] pixels = HullPainter.Paint(Cockpit.Bricks);
		IEnumerable<int> paintedColumns = Enumerable.Range(0, pixels.Length)
			.Where(i => pixels[i].A > 0)
			.Select(i => i % HullPainter.TextureSize);

		Assert.All(paintedColumns, x => Assert.True(x > HullPainter.TextureSize / 2));

		Color[] portPixels = HullPainter.Paint(PortWing.Bricks);
		IEnumerable<int> paintedRows = Enumerable.Range(0, portPixels.Length)
			.Where(i => portPixels[i].A > 0)
			.Select(i => i / HullPainter.TextureSize);

		Assert.All(paintedRows, y => Assert.True(y < HullPainter.TextureSize / 2));
	}

	[Fact]
	public void PartsOnlyFitTheirOwnSegment()
	{
		ItemInstance wing = AddToShip("swept-wing");
		ItemInstance equipment = AddToShip("ion-thrusters");

		Assert.False(_ship.TryFitPart(wing, Cockpit));
		Assert.False(_ship.TryFitPart(equipment, GetSlot(HullSide.Rear)));
		Assert.False(_ship.TryEquip(wing));
		Assert.Equal(2, _ship.Cargo.Items.Count);
	}

	[Fact]
	public void WingsMirrorEachOther()
	{
		_ship.TryFitPart(AddToShip("razor-wing"), PortWing);
		_ship.TryFitPart(AddToShip("razor-wing"), StarboardWing);

		IEnumerable<Point> mirroredPort = GetCells(PortWing).Select(cell => new Point(ShipHull.CoreSize - 1 - cell.X, cell.Y));

		Assert.Equal(mirroredPort.ToHashSet(), GetCells(StarboardWing).ToHashSet());
	}

	[Fact]
	public void EachWingAddsItsOwnBonus()
	{
		var stats = new ShipStats(new[] { _hull });

		_ship.TryFitPart(AddToShip("razor-wing"), PortWing);
		Assert.Equal(1.25f, stats.GetMultiplier(StatType.ShipHandling));

		_ship.TryFitPart(AddToShip("razor-wing"), StarboardWing);
		Assert.Equal(1.5f, stats.GetMultiplier(StatType.ShipHandling));
	}

	[Fact]
	public void SwappingPartsWithAFullCargoHoldLosesNothing()
	{
		ItemInstance first = AddToShip("needle-cockpit");
		_ship.TryFitPart(first, Cockpit);
		ItemInstance second = AddToShip("command-canopy");
		FillCargo();

		Assert.True(_ship.TryFitPart(second, Cockpit));
		Assert.Same(second, Cockpit.Item);
		Assert.Contains(first, _ship.Cargo.Items);
		Assert.True(_ship.Cargo.IsFull);
	}

	[Fact]
	public void RemovingAPartGoesBackToTheStandardOneIfThereIsRoom()
	{
		ShipPart standard = Cockpit.Part;
		ItemInstance item = AddToShip("needle-cockpit");
		_ship.TryFitPart(item, Cockpit);
		FillCargo();

		Assert.False(_ship.TryRemovePart(Cockpit));
		Assert.Same(item, Cockpit.Item);

		_ship.Cargo.Remove(_ship.Cargo.Items[0]);

		Assert.True(_ship.TryRemovePart(Cockpit));
		Assert.Same(standard, Cockpit.Part);
		Assert.Contains(item, _ship.Cargo.Items);
	}

	[Fact]
	public void NewIterationStartsWithTheDefaultShip()
	{
		_ship.TryFitPart(AddToShip("needle-cockpit"), Cockpit);
		int changes = 0;
		_hull.Changed += () => changes++;

		_ship.ResetForNewIteration();

		Assert.True(Cockpit.IsStandard);
		Assert.Equal(1, changes);
	}

	[Fact]
	public void InteriorMatchesTheShipAsItIsBuilt()
	{
		_ship.TryFitPart(AddToShip("razor-wing"), PortWing);

		Assert.Equal(_hull.Bricks, _interior.Tiles);
		Assert.All(GetCells(PortWing), cell => Assert.True(_interior.IsFloorTile(cell)));
		Assert.False(_interior.IsFloorTile(new Point(-7, 6)));
	}

	[Fact]
	public void ChangingThePieceReturnsOnlyItsDecorationsToStorage()
	{
		ItemInstance inPortWing = PlaceDecoration(new Point(-2, 3));
		ItemInstance inStarboardWing = PlaceDecoration(new Point(7, 3));
		ItemInstance inCore = PlaceDecoration(new Point(1, 3));

		_ship.TryFitPart(AddToShip("gun-wing"), PortWing);

		Assert.Same(inPortWing, Assert.Single(_ship.Decorations.Items));
		Assert.Equal(new[] { inStarboardWing, inCore }.ToHashSet(), _ship.Decor.Placements.Values.ToHashSet());

		inPortWing = PlaceDecoration(new Point(-2, 3));
		_ship.TryRemovePart(PortWing);

		Assert.Contains(inPortWing, _ship.Decorations.Items);
	}

	[Fact]
	public void SwappingForAPartOfTheSameShapeKeepsItsDecorations()
	{
		_ship.TryFitPart(AddToShip("gun-wing"), PortWing);
		ItemInstance decoration = PlaceDecoration(new Point(-2, 3));

		_ship.TryFitPart(AddToShip("gun-wing"), PortWing);

		Assert.Same(decoration, _ship.Decor.Placements[new Point(-2, 3)]);
	}

	[Fact]
	public void DecorationsInPartsLostToTheCollapseAreStored()
	{
		_ship.TryFitPart(AddToShip("gun-wing"), PortWing);
		ItemInstance inWing = PlaceDecoration(new Point(-2, 3));
		ItemInstance inCore = PlaceDecoration(new Point(1, 3));

		_ship.ResetForNewIteration();

		Assert.Same(inWing, Assert.Single(_ship.Decorations.Items));
		Assert.Same(inCore, Assert.Single(_ship.Decor.Placements.Values));
	}

	[Fact]
	public void PartsMustFitInTheirSpace()
	{
		Assert.Throws<ArgumentException>(() => new ShipPart(HullSegment.Cockpit, Color.White, "#######"));
		Assert.Throws<ArgumentException>(() => new ShipPart(HullSegment.EngineBay, Color.White, "#", "#", "#", "#", "#", "#", "#", "#", "#"));
		Assert.Throws<ArgumentException>(() => new ShipPart(HullSegment.Wing, Color.White, "##", "#"));
	}

	//Explores in steps the size the crew really walk in, so gaps too tight for them are found
	private void AssertCrewCanWalkEverywhere()
	{
		const int step = 4;
		var visited = new HashSet<Point>();
		var toVisit = new Queue<Point>();
		toVisit.Enqueue(_interior.EntryPosition.ToPoint());

		while (toVisit.Count > 0)
		{
			Point position = toVisit.Dequeue();

			if (visited.Contains(position) || !_interior.CanStandAt(position.ToVector2(), CrewMember.Radius))
			{
				continue;
			}

			visited.Add(position);
			toVisit.Enqueue(position + new Point(step, 0));
			toVisit.Enqueue(position - new Point(step, 0));
			toVisit.Enqueue(position + new Point(0, step));
			toVisit.Enqueue(position - new Point(0, step));
		}

		HashSet<Point> reached = visited.Select(position => _interior.GetTileAt(position.ToVector2())).ToHashSet();
		Assert.Equal(_interior.Tiles.Select(tile => tile.Cell).Where(_interior.IsFloorTile).ToHashSet(), reached);
		Assert.All(_interior.Stations, station =>
			Assert.Contains(visited, position => _interior.GetStationInReach(position.ToVector2()) == station));
	}

	private ItemInstance PlaceDecoration(Point tile)
	{
		ItemInstance item = _ship.Decorations.Items.FirstOrDefault() ?? AddToShip("lava-lamp");
		Assert.True(_ship.TryPlaceDecoration(item, tile));
		return item;
	}

	//Every brick can be reached from the core, and no two are in the same place
	private void AssertIsOnePiece()
	{
		List<Point> cells = _hull.Bricks.Select(brick => brick.Cell).ToList();
		var unreached = cells.ToHashSet();
		Assert.Equal(cells.Count, unreached.Count);

		var toVisit = new Queue<Point>();
		toVisit.Enqueue(Point.Zero);
		unreached.Remove(Point.Zero);

		while (toVisit.Count > 0)
		{
			Point cell = toVisit.Dequeue();

			foreach (Point step in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
			{
				if (unreached.Remove(cell + step))
				{
					toVisit.Enqueue(cell + step);
				}
			}
		}

		Assert.Empty(unreached);
	}

	private static IEnumerable<Point> GetCells(HullSlot slot)
	{
		return slot.Bricks.Select(brick => brick.Cell);
	}

	private HullSlot GetSlot(HullSide side)
	{
		return _hull.Slots.Single(slot => slot.Side == side);
	}

	private ItemInstance AddToShip(string itemId)
	{
		ItemInstance item = _catalog.Create(itemId);
		Assert.True(_ship.TryStore(item));
		return item;
	}

	private void FillCargo()
	{
		while (!_ship.Cargo.IsFull)
		{
			AddToShip("plasma-accelerator");
		}
	}
}
