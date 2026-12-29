namespace ShootyTheShape.PlayAreas;

/// <summary>
/// A walled arena starting at 0, 0.
/// </summary>
public sealed class BoundedPlayArea : IPlayArea
{
	private readonly Vector2 _size;

	public BoundedPlayArea(Vector2 size)
	{
		_size = size;
	}

	public Vector2 Clamp(Vector2 position, Vector2 halfObjectSize)
	{
		return Vector2.Clamp(position, halfObjectSize, _size - halfObjectSize);
	}

	public bool IsOutside(Vector2 position, float radius)
	{
		return position.X - radius < 0 ||
			position.X + radius > _size.X ||
			position.Y - radius < 0 ||
			position.Y + radius > _size.Y;
	}
}
