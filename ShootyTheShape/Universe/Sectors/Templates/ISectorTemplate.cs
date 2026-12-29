namespace ShootyTheShape.Universe.Sectors.Templates;

/// <summary>
/// A kind of sector. Register an implementation in the bootstrapper for it to appear in the universe.
/// </summary>
public interface ISectorTemplate
{
	/// <summary>How likely this template is to be picked compared to the others. 0 prevents it.</summary>
	int GetWeight(int dangerLevel);

	Sector Create(SectorContext context);
}
