using System;
using System.Collections.Generic;

namespace ShootyTheShape.Entities;

/// <summary>
/// Remembers where an entity has just been, so that fading copies of it can be drawn behind it.
/// </summary>
internal sealed class MotionTrail
{
	private const int LifetimeFrames = 18;
	private const int FramesBetweenImages = 3;
	private const float StartingOpacity = .4f;

	private readonly Queue<AfterImage> _images = new Queue<AfterImage>();
	private int _frame;

	public void Update(Entity entity, bool isLeavingTrail)
	{
		++_frame;

		while (_images.Count > 0 && _frame - _images.Peek().Frame >= LifetimeFrames)
		{
			_images.Dequeue();
		}

		if (isLeavingTrail && _frame % FramesBetweenImages == 0)
		{
			_images.Enqueue(new AfterImage(entity.Position, entity.Orientation, _frame));
		}
	}

	public void Clear()
	{
		_images.Clear();
	}

	public void Draw(Action<Vector2, float, float> drawImage)
	{
		foreach (AfterImage image in _images)
		{
			float remainingLife = 1 - (float)(_frame - image.Frame) / LifetimeFrames;
			drawImage(image.Position, image.Orientation, remainingLife * StartingOpacity);
		}
	}

	private readonly record struct AfterImage(Vector2 Position, float Orientation, int Frame);
}
