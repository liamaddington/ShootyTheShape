using System.Collections.Generic;

namespace ShootyTheShape.Ship.Stats;

/// <summary>
/// Anything able to change the ship's stats, such as equipped items or crew proficiencies.
/// </summary>
public interface IStatModifierSource
{
	IEnumerable<StatModifier> Modifiers { get; }
}
