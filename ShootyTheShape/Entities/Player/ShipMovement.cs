using System;

namespace ShootyTheShape.Entities.Player;

/// <summary>
/// Turns the pilot's controls into the ship's heading and velocity.
/// Normally the engines pull the ship the way it faces. Drifting eases them off, so it can turn freely while
/// mostly carrying on the way it was going, and dashing is a short burst of speed.
/// </summary>
internal sealed class ShipMovement
{
	private const float MaximumForwardSpeed = 8f;
	private const float MaximumReverseSpeed = 4f;
	private const float ForwardAcceleration = 0.25f;
	private const float ReverseAcceleration = 0.35f;
	private const float SteeringSpeed = 0.045f;
	private const float RollingResistance = 0.04f;

	private const float DriftSteeringMultiplier = 1.6f;
	private const float DriftResistance = 0.004f;

	/// <summary>How much of the engines' normal acceleration is left while drifting.</summary>
	private const float DriftThrottleMultiplier = 0.25f;

	/// <summary>How quickly turning speeds up and slows down while drifting, where 1 is instantly.</summary>
	private const float DriftTurnResponse = 0.2f;

	/// <summary>How quickly the ship loses momentum its engines aren't producing.</summary>
	private const float Grip = 0.1f;

	private const float DashSpeed = 22f;
	private const int DashFrames = 10;
	private const int DashCooldownFrames = 75;
	private const float DashReverseThreshold = -0.5f;

	private readonly Entity _ship;

	private float _turnSpeed;
	private float _engineSpeed;
	private Vector2 _slide;
	private Vector2 _dashDirection;
	private int _dashFramesRemaining;
	private int _dashCooldownRemaining;

	public bool IsDrifting { get; private set; }
	public bool IsDashing => _dashFramesRemaining > 0;

	/// <summary>How far the dash has recharged, where 1 is ready to use.</summary>
	public float DashCharge => 1 - (float)_dashCooldownRemaining / DashCooldownFrames;

	public ShipMovement(Entity ship)
	{
		_ship = ship;
	}

	public void Update(ShipControls controls, ShipPerformance performance)
	{
		IsDrifting = controls.DriftHeld;
		Steer(controls.Steering * performance.Handling);

		if (_dashCooldownRemaining > 0)
		{
			--_dashCooldownRemaining;
		}
		else if (controls.DashPressed)
		{
			StartDash(controls.Throttle);
		}

		if (IsDashing)
		{
			Dash(performance);
		}
		else if (IsDrifting)
		{
			Drift(controls.Throttle, performance);
		}
		else
		{
			Drive(controls.Throttle, performance);
		}
	}

	/// <summary>Brings the ship to a halt with its dash ready to use.</summary>
	public void Reset()
	{
		_ship.Velocity = Vector2.Zero;
		_turnSpeed = 0;
		_engineSpeed = 0;
		_slide = Vector2.Zero;
		_dashFramesRemaining = 0;
		_dashCooldownRemaining = 0;
		IsDrifting = false;
	}

	private void Steer(float steering)
	{
		_turnSpeed = IsDrifting
			? MathHelper.Lerp(_turnSpeed, steering * SteeringSpeed * DriftSteeringMultiplier, DriftTurnResponse)
			: steering * SteeringSpeed;
		_ship.Orientation = MathHelper.WrapAngle(_ship.Orientation + _turnSpeed);
	}

	private void StartDash(float throttle)
	{
		Vector2 forward = _ship.Orientation.ToDirection();
		_dashDirection = throttle < DashReverseThreshold ? -forward : forward;
		_dashFramesRemaining = DashFrames;
		_dashCooldownRemaining = DashCooldownFrames;
	}

	private void Dash(ShipPerformance performance)
	{
		--_dashFramesRemaining;
		_ship.Velocity = _dashDirection * DashSpeed * performance.Speed;
		SplitMomentum(performance);
	}

	private void Drift(float throttle, ShipPerformance performance)
	{
		//Only top speed can be coasted at, otherwise a dash could be held on to by drifting
		float topSpeed = MaximumForwardSpeed * performance.Speed;
		float previousSpeed = _ship.Velocity.Length();
		float speedLimit = previousSpeed > topSpeed ? MathHelper.Lerp(previousSpeed, topSpeed, Grip) : topSpeed;

		_ship.Velocity += _ship.Orientation.ToDirection() * GetAcceleration(throttle) * performance.Acceleration * DriftThrottleMultiplier;
		_ship.Velocity *= 1 - DriftResistance;

		float speed = _ship.Velocity.Length();

		if (speed > speedLimit)
		{
			_ship.Velocity *= speedLimit / speed;
		}

		SplitMomentum(performance);
	}

	private void Drive(float throttle, ShipPerformance performance)
	{
		ApplyThrottle(throttle, performance);
		_slide *= 1 - Grip;

		if (_slide.LengthSquared() < 0.0001f)
		{
			_slide = Vector2.Zero;
		}

		_ship.Velocity = _ship.Orientation.ToDirection() * _engineSpeed + _slide;
	}

	/// <summary>
	/// Hands as much of the current velocity to the engines as they could produce themselves and leaves the
	/// rest as a slide, so that going back to normal flight doesn't change the velocity suddenly.
	/// </summary>
	private void SplitMomentum(ShipPerformance performance)
	{
		Vector2 forward = _ship.Orientation.ToDirection();
		_engineSpeed = ClampEngineSpeed(Vector2.Dot(_ship.Velocity, forward), performance);
		_slide = _ship.Velocity - forward * _engineSpeed;
	}

	private void ApplyThrottle(float throttle, ShipPerformance performance)
	{
		if (throttle == 0)
		{
			_engineSpeed = MathHelper.Lerp(_engineSpeed, 0, Math.Min(RollingResistance * performance.Deceleration, 1));
		}
		else
		{
			bool isBraking = throttle * _engineSpeed < 0;
			_engineSpeed += GetAcceleration(throttle) * (isBraking ? performance.Deceleration : performance.Acceleration);
		}

		_engineSpeed = ClampEngineSpeed(_engineSpeed, performance);

		if (Math.Abs(_engineSpeed) < 0.01f)
		{
			_engineSpeed = 0;
		}
	}

	private static float GetAcceleration(float throttle)
	{
		return throttle * (throttle > 0 ? ForwardAcceleration : ReverseAcceleration);
	}

	private static float ClampEngineSpeed(float speed, ShipPerformance performance)
	{
		return MathHelper.Clamp(speed, -MaximumReverseSpeed * performance.Speed, MaximumForwardSpeed * performance.Speed);
	}
}
