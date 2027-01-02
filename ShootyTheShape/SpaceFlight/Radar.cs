using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Entities;
using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.Entities.Pickups;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.SpaceFlight;

/// <summary>
/// Finds what is around the ship, further away than the player can see.
/// </summary>
internal sealed class Radar
{
	public const float BaseRange = 2400;

	private readonly IShipStats _shipStats;

	public float Range => BaseRange * _shipStats.GetMultiplier(StatType.RadarRange);

	public Radar(IShipStats shipStats)
	{
		_shipStats = shipStats;
	}

	public IEnumerable<RadarContact> Scan(Vector2 centre, IEnumerable<Entity> entities)
	{
		float range = Range;

		return entities
			.Where(entity => entity is Enemy or LootPickup)
			.Select(entity => new RadarContact((entity.Position - centre) / range, GetContactType(entity)))
			.Where(contact => contact.Offset.LengthSquared() <= 1);
	}

	private static RadarContactType GetContactType(Entity entity)
	{
		if (entity is Enemy enemy)
		{
			return enemy.IsBoss ? RadarContactType.Boss : RadarContactType.Enemy;
		}

		return RadarContactType.Loot;
	}
}
