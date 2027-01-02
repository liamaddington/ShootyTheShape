using NSubstitute;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.SpaceFlight;
using Xunit;

namespace ShootyTheShape.Tests.SpaceFlight;

public class ViewZoomTests
{
	private readonly ViewSettings _settings = new ViewSettings();
	private readonly IShipStats _stats = Substitute.For<IShipStats>();
	private readonly ViewZoom _zoom;

	public ViewZoomTests()
	{
		_stats.GetMultiplier(StatType.ViewDistance).Returns(1);
		_zoom = new ViewZoom(_settings, _stats);
	}

	[Fact]
	public void StartsAtTheDefaultDistance()
	{
		_zoom.Update(0);

		Assert.Equal(_settings.DefaultDistance, _zoom.ViewDistance, 3);
	}

	[Fact]
	public void ScrollingMovesSmoothlyByOneStep()
	{
		float target = _settings.DefaultDistance * _settings.ScrollStep;

		_zoom.Update(-1);
		Assert.InRange(_zoom.ViewDistance, _settings.DefaultDistance + .001f, target - .001f);

		Settle();
		Assert.Equal(target, _zoom.ViewDistance, 3);
	}

	[Theory]
	[InlineData(100)]
	[InlineData(-100)]
	public void StopsAtTheLimits(float zoomInput)
	{
		_zoom.Update(zoomInput);
		Settle();

		float limit = zoomInput > 0 ? _settings.ClosestDistance : _settings.FurthestDistance;
		Assert.Equal(limit, _zoom.ViewDistance, 3);
	}

	[Fact]
	public void ViewDistanceStatExtendsTheChosenDistance()
	{
		_stats.GetMultiplier(StatType.ViewDistance).Returns(1.5f);

		Assert.Equal(_settings.DefaultDistance * 1.5f, _zoom.ViewDistance, 3);
	}

	private void Settle()
	{
		for (int i = 0; i < 200; i++)
		{
			_zoom.Update(0);
		}
	}
}
