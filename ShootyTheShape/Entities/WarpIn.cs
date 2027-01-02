using System;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Entities;

/// <summary>
/// The arrival of an entity through a rift in space. The rift opens as a warning, the entity stretches out of it, and
/// then it snaps shut behind them.
/// </summary>
internal sealed class WarpIn
{
	public const int OpeningFrames = 50;
	public const int EmergingFrames = 14;
	public const int ClosingFrames = 24;

	private const int StreakCount = 10;
	private const int StreakFrames = 24;

	//Everything is relative to the size of the entity, so that bosses tear open bigger rifts
	private const float RiftSize = 2;
	private const float RiftDistance = 1.5f;
	private const float ShockwaveSize = 4;
	private const float StreakDistance = 2.5f;

	//The rift faces the same way as the entity, so it is seen almost from the side
	private const float RiftFlatness = .35f;

	private const float StartingLength = 3.5f;
	private const float StartingWidth = .15f;

	private static readonly Color RiftColor = new Color(110, 150, 255);

	private Vector2 _destination;
	private float _orientation;
	private int _frame = OpeningFrames + EmergingFrames + ClosingFrames;

	/// <summary>Whether the entity is completely out of the rift.</summary>
	public bool HasArrived => _frame >= OpeningFrames + EmergingFrames;

	private bool IsFinished => _frame >= OpeningFrames + EmergingFrames + ClosingFrames;
	private float Opening => GetProgress(0, OpeningFrames);
	private float Emerging => GetProgress(OpeningFrames, EmergingFrames);
	private float Closing => GetProgress(OpeningFrames + EmergingFrames, ClosingFrames);

	public void Start(Vector2 destination, float orientation)
	{
		_destination = destination;
		_orientation = orientation;
		_frame = 0;
	}

	public void Update()
	{
		if (!IsFinished)
		{
			++_frame;
		}
	}

	/// <summary>Draws the rift, which belongs behind the entity.</summary>
	public void DrawRift(IRenderService renderService, IContentService contentService, float entitySize)
	{
		if (IsFinished)
		{
			return;
		}

		Vector2 centre = GetRiftPosition(entitySize);
		float size = entitySize * RiftSize * EaseOut(Opening) * (1 - EaseOut(Closing));
		var shape = new Vector2(RiftFlatness, 1);

		DrawStreaks(renderService, contentService, centre, entitySize);

		//Layered so that it gets brighter towards the middle, which flares up as the entity comes through
		float flare = HasArrived ? 1 - Closing : Emerging;
		DrawShape(renderService, contentService, PlaceholderShape.Circle, centre, _orientation, shape * size, RiftColor * .25f);
		DrawShape(renderService, contentService, PlaceholderShape.Ring, centre, _orientation, shape * size, RiftColor * .9f);
		DrawShape(renderService, contentService, PlaceholderShape.Circle, centre, _orientation, shape * size * .6f, Color.White * (.1f + .7f * flare));

		if (HasArrived)
		{
			float shockwaveSize = entitySize * MathHelper.Lerp(RiftSize, ShockwaveSize, EaseOut(Closing));
			DrawShape(renderService, contentService, PlaceholderShape.Ring, centre, _orientation, shape * shockwaveSize, RiftColor * (.5f * (1 - Closing)));
		}
	}

	/// <summary>Draws the entity while it is still stretched out between the rift and where it is going.</summary>
	public void DrawEmerging(IRenderService renderService, Texture2D texture, float scale)
	{
		if (Emerging <= 0)
		{
			return;
		}

		float progress = EaseOut(Emerging);
		float entitySize = Math.Max(texture.Width, texture.Height) * scale;
		Vector2 position = Vector2.Lerp(GetRiftPosition(entitySize), _destination, progress);
		var stretch = new Vector2(
			MathHelper.Lerp(StartingLength, 1, progress),
			MathHelper.Lerp(StartingWidth, 1, progress));
		var origin = new Vector2(texture.Width, texture.Height) / 2;

		renderService.DrawWorld(texture, position, null, Color.White * progress, _orientation, origin, stretch * scale, SpriteEffects.None, 0);
	}

	//Light from around the rift is pulled into it, faster the closer it gets
	private void DrawStreaks(IRenderService renderService, IContentService contentService, Vector2 centre, float entitySize)
	{
		if (Opening >= 1)
		{
			return;
		}

		for (int i = 0; i < StreakCount; i++)
		{
			int age = _frame - i * (OpeningFrames - StreakFrames) / StreakCount;

			if (age is < 0 or > StreakFrames)
			{
				continue;
			}

			//Stepping by the golden angle spreads the streaks out without them appearing in order
			float angle = i * 2.4f;
			float progress = (float)age / StreakFrames;
			Vector2 position = centre + angle.ToDirection() * entitySize * StreakDistance * (1 - progress * progress);
			var shape = new Vector2(.15f + .5f * progress, .05f) * entitySize;

			DrawShape(renderService, contentService, PlaceholderShape.Circle, position, angle, shape, Color.Lerp(RiftColor, Color.White, progress) * progress);
		}
	}

	private static void DrawShape(
		IRenderService renderService,
		IContentService contentService,
		PlaceholderShape shape,
		Vector2 position,
		float orientation,
		Vector2 size,
		Color color)
	{
		Texture2D texture = contentService.GetPlaceholderTexture(shape);
		var textureSize = new Vector2(texture.Width, texture.Height);

		renderService.DrawWorld(texture, position, null, color, orientation, textureSize / 2, size / textureSize, SpriteEffects.None, 0);
	}

	private Vector2 GetRiftPosition(float entitySize)
	{
		return _destination - _orientation.ToDirection() * entitySize * RiftDistance;
	}

	private float GetProgress(int startFrame, int duration)
	{
		return MathHelper.Clamp((float)(_frame - startFrame) / duration, 0, 1);
	}

	private static float EaseOut(float progress)
	{
		return 1 - MathF.Pow(1 - progress, 3);
	}
}
