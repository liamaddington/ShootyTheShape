using System;

namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// The parts the default ship is made from. They are always available, so they are not items.
/// </summary>
internal static class StandardParts
{
	private static readonly Color Plating = new Color(190, 198, 208);

	private static readonly ShipPart Cockpit = new ShipPart(
		HullSegment.Cockpit,
		Plating,
		"..##..",
		"..##..",
		"..oo..",
		".=oo=.",
		".#oo#.",
		"######",
		"######");

	private static readonly ShipPart Wing = new ShipPart(
		HullSegment.Wing,
		Plating,
		".......",
		"....=##",
		"....###",
		"..=####",
		"..#####",
		"=######",
		"####..#",
		"##.....");

	private static readonly ShipPart EngineBay = new ShipPart(
		HullSegment.EngineBay,
		Plating,
		"######",
		"######",
		"#=##=#",
		".****.");

	public static ShipPart Get(HullSegment segment)
	{
		return segment switch
		{
			HullSegment.Cockpit => Cockpit,
			HullSegment.Wing => Wing,
			HullSegment.EngineBay => EngineBay,
			_ => throw new ArgumentOutOfRangeException(nameof(segment), segment, null)
		};
	}
}
