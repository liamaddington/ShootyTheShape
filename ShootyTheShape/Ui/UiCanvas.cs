using System;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Enums;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Ui;

/// <summary>
/// Draws the basic pieces screens are made from, in screen space.
/// </summary>
internal sealed class UiCanvas
{
	public const float SmallText = .4f;
	public const float NormalText = .5f;
	public const float LargeText = .8f;
	public const float TitleText = 1.4f;

	public static readonly Point ScreenSize = new Point(1920, 1080);
	public static readonly Rectangle ScreenBounds = new Rectangle(Point.Zero, ScreenSize);

	private readonly IContentService _contentService;
	private readonly IRenderService _renderService;

	private SpriteFont Font => _contentService.GetFont(FontStyles.Default);

	public UiCanvas(IContentService contentService, IRenderService renderService)
	{
		_contentService = contentService;
		_renderService = renderService;
	}

	public void Text(string text, Vector2 position, Color color, float scale = NormalText)
	{
		_renderService.DrawString(Font, text, position, color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
	}

	public void CentredText(string text, Vector2 topCentre, Color color, float scale = NormalText)
	{
		Text(text, topCentre - new Vector2(MeasureText(text, scale).X / 2, 0), color, scale);
	}

	public void RightAlignedText(string text, Vector2 topRight, Color color, float scale = NormalText)
	{
		Text(text, topRight - new Vector2(MeasureText(text, scale).X, 0), color, scale);
	}

	public void Fill(Rectangle rectangle, Color color)
	{
		_renderService.FillRectangle(rectangle, color);
	}

	public void Outline(Rectangle rectangle, Color color, int thickness = 2)
	{
		_renderService.OutlineRectangle(rectangle, color, thickness);
	}

	/// <summary>A bar filled from the left, with its label beside it. The fraction is between 0 and 1.</summary>
	public void Bar(string label, Rectangle bounds, float fraction, Color color)
	{
		RightAlignedText(label, new Vector2(bounds.Left - 12, bounds.Center.Y - 16), Color.White);
		Fill(bounds, Color.White * .15f);
		Fill(new Rectangle(bounds.X, bounds.Y, (int)Math.Ceiling(bounds.Width * fraction), bounds.Height), color);
	}

	public void Shape(PlaceholderShape shape, Vector2 centre, float diameter, Color color, float rotation = 0)
	{
		Texture2D texture = _contentService.GetPlaceholderTexture(shape);
		var origin = new Vector2(texture.Width, texture.Height) / 2;
		_renderService.Draw(texture, centre, null, color, rotation, origin, diameter / texture.Width, SpriteEffects.None, 0);
	}

	private Vector2 MeasureText(string text, float scale)
	{
		return Font.MeasureString(text) * scale;
	}

	public static string FormatTime(TimeSpan time)
	{
		//Rounded up so that the clock only shows zero once time has actually run out
		int totalSeconds = (int)Math.Ceiling(time.TotalSeconds);
		return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
	}
}
