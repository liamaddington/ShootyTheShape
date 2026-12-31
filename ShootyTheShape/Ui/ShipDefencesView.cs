using System;
using ShootyTheShape.Ship;

namespace ShootyTheShape.Ui;

/// <summary>
/// The shield and hull bars in the top right corner.
/// </summary>
internal sealed class ShipDefencesView
{
	private const float LowHealth = .3f;

	private static readonly Rectangle ShieldBar = new Rectangle(1580, 36, 300, 18);
	private static readonly Rectangle HullBar = new Rectangle(1580, 70, 300, 18);

	private readonly UiCanvas _canvas;
	private readonly ShipDefences _defences;

	public ShipDefencesView(UiCanvas canvas, ShipState ship)
	{
		_canvas = canvas;
		_defences = ship.Defences;
	}

	public void Draw()
	{
		float health = _defences.Health / ShipDefences.MaximumHealth;

		_canvas.Bar(Describe("Shield", _defences.Shield), ShieldBar, _defences.Shield / ShipDefences.MaximumShield, Color.DeepSkyBlue);
		_canvas.Bar(Describe("Hull", _defences.Health), HullBar, health, health <= LowHealth ? Color.Red : Color.LimeGreen);
	}

	//Rounded up so that it only shows zero once there is really nothing left
	private static string Describe(string name, float amount)
	{
		return $"{name} {Math.Ceiling(amount)}";
	}
}
