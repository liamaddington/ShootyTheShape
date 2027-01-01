using System;
using Microsoft.Xna.Framework;
using ShootyTheShape.Entities;
using ShootyTheShape.Entities.Player;
using Xunit;

namespace ShootyTheShape.Tests.Player;

public class ShipMovementTests
{
	private const float TopSpeed = 8;

	private static readonly ShipControls Forward = new ShipControls(1, 0, false, false);
	private static readonly ShipControls Dash = new ShipControls(0, 0, true, false);
	private static readonly ShipControls Drift = new ShipControls(0, 0, false, true);
	private static readonly ShipControls DriftAndTurn = Drift with { Steering = 1 };

	private readonly TestShip _ship = new TestShip { Orientation = 0 };
	private readonly ShipMovement _movement;

	public ShipMovementTests()
	{
		_movement = new ShipMovement(_ship);
	}

	[Fact]
	public void DriftingTurnsTheShipWithoutChangingWhereItIsGoing()
	{
		Run(Forward, 60);
		Run(DriftAndTurn, 25);

		Assert.True(_ship.Orientation > 1.5f);
		Assert.Equal(0, _ship.Velocity.Y, 3);
		Assert.InRange(_ship.Velocity.X, TopSpeed * .85f, TopSpeed);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(-1)]
	public void ThrottleOnlyMildlyBendsADrift(float throttle)
	{
		Run(Forward, 60);
		_ship.Orientation = MathHelper.PiOver2;
		Run(Drift with { Throttle = throttle }, 30);

		//Normal flight would be at or near full speed in the new direction by now
		Assert.InRange(_ship.Velocity.Y * throttle, 1, 3);
		Assert.True(_ship.Velocity.X > TopSpeed * .75f);
		Assert.True(_ship.Velocity.Length() <= TopSpeed + .1f);
	}

	[Fact]
	public void TurningBuildsUpAndCarriesOnWhileDrifting()
	{
		Run(DriftAndTurn, 1);
		float firstTurn = _ship.Orientation;
		Run(DriftAndTurn, 14);
		float beforeLastTurn = _ship.Orientation;
		Run(DriftAndTurn, 1);
		float released = _ship.Orientation;
		Assert.True(released - beforeLastTurn > firstTurn * 3);

		Run(Drift, 40);
		float settled = _ship.Orientation;
		Assert.InRange(settled - released, .1f, .4f);

		Run(Drift, 1);
		Assert.Equal(settled, _ship.Orientation, 3);
	}

	[Fact]
	public void EndingADriftBringsTheShipRoundSmoothly()
	{
		Run(Forward, 60);
		Run(DriftAndTurn, 25);

		for (int i = 0; i < 90; i++)
		{
			Vector2 previous = _ship.Velocity;
			Run(Forward, 1);
			Assert.True(Vector2.Distance(previous, _ship.Velocity) < 1.5f);
		}

		Vector2 expected = new Vector2(MathF.Cos(_ship.Orientation), MathF.Sin(_ship.Orientation)) * TopSpeed;
		Assert.True(Vector2.Distance(expected, _ship.Velocity) < .05f);
	}

	[Theory]
	[InlineData(0, 1)]
	[InlineData(-1, -1)]
	public void DashGoesForwardsUnlessReversing(float throttle, int expectedDirection)
	{
		Run(Dash with { Throttle = throttle }, 1);

		Assert.True(_movement.IsDashing);
		Assert.True(_ship.Velocity.X * expectedDirection > TopSpeed * 2);
	}

	[Fact]
	public void DashHasToRechargeBeforeBeingUsedAgain()
	{
		Run(Dash, 1);
		Run(Dash, 74);
		Assert.False(_movement.IsDashing);
		Assert.True(_movement.DashCharge < 1);

		Run(Dash, 2);
		Assert.True(_movement.IsDashing);
	}

	[Fact]
	public void DashSpeedCannotBeKeptByDrifting()
	{
		Run(Dash, 1);
		Run(Drift with { Throttle = 1 }, 70);

		Assert.InRange(_ship.Velocity.Length(), 1, TopSpeed + .1f);
	}

	[Fact]
	public void ResetStopsTheShipAndRechargesTheDash()
	{
		Run(Dash, 3);

		_movement.Reset();
		Run(default, 1);

		Assert.Equal(Vector2.Zero, _ship.Velocity);
		Assert.Equal(1, _movement.DashCharge);
	}

	[Fact]
	public void AccelerationAndBrakingAreSeparate()
	{
		var quickStart = ShipPerformance.Standard with { Acceleration = 2 };
		var quickStop = ShipPerformance.Standard with { Deceleration = 2 };

		_movement.Update(Forward, quickStart);
		Assert.Equal(.5f, _ship.Velocity.X, 3);

		_movement.Update(Forward, quickStop);
		Assert.Equal(.75f, _ship.Velocity.X, 3);

		Run(Forward, 60);
		_movement.Update(Forward with { Throttle = -1 }, quickStop);
		Assert.Equal(TopSpeed - .7f, _ship.Velocity.X, 3);

		_movement.Reset();
		Run(Forward, 60);
		_movement.Update(default, quickStop);
		Assert.Equal(TopSpeed * .92f, _ship.Velocity.X, 3);
	}

	private void Run(ShipControls controls, int frames)
	{
		for (int i = 0; i < frames; i++)
		{
			_movement.Update(controls, ShipPerformance.Standard);
		}
	}

	private sealed class TestShip : Entity
	{
		public TestShip() : base(null, null, null)
		{
		}

		public override void Update()
		{
		}
	}
}
