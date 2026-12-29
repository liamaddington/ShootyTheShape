using ShootyTheShape.Entities.Player.Weapons.Enums;

namespace ShootyTheShape.Ship.Stats;

public interface IShipStats
{
	/// <summary>The combined multiplier for a stat, where 1 leaves it unchanged.</summary>
	float GetMultiplier(StatType stat, WeaponName? weapon = null);
}
