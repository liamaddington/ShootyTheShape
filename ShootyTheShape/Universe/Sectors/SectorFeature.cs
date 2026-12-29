using ShootyTheShape.Services.Content.Enums;

namespace ShootyTheShape.Universe.Sectors;

/// <summary>
/// Scenery within a sector, such as stars and asteroids. The position is in world space.
/// </summary>
public readonly record struct SectorFeature(PlaceholderShape Shape, Vector2 Position, float Scale, Color Color);
