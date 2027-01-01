using System;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Ui;

namespace ShootyTheShape.SpaceFlight;

/// <summary>
/// The circular radar display, which always has the ship in the middle.
/// </summary>
internal sealed class RadarView
{
	private const float Radius = 125;
	private const float EdgeThickness = 3;

	private static readonly Vector2 Centre = new Vector2(170, 870);

	private readonly UiCanvas _canvas;
	private readonly Radar _radar;

	public RadarView(UiCanvas canvas, Radar radar)
	{
		_canvas = canvas;
		_radar = radar;
	}

	public void Draw()
	{
		DrawCircle(Centre, Radius + EdgeThickness, new Color(50, 120, 100));
		DrawCircle(Centre, Radius, new Color(8, 24, 26));
		DrawCircle(Centre, Radius / 2 + 1, new Color(24, 58, 54));
		DrawCircle(Centre, Radius / 2, new Color(8, 24, 26));

		PlayerShip player = PlayerShip.Instance;

		foreach (RadarContact contact in _radar.Scan(player.Position, EntityManager.Entities.Values))
		{
			DrawContact(contact);
		}

		_canvas.Shape(PlaceholderShape.Diamond, Centre, 10, Color.White);
		DrawCircle(Centre + player.Orientation.ToDirection() * 11, 2, Color.White);
	}

	private void DrawContact(RadarContact contact)
	{
		Vector2 position = Centre + contact.Offset * Radius;

		switch (contact.Type)
		{
			case RadarContactType.Enemy:
				DrawCircle(position, 4, Color.Orange);
				break;
			case RadarContactType.Boss:
				DrawCircle(position, 8, Color.Red);
				break;
			case RadarContactType.Loot:
				_canvas.Shape(PlaceholderShape.Diamond, position, 9, Color.LightGreen);
				break;
			default:
				throw new ArgumentOutOfRangeException(nameof(contact), contact.Type, null);
		}
	}

	private void DrawCircle(Vector2 centre, float radius, Color color)
	{
		_canvas.Shape(PlaceholderShape.Circle, centre, radius * 2, color);
	}
}
