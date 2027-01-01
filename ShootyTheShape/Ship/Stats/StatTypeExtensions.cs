namespace ShootyTheShape.Ship.Stats;

internal static class StatTypeExtensions
{
	public static string GetName(this StatType stat)
	{
		return stat switch
		{
			StatType.WeaponDamage => "damage",
			StatType.WeaponFireRate => "fire rate",
			StatType.WeaponShotSpeed => "shot speed",
			StatType.ShipSpeed => "ship speed",
			StatType.ShipHandling => "handling",
			StatType.ShipAcceleration => "acceleration",
			StatType.ShipDeceleration => "braking",
			StatType.RadarRange => "radar range",
			StatType.ViewDistance => "view distance",
			StatType.SalvageRange => "salvage range",
			_ => stat.ToString()
		};
	}
}
