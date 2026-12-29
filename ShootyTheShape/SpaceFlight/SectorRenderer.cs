using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Universe;
using ShootyTheShape.Universe.Sectors;

namespace ShootyTheShape.SpaceFlight;

/// <summary>
/// Draws the backdrop of every sector the camera can see, making the borders between them seamless.
/// </summary>
internal sealed class SectorRenderer
{
	private readonly RogueLikeSettings _settings;
	private readonly IContentService _contentService;
	private readonly IRenderService _renderService;

	public SectorRenderer(RogueLikeSettings settings, IContentService contentService, IRenderService renderService)
	{
		_settings = settings;
		_contentService = contentService;
		_renderService = renderService;
	}

	public void Draw(SectorMap sectors)
	{
		List<Sector> visibleSectors = GetVisibleSectors(sectors);

		foreach (Sector sector in visibleSectors)
		{
			_renderService.FillWorldRectangle(sector.Bounds, sector.BackgroundColor);
		}

		foreach (Sector sector in visibleSectors)
		{
			DrawFeatures(sector);
			_renderService.OutlineWorldRectangle(sector.Bounds, Color.White * .12f, 3);
		}
	}

	private List<Sector> GetVisibleSectors(SectorMap sectors)
	{
		Rectangle view = _renderService.VisibleWorldBounds;
		SectorCoordinate topLeft = SectorCoordinate.FromWorldPosition(view.Location.ToVector2(), _settings.SectorSize);
		SectorCoordinate bottomRight = SectorCoordinate.FromWorldPosition(new Vector2(view.Right, view.Bottom), _settings.SectorSize);
		var visibleSectors = new List<Sector>();

		for (int x = topLeft.X; x <= bottomRight.X; x++)
		{
			for (int y = topLeft.Y; y <= bottomRight.Y; y++)
			{
				visibleSectors.Add(sectors.GetSector(new SectorCoordinate(x, y)));
			}
		}

		return visibleSectors;
	}

	private void DrawFeatures(Sector sector)
	{
		Rectangle view = _renderService.VisibleWorldBounds;

		foreach (SectorFeature feature in sector.Features)
		{
			Texture2D texture = _contentService.GetPlaceholderTexture(feature.Shape);
			var origin = new Vector2(texture.Width, texture.Height) / 2;
			int reach = (int)(origin.X * feature.Scale) + 1;
			var cullingBounds = view;
			cullingBounds.Inflate(reach, reach);

			if (cullingBounds.Contains(feature.Position))
			{
				_renderService.DrawWorld(texture, feature.Position, null, feature.Color, 0, origin, feature.Scale, SpriteEffects.None, 0);
			}
		}
	}
}
