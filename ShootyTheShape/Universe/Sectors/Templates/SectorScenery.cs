using System;
using System.Collections.Generic;
using ShootyTheShape.Services.Content.Enums;

namespace ShootyTheShape.Universe.Sectors.Templates;

internal static class SectorScenery
{
	private const int StarCount = 220;

	private static readonly string[] NamePrefixes = { "Aratif", "Vesper", "Kholin", "Oru", "Tarn", "Ilex", "Mirefall", "Quell" };
	private static readonly string[] NameSuffixes = { "Reach", "Expanse", "Drift", "Hollow", "Verge", "Shoal" };

	public static string CreateName(Random random)
	{
		return $"{NamePrefixes[random.Next(NamePrefixes.Length)]} {NameSuffixes[random.Next(NameSuffixes.Length)]}";
	}

	public static List<SectorFeature> CreateFeatures(SectorContext context, Color nebulaColor, int nebulaCount, int asteroidCount)
	{
		var features = new List<SectorFeature>();

		//Added from furthest away to closest, as this is also the order they are drawn in
		AddFeatures(features, context, nebulaCount, 6f, 16f, _ => nebulaColor * .08f);
		AddFeatures(features, context, StarCount, .03f, .09f, random => Color.White * random.NextFloat(.3f, .9f));
		AddFeatures(features, context, asteroidCount, .4f, 1.8f, random => Color.Lerp(Color.DimGray, Color.SaddleBrown, random.NextFloat(0, .6f)));

		return features;
	}

	private static void AddFeatures(
		List<SectorFeature> features,
		SectorContext context,
		int count,
		float minimumScale,
		float maximumScale,
		Func<Random, Color> pickColor)
	{
		for (int i = 0; i < count; i++)
		{
			var position = new Vector2(
				context.Random.Next(context.Bounds.Left, context.Bounds.Right),
				context.Random.Next(context.Bounds.Top, context.Bounds.Bottom));
			float scale = context.Random.NextFloat(minimumScale, maximumScale);

			features.Add(new SectorFeature(PlaceholderShape.Circle, position, scale, pickColor(context.Random)));
		}
	}
}
