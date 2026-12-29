using System;
using ShootyTheShape.Universe;

namespace ShootyTheShape.Ui;

/// <summary>
/// Shows how long the universe has left, turning everything red as the collapse approaches.
/// </summary>
internal sealed class CollapseClockView
{
	private const float MaximumTint = .35f;
	private const float TimerTextScale = 1.1f;

	private readonly UiCanvas _canvas;

	public CollapseClockView(UiCanvas canvas)
	{
		_canvas = canvas;
	}

	public void Draw(Iteration iteration, bool isPaused = false)
	{
		IterationClock clock = iteration.Clock;
		Color color = Color.White;

		if (clock.IsCollapseImminent)
		{
			float pulse = .75f + .25f * (float)Math.Sin(clock.Remaining.TotalSeconds * Math.PI * 2);
			_canvas.Fill(UiCanvas.ScreenBounds, Color.DarkRed * (clock.CollapseProgress * MaximumTint * pulse));
			color = Color.OrangeRed;
		}

		float centre = UiCanvas.ScreenSize.X / 2f;
		_canvas.CentredText(UiCanvas.FormatTime(clock.Remaining), new Vector2(centre, 20), color, TimerTextScale);
		_canvas.CentredText(
			GetCaption(iteration, isPaused),
			new Vector2(centre, 80), color * .8f, UiCanvas.SmallText);
	}

	private static string GetCaption(Iteration iteration, bool isPaused)
	{
		if (isPaused)
		{
			return $"Iteration {iteration.Number} - time paused";
		}

		return iteration.Clock.IsCollapseImminent ? "The universe is collapsing" : $"Iteration {iteration.Number}";
	}
}
