using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Ui;

internal static class StatColors
{
	public static Color ToColor(this StatType stat)
	{
		return stat switch
		{
			StatType.WeaponDamage => new Color(235, 80, 70),
			StatType.WeaponFireRate => new Color(245, 155, 50),
			StatType.WeaponShotSpeed => new Color(240, 225, 90),
			StatType.ShipHandling => new Color(90, 205, 110),
			StatType.RadarRange => new Color(80, 215, 225),
			StatType.ViewDistance => new Color(100, 145, 250),
			StatType.SalvageRange => new Color(190, 120, 245),
			StatType.ShipSpeed => new Color(245, 110, 175),
			StatType.ShipAcceleration => new Color(250, 190, 80),
			StatType.ShipDeceleration => new Color(130, 190, 235),
			_ => Color.White
		};
	}
}
