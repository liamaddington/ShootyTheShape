using System.Collections.Generic;
using ShootyTheShape.Items;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Decor;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// Draws the inside of the ship, and converts between it and the screen.
/// </summary>
internal sealed class ShipInteriorView
{
	private const int WallThickness = 8;
	private const float DecorationSize = ShipInterior.TileSize * .75f;

	private static readonly Color WallColor = new Color(70, 78, 96);
	private static readonly Color FloorShade = new Color(18, 21, 30);
	private static readonly Vector2 ScreenCentre = new Vector2(960, 533);

	private readonly UiCanvas _canvas;
	private readonly ShipInterior _interior;
	private readonly Point _offset;

	public ShipInteriorView(UiCanvas canvas, ShipInterior interior)
	{
		_canvas = canvas;
		_interior = interior;
		_offset = (ScreenCentre - interior.Centre).ToPoint();
	}

	public Point GetTileAt(Vector2 screenPosition)
	{
		return _interior.GetTileAt(screenPosition - _offset.ToVector2());
	}

	public void Draw(DecorLayout decor, CrewMember crew)
	{
		_canvas.Fill(UiCanvas.ScreenBounds, new Color(6, 8, 16));
		DrawFloor();
		DrawStations();
		DrawDecorations(decor);
		DrawCrew(crew);
	}

	public void DrawPlacementPreview(Point tile, ItemInstance item, bool canPlace)
	{
		Rectangle bounds = ToScreen(_interior.GetTileBounds(tile));

		_canvas.Fill(bounds, (canPlace ? Color.LimeGreen : Color.Red) * .3f);
		DrawDecoration(tile, item, .6f);
	}

	public void HighlightTile(Point tile)
	{
		_canvas.Outline(ToScreen(_interior.GetTileBounds(tile)), Color.White * .5f);
	}

	private void DrawFloor()
	{
		//The walls go around every tile first, so that only those along the edge of the ship stay visible
		foreach (HullBrick tile in _interior.Tiles)
		{
			Rectangle wall = ToScreen(_interior.GetTileBounds(tile.Cell));
			wall.Inflate(WallThickness, WallThickness);
			_canvas.Fill(wall, WallColor);
		}

		foreach (HullBrick tile in _interior.Tiles)
		{
			float darkness = (tile.Cell.X + tile.Cell.Y) % 2 == 0 ? .74f : .68f;
			_canvas.Fill(ToScreen(_interior.GetTileBounds(tile.Cell)), Color.Lerp(tile.Color, FloorShade, darkness));
		}
	}

	private void DrawStations()
	{
		foreach (ShipStation station in _interior.Stations)
		{
			Rectangle bounds = ToScreen(_interior.GetStationBounds(station));

			_canvas.Fill(bounds, station.Color);
			_canvas.Outline(bounds, Color.Black * .4f, 4);
			_canvas.CentredText(station.Name, new Vector2(bounds.Center.X, bounds.Center.Y - 12), Color.White, UiCanvas.SmallText);
		}
	}

	private void DrawDecorations(DecorLayout decor)
	{
		foreach (KeyValuePair<Point, ItemInstance> placement in decor.Placements)
		{
			DrawDecoration(placement.Key, placement.Value, 1);
		}
	}

	private void DrawDecoration(Point tile, ItemInstance item, float opacity)
	{
		ItemDefinition definition = item.Definition;
		_canvas.Shape(definition.Shape, ToScreen(_interior.GetTileCentre(tile)), DecorationSize, definition.Tint * opacity);
	}

	private void DrawCrew(CrewMember crew)
	{
		Vector2 position = ToScreen(crew.Position);

		_canvas.Shape(PlaceholderShape.Circle, position, CrewMember.Radius * 2, Color.Bisque);
		_canvas.Shape(PlaceholderShape.Circle, position + crew.Facing * CrewMember.Radius * .55f, CrewMember.Radius * .7f, Color.DarkSlateBlue);
	}

	private Rectangle ToScreen(Rectangle rectangle)
	{
		rectangle.Offset(_offset);
		return rectangle;
	}

	private Vector2 ToScreen(Vector2 position)
	{
		return position + _offset.ToVector2();
	}
}
