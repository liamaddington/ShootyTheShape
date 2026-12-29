namespace ShootyTheShape.PlayAreas;

/// <summary>
/// The limits of the space entities and the camera can move around in.
/// </summary>
public interface IPlayArea
{
	Vector2 Clamp(Vector2 position, Vector2 halfObjectSize);

	/// <summary>Whether something has gone so far that it should be removed.</summary>
	bool IsOutside(Vector2 position, float radius);
}
