using ShootyTheShape.Universe.Sectors;

namespace ShootyTheShape.Universe;

/// <summary>
/// A single life of the universe. All of it is thrown away on collapse.
/// </summary>
public sealed class Iteration
{
	public int Number { get; }
	public IterationClock Clock { get; }
	public SectorMap Sectors { get; }

	public Iteration(int number, IterationClock clock, SectorMap sectors)
	{
		Number = number;
		Clock = clock;
		Sectors = sectors;
	}
}
