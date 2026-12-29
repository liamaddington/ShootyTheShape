using System;
using System.Collections.Generic;

namespace ShootyTheShape.Ui;

/// <summary>
/// Short messages which appear on any screen and fade away.
/// </summary>
internal sealed class NotificationFeed
{
	private const int MaximumVisible = 6;
	private const int LineHeight = 34;

	private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(4);
	private static readonly TimeSpan FadeDuration = TimeSpan.FromSeconds(1);
	private static readonly Vector2 Position = new Vector2(40, 220);

	private readonly List<Notification> _notifications = new();
	private readonly UiCanvas _canvas;

	public NotificationFeed(UiCanvas canvas)
	{
		_canvas = canvas;
	}

	public void Post(string message, Color color)
	{
		_notifications.Add(new Notification { Message = message, Color = color, Remaining = Lifetime });

		if (_notifications.Count > MaximumVisible)
		{
			_notifications.RemoveAt(0);
		}
	}

	public void Clear()
	{
		_notifications.Clear();
	}

	public void Update(TimeSpan elapsed)
	{
		foreach (Notification notification in _notifications)
		{
			notification.Remaining -= elapsed;
		}

		_notifications.RemoveAll(notification => notification.Remaining <= TimeSpan.Zero);
	}

	public void Draw()
	{
		for (int i = 0; i < _notifications.Count; i++)
		{
			Notification notification = _notifications[i];
			float opacity = Math.Min(1, (float)(notification.Remaining / FadeDuration));
			_canvas.Text(notification.Message, Position + new Vector2(0, i * LineHeight), notification.Color * opacity);
		}
	}

	private sealed class Notification
	{
		public string Message { get; init; }
		public Color Color { get; init; }
		public TimeSpan Remaining { get; set; }
	}
}
