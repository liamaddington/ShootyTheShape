namespace ShootyTheShape.OnBoard;

/// <summary>
/// Part of the ship the crew can interact with. The area is measured in tiles.
/// </summary>
public sealed record ShipStation(StationType Type, string Name, string Prompt, Rectangle Tiles, Color Color);
