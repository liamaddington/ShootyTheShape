namespace ShootyTheShape.Entities.Player;

/// <summary>What the pilot is asking the ship to do this frame.</summary>
internal readonly record struct ShipControls(float Throttle, float Steering, bool DashPressed, bool DriftHeld);
