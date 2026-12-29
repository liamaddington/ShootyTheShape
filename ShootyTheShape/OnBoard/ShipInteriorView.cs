using System.Collections.Generic;
using ShootyTheShape.Items;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ship.Decor;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard;

/// <summary>
/// Draws the inside of the ship, and converts between it and the screen.
/// </summary>
internal sealed class ShipInteriorView
{
	private const int HullThickness = 24;
	private const float DecorationSize = ShipInterior.TileSize * .75f;

	private static readonly Point Offset = new Point(240, 190);

	private readonly UiCanvas _canvas;
	private readonly ShipInterior _interior;

	public ShipInteriorView(UiCanvas canvas, ShipInterior interior)
	{
		_canvas = canvas;
		_interior = interior;
	}

	public Point GetTileAt(Vector2 screenPosition)
	{
		return _interior.GetTileAt(screenPosition - Offset.ToVector2());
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
		Rectangle hull = ToScreen(_interior.Bounds);
		hull.Inflate(HullThickness, HullThickness);
		_canvas.Fill(hull, new Color(70, 78, 96));

		for (int x = 0; x < _interior.SizeInTiles.X; x++)
		{
			for (int y = 0; y < _interior.SizeInTiles.Y; y++)
			{
				Color color = (x + y) % 2 == 0 ? new Color(34, 39, 52) : new Color(39, 45, 60);
				_canvas.Fill(ToScreen(_interior.GetTileBounds(new Point(x, y))), color);
			}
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
		_canvas.Shape(PlaceholderShape.Circle, position + crew.Facing * 13, 16, Color.DarkSlateBlue);
	}

	private static Rectangle ToScreen(Rectangle rectangle)
	{
		rectangle.Offset(Offset);
		return rectangle;
	}

	private static Vector2 ToScreen(Vector2 position)
	{
		return position + Offset.ToVector2();
	}
}
