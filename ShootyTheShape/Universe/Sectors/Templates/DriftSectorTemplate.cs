namespace ShootyTheShape.Universe.Sectors.Templates;

/// <summary>
/// A quiet sector filled with asteroids.
/// </summary>
internal sealed class DriftSectorTemplate : ISectorTemplate
{
	public int GetWeight(int dangerLevel)
	{
		return 20;
	}

	public Sector Create(SectorContext context)
	{
		return new Sector
		{
			Coordinate = context.Coordinate,
			Bounds = context.Bounds,
			Name = SectorScenery.CreateName(context.Random),
			Type = SectorType.Drift,
			DangerLevel = context.DangerLevel,
			BackgroundColor = new Color(6, 20, 24),
			Features = SectorScenery.CreateFeatures(context, Color.Teal, nebulaCount: 14, asteroidCount: 90)
		};
	}
}
