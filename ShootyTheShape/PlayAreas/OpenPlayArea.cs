using System;

namespace ShootyTheShape.PlayAreas;

/// <summary>
/// Endless space. Nothing is held back, but things are outside once they are too far from the focus.
/// </summary>
public sealed class OpenPlayArea : IPlayArea
{
	private readonly Func<Vector2> _getFocus;
	private readonly float _range;

	public OpenPlayArea(Func<Vector2> getFocus, float range)
	{
		_getFocus = getFocus;
		_range = range;
	}

	public Vector2 Clamp(Vector2 position, Vector2 halfObjectSize)
	{
		return position;
	}

	public bool IsOutside(Vector2 position, float radius)
	{
		float distance = _range + radius;
		return Vector2.DistanceSquared(position, _getFocus()) > distance * distance;
	}
}
