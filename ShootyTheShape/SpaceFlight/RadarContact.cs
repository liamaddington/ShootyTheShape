namespace ShootyTheShape.SpaceFlight;

/// <summary>Something the radar found. An offset with a length of 1 is at the edge of its range.</summary>
internal readonly record struct RadarContact(Vector2 Offset, RadarContactType Type);
