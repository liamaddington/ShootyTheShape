using System;

namespace ShootyTheShape.Universe;

/// <summary>
/// Counts down to the universe collapsing using game time, so it stops whenever the game does.
/// </summary>
public sealed class IterationClock
{
	private readonly TimeSpan _warningDuration;

	public TimeSpan Remaining { get; private set; }
	public bool IsExpired => Remaining <= TimeSpan.Zero;
	public bool IsCollapseImminent => Remaining <= _warningDuration;

	/// <summary>How far through the warning period the universe is, from 0 to 1.</summary>
	public float CollapseProgress => IsCollapseImminent && _warningDuration > TimeSpan.Zero
		? 1 - (float)(Remaining / _warningDuration)
		: 0;

	public IterationClock(TimeSpan duration, TimeSpan warningDuration)
	{
		Remaining = duration;
		_warningDuration = warningDuration;
	}

	public void Tick(TimeSpan elapsed)
	{
		Remaining = elapsed >= Remaining ? TimeSpan.Zero : Remaining - elapsed;
	}

	/// <summary>Skips ahead to the given time remaining. Never adds time.</summary>
	public void SkipTo(TimeSpan remaining)
	{
		if (remaining < Remaining)
		{
			Remaining = remaining;
		}
	}
}
