using System;
using System.Collections.Generic;
using System.Linq;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// The layout of the ship's only room, as a grid of tiles.
/// </summary>
public sealed class ShipInterior
{
	public const int TileSize = 80;

	private const float InteractionRange = 70;

	public Point SizeInTiles { get; } = new Point(18, 9);

	/// <summary>Where the crew are standing when they board.</summary>
	public Vector2 EntryPosition => GetTileCentre(new Point(8, 2));

	public Rectangle Bounds => new Rectangle(0, 0, SizeInTiles.X * TileSize, SizeInTiles.Y * TileSize);

	public IReadOnlyList<ShipStation> Stations { get; } = new[]
	{
		new ShipStation(StationType.Helm, "Helm", "Launch into space", new Rectangle(8, 0, 2, 1), Color.SteelBlue),
		new ShipStation(StationType.CargoHold, "Cargo", "Manage cargo and equipment", new Rectangle(0, 3, 1, 3), Color.Peru),
		new ShipStation(StationType.Decorations, "Decor", "Choose a decoration", new Rectangle(8, 8, 2, 1), Color.SeaGreen),
		new ShipStation(StationType.Vault, "Vault", "Open the Continuum Vault", new Rectangle(17, 3, 1, 3), Color.Goldenrod),
		new ShipStation(StationType.Shipyard, "Shipyard", "Change the ship's parts", new Rectangle(3, 8, 3, 1), Color.IndianRed)
	};

	public bool IsFloorTile(Point tile)
	{
		return new Rectangle(Point.Zero, SizeInTiles).Contains(tile) &&
			!Stations.Any(station => station.Tiles.Contains(tile));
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
		return GetTileBounds(tile).Center.ToVector2();
	}

	public Point GetTileAt(Vector2 position)
	{
		return new Point((int)Math.Floor(position.X / TileSize), (int)Math.Floor(position.Y / TileSize));
	}

	/// <summary>Whether someone of the given size can stand somewhere without touching a wall or station.</summary>
	public bool CanStandAt(Vector2 position, float radius)
	{
		return position.X >= radius &&
			position.Y >= radius &&
			position.X <= Bounds.Right - radius &&
			position.Y <= Bounds.Bottom - radius &&
			Stations.All(station => GetDistanceTo(station, position) >= radius);
	}

	/// <returns>The closest station within reach, or null.</returns>
	public ShipStation GetStationInReach(Vector2 position)
	{
		return Stations
			.Where(station => GetDistanceTo(station, position) <= InteractionRange)
			.OrderBy(station => GetDistanceTo(station, position))
			.FirstOrDefault();
	}

	private float GetDistanceTo(ShipStation station, Vector2 position)
	{
		Rectangle bounds = GetStationBounds(station);
		var closestPoint = new Vector2(
			MathHelper.Clamp(position.X, bounds.Left, bounds.Right),
			MathHelper.Clamp(position.Y, bounds.Top, bounds.Bottom));

		return Vector2.Distance(position, closestPoint);
	}
}
