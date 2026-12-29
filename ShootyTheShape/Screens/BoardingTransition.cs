using System;
using ShootyTheShape.Enums;

namespace ShootyTheShape.Screens;

/// <summary>
/// The move between space and the ship's interior. Boarding zooms into the ship, and launching pulls back out.
/// </summary>
public sealed class BoardingTransition
{
	private const float SpaceZoom = 3.5f;
	private const float InteriorZoom = .75f;

	private static readonly TimeSpan HalfDuration = TimeSpan.FromSeconds(.4);

	//Stops a slow frame from skipping past the middle, where the screens are swapped
	private static readonly TimeSpan MaximumStep = HalfDuration / 2;

	private TimeSpan elapsed;
	private bool isBoarding;

	public bool IsActive { get; private set; }

	/// <summary>Whether the screen being left is still showing.</summary>
	public bool IsLeaving => IsActive && elapsed < HalfDuration;

	/// <summary>How hidden the current screen is, from 0 to 1.</summary>
	public float Blackout => IsActive ? 1 - DistanceFromMiddle : 0;

	public float Zoom
	{
		get
		{
			if (!IsActive)
			{
				return 1;
			}

			bool isShowingSpace = IsLeaving == isBoarding;
			float amount = MathHelper.SmoothStep(0, 1, 1 - DistanceFromMiddle);
			return MathHelper.Lerp(1, isShowingSpace ? SpaceZoom : InteriorZoom, amount);
		}
	}

	//0 when swapping screens, and 1 at the start and end
	private float DistanceFromMiddle => (float)Math.Min(1, Math.Abs((elapsed - HalfDuration) / HalfDuration));

	public static bool AppliesTo(GameState from, GameState to)
	{
		return (from == GameState.SpaceFlight && to == GameState.OnBoard) ||
			(from == GameState.OnBoard && to == GameState.SpaceFlight);
	}

	public void Begin(GameState destination)
	{
		isBoarding = destination == GameState.OnBoard;
		elapsed = TimeSpan.Zero;
		IsActive = true;
	}

	public void Update(TimeSpan elapsedTime)
	{
		elapsed += elapsedTime < MaximumStep ? elapsedTime : MaximumStep;
		IsActive = IsActive && elapsed < HalfDuration * 2;
	}
}
