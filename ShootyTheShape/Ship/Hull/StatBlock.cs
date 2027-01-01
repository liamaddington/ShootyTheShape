using System;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// The stat allocated to one brick of a ship part. It only does something while the ship's core powers it.
/// </summary>
public sealed class StatBlock
{
	public const int MaximumLevel = 3;

	public StatType Stat { get; }

	/// <summary>How strong the block is, from 1 to <see cref="MaximumLevel"/>.</summary>
	public int Level { get; }

	public bool IsPowered { get; internal set; }

	public StatModifier Modifier => new StatModifier(Stat, GetBonusPerLevel(Stat) * Level);

	public StatBlock(StatType stat, int level)
	{
		Stat = stat;
		Level = level;
	}

	private static float GetBonusPerLevel(StatType stat)
	{
		return stat switch
		{
			StatType.WeaponDamage => .015f,
			StatType.WeaponFireRate => .015f,
			StatType.WeaponShotSpeed => .02f,
			StatType.ShipHandling => .02f,
			StatType.RadarRange => .05f,
			StatType.ViewDistance => .015f,
			StatType.SalvageRange => .08f,
			StatType.ShipSpeed => .015f,
			StatType.ShipAcceleration => .05f,
			StatType.ShipDeceleration => .05f,
			_ => throw new ArgumentOutOfRangeException(nameof(stat), stat, null)
		};
	}
}
