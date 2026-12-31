using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Ship.Hull;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// The inside of the ship, where every brick of its hull is a floor tile. Tiles use the same coordinates as
/// the hull, so 0, 0 is the top left of the core and parts can have negative ones.
/// The stations are all in the core, as it is the only piece which never changes.
/// </summary>
public sealed class ShipInterior
{
	public const int TileSize = 36;

	private const float InteractionRange = 28;

	private readonly ShipHull _hull;
	private HashSet<Point> _hullTiles;

	/// <summary>Where the crew are standing when they board.</summary>
	public Vector2 EntryPosition => GetTileCentre(new Point(5, 2));

	/// <summary>The middle of the core.</summary>
	public Vector2 Centre => new Vector2(ShipHull.CoreSize * TileSize / 2f);

	/// <summary>Every tile of the ship, including those underneath stations.</summary>
	public IReadOnlyList<HullBrick> Tiles { get; private set; }

	public IReadOnlyList<ShipStation> Stations { get; } = new[]
	{
		new ShipStation(StationType.Helm, "Helm", "Launch into space", new Rectangle(4, 0, 2, 1), Color.SteelBlue),
		new ShipStation(StationType.CargoHold, "Cargo", "Manage cargo and equipment", new Rectangle(0, 0, 2, 1), Color.Peru),
		new ShipStation(StationType.Decorations, "Decor", "Choose a decoration", new Rectangle(0, 5, 2, 1), Color.SeaGreen),
		new ShipStation(StationType.Vault, "Vault", "Open the Continuum Vault", new Rectangle(2, 2, 2, 2), Color.Goldenrod),
		new ShipStation(StationType.Shipyard, "Shipyard", "Change the ship's parts", new Rectangle(4, 5, 2, 1), Color.IndianRed)
	};

	public ShipInterior(ShipHull hull)
	{
		_hull = hull;
		_hull.Changed += MatchHull;
		MatchHull();
	}

	public bool IsFloorTile(Point tile)
	{
		return _hullTiles.Contains(tile) && !Stations.Any(station => station.Tiles.Contains(tile));
	}

	public Rectangle GetTileBounds(Point tile)
	{
		return new Rectangle(tile.X * TileSize, tile.Y * TileSize, TileSize, TileSize);
	}

	public Rectangle GetStationBounds(ShipStation station)
	{
		return new Rectangle(
			station.Tiles.X * TileSize,
			station.Tiles.Y * TileSize,
			station.Tiles.Width * TileSize,
			station.Tiles.Height * TileSize);
	}

	public Vector2 GetTileCentre(Point tile)
	{
		return (tile.ToVector2() + new Vector2(.5f)) * TileSize;
	}

	public Point GetTileAt(Vector2 position)
	{
		return new Point((int)Math.Floor(position.X / TileSize), (int)Math.Floor(position.Y / TileSize));
	}

	/// <summary>Whether someone of the given size can stand somewhere without touching a wall or station.</summary>
	public bool CanStandAt(Vector2 position, float radius)
	{
		Point first = GetTileAt(position - new Vector2(radius));
		Point last = GetTileAt(position + new Vector2(radius));

		for (int x = first.X; x <= last.X; x++)
		{
			for (int y = first.Y; y <= last.Y; y++)
			{
				var tile = new Point(x, y);

				if (!IsFloorTile(tile) && GetDistance(GetTileBounds(tile), position) < radius)
				{
					return false;
				}
			}
		}

		return true;
	}

	/// <returns>The closest station within reach, or null.</returns>
	public ShipStation GetStationInReach(Vector2 position)
	{
		return Stations
			.Where(station => GetDistanceTo(station, position) <= InteractionRange)
			.OrderBy(station => GetDistanceTo(station, position))
			.FirstOrDefault();
	}

	private void MatchHull()
	{
		Tiles = _hull.Bricks.ToList();
		_hullTiles = Tiles.Select(tile => tile.Cell).ToHashSet();
	}

	private float GetDistanceTo(ShipStation station, Vector2 position)
	{
		return GetDistance(GetStationBounds(station), position);
	}

	private static float GetDistance(Rectangle bounds, Vector2 position)
	{
		var closestPoint = new Vector2(
			MathHelper.Clamp(position.X, bounds.Left, bounds.Right),
			MathHelper.Clamp(position.Y, bounds.Top, bounds.Bottom));

		return Vector2.Distance(position, closestPoint);
	}
}
