using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Entities.Player.Weapons.Enums;

namespace ShootyTheShape.Ship.Stats;

/// <summary>
/// Adds together the modifiers from every registered <see cref="IStatModifierSource"/>.
/// </summary>
public sealed class ShipStats : IShipStats
{
	private const float MinimumMultiplier = .1f;

	private readonly List<IStatModifierSource> _sources;

	public ShipStats(IEnumerable<IStatModifierSource> sources)
	{
		_sources = sources.ToList();
	}

	public float GetMultiplier(StatType stat, WeaponName? weapon = null)
	{
		float multiplier = 1;

		foreach (IStatModifierSource source in _sources)
		{
			foreach (StatModifier modifier in source.Modifiers)
			{
				if (modifier.AppliesTo(stat, weapon))
				{
					multiplier += modifier.Bonus;
				}
			}
		}

		return Math.Max(multiplier, MinimumMultiplier);
	}
}
