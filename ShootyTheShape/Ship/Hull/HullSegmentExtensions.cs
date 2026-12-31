namespace ShootyTheShape.Ship.Hull;

internal static class HullSegmentExtensions
{
	public static string GetName(this HullSegment segment)
	{
		return segment == HullSegment.EngineBay ? "Engine Bay" : segment.ToString();
	}
}
