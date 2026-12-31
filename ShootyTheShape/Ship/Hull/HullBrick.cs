namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// One brick of the ship. The front of the ship faces right, and 0, 0 is the top left brick of its core.
/// </summary>
public readonly record struct HullBrick(Point Cell, Color Color);
