using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Entities.Player;

/// <summary>Multipliers for how well the ship flies, where 1 is unchanged.</summary>
internal readonly record struct ShipPerformance(float Speed, float Handling, float Acceleration, float Deceleration)
{
	public static readonly ShipPerformance Standard = new ShipPerformance(1, 1, 1, 1);

	public static ShipPerformance From(IShipStats stats)
	{
		return new ShipPerformance(
			stats.GetMultiplier(StatType.ShipSpeed),
			stats.GetMultiplier(StatType.ShipHandling),
			stats.GetMultiplier(StatType.ShipAcceleration),
			stats.GetMultiplier(StatType.ShipDeceleration));
	}
}
