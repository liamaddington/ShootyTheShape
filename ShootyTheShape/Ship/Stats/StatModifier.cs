using System;
using ShootyTheShape.Entities.Player.Weapons.Enums;

namespace ShootyTheShape.Ship.Stats;

/// <summary>
/// A percentage change to a stat, where .5 is +50%. Leave the weapon empty to affect all of them.
/// </summary>
public readonly record struct StatModifier(StatType Stat, float Bonus, WeaponName? Weapon = null)
{
	public bool AppliesTo(StatType stat, WeaponName? weapon)
	{
		return Stat == stat && (Weapon == null || Weapon == weapon);
	}

	public string Describe()
	{
		string stat = Stat switch
		{
			StatType.WeaponDamage => "damage",
			StatType.WeaponFireRate => "fire rate",
			StatType.WeaponShotSpeed => "shot speed",
			StatType.ShipSpeed => "ship speed",
			StatType.ShipHandling => "handling",
			_ => Stat.ToString()
		};
		string weapon = Weapon switch
		{
			WeaponName.HomingPlasmaBurstCannon => " (Plasma Cannon)",
			WeaponName.BasicShot => " (Basic Shot)",
			_ => string.Empty
		};
		string sign = Bonus < 0 ? "-" : "+";

		return $"{sign}{Math.Round(Math.Abs(Bonus) * 100)}% {stat}{weapon}";
	}
}
