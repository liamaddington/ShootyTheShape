using System;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Services.Content.Enums;

namespace ShootyTheShape.Services.Content;

/// <summary>
/// Draws placeholder art, so new features do not have to wait on real textures.
/// </summary>
internal static class PlaceholderTextureFactory
{
	public const int Size = 64;

	private const float RingThickness = 8;
	private const float BrickMargin = 8;
	private const float CrossThickness = 22;

	public static Texture2D Create(GraphicsDevice graphicsDevice, PlaceholderShape shape)
	{
		var pixels = new Color[Size * Size];
		float radius = Size / 2f;

		for (int i = 0; i < pixels.Length; i++)
		{
			var fromCentre = new Vector2(i % Size + .5f - radius, i / Size + .5f - radius);
			pixels[i] = Color.White * MathHelper.Clamp(GetDepthInside(shape, fromCentre, radius), 0, 1);
		}

		var texture = new Texture2D(graphicsDevice, Size, Size);
		texture.SetData(pixels);
		return texture;
	}

	//How many pixels inside the shape a point is, which gives smooth edges when used as transparency
	private static float GetDepthInside(PlaceholderShape shape, Vector2 fromCentre, float radius)
	{
		float distance = fromCentre.Length();

		return shape switch
		{
			PlaceholderShape.Circle => radius - distance,
			PlaceholderShape.Diamond => radius - Math.Abs(fromCentre.X) - Math.Abs(fromCentre.Y),
			PlaceholderShape.Ring => Math.Min(radius - distance, distance - (radius - RingThickness)),
			PlaceholderShape.Brick => radius - BrickMargin - Math.Max(Math.Abs(fromCentre.X), Math.Abs(fromCentre.Y)),
			PlaceholderShape.Cross => Math.Min(
				radius - Math.Max(Math.Abs(fromCentre.X), Math.Abs(fromCentre.Y)),
				CrossThickness / 2 - Math.Min(Math.Abs(fromCentre.X), Math.Abs(fromCentre.Y))),
			_ => throw new ArgumentOutOfRangeException(nameof(shape), shape, null)
		};
	}
}
