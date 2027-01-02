using System;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.SpaceFlight;

/// <summary>
/// Lets the player choose how far they can see. The ship's view distance stat extends whatever they have chosen.
/// </summary>
internal sealed class ViewZoom
{
	private readonly ViewSettings _settings;
	private readonly IShipStats _shipStats;

	private float _chosenDistance;
	private float _currentDistance;

	public float ViewDistance => _currentDistance * _shipStats.GetMultiplier(StatType.ViewDistance);

	public ViewZoom(ViewSettings settings, IShipStats shipStats)
	{
		_settings = settings;
		_shipStats = shipStats;
		_chosenDistance = settings.DefaultDistance;
		_currentDistance = settings.DefaultDistance;
	}

	/// <param name="zoomInput">How many notches to zoom by, where positive zooms in.</param>
	public void Update(float zoomInput)
	{
		_chosenDistance = MathHelper.Clamp(
			_chosenDistance * MathF.Pow(_settings.ScrollStep, -zoomInput),
			_settings.ClosestDistance,
			_settings.FurthestDistance);
		_currentDistance = MathHelper.Lerp(_currentDistance, _chosenDistance, _settings.Smoothing);
	}
}
