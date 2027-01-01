using System;
using System.Collections.Generic;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Ship.Hull;

internal static class HullSegmentExtensions
{
	private static readonly StatType[] HelmStats = { StatType.RadarRange, StatType.ViewDistance, StatType.SalvageRange };

	private static readonly StatType[] WingStats =
	{
		StatType.ShipHandling, StatType.WeaponDamage, StatType.WeaponFireRate, StatType.WeaponShotSpeed
	};

	private static readonly StatType[] EngineStats = { StatType.ShipSpeed, StatType.ShipAcceleration, StatType.ShipDeceleration };

	public static string GetName(this HullSegment segment)
	{
		return segment == HullSegment.EngineBay ? "Engine Bay" : segment.ToString();
	}

	/// <summary>The name of the segment's share of the core's power.</summary>
	public static string GetPartitionName(this HullSegment segment)
	{
		return segment switch
		{
			HullSegment.Cockpit => "Helm",
			HullSegment.Wing => "Wings",
			HullSegment.EngineBay => "Engines",
			_ => throw new ArgumentOutOfRangeException(nameof(segment), segment, null)
		};
	}

	/// <summary>The stats which blocks in this segment can have.</summary>
	public static IReadOnlyList<StatType> GetStats(this HullSegment segment)
	{
		return segment switch
		{
			HullSegment.Cockpit => HelmStats,
			HullSegment.Wing => WingStats,
			HullSegment.EngineBay => EngineStats,
			_ => throw new ArgumentOutOfRangeException(nameof(segment), segment, null)
		};
	}
}
