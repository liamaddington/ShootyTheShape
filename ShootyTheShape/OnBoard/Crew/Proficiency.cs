using System.Collections.Generic;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.OnBoard.Crew;

/// <summary>
/// Something a crew member is good at, and how that helps the ship.
/// </summary>
public sealed record Proficiency(string Name, string Description, IReadOnlyList<StatModifier> Modifiers);
