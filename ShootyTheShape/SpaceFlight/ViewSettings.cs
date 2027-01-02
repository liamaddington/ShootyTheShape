namespace ShootyTheShape.SpaceFlight;

/// <summary>
/// How much of the space around the ship can be seen. Distances are multiples of the screen's size, so 2 shows twice
/// as much of the world in each direction as 1 does.
/// </summary>
public sealed class ViewSettings
{
	/// <summary>The distance the game starts at.</summary>
	public float DefaultDistance { get; init; } = 1.6f;

	/// <summary>The distance when scrolled all the way in.</summary>
	public float ClosestDistance { get; init; } = .8f;

	/// <summary>The distance when scrolled all the way out.</summary>
	public float FurthestDistance { get; init; } = 2.5f;

	/// <summary>How much the distance is multiplied by for each notch of the mouse wheel.</summary>
	public float ScrollStep { get; init; } = 1.15f;

	/// <summary>How much of the remaining way the view moves each frame, where 1 is instant.</summary>
	public float Smoothing { get; init; } = .15f;
}
