using System;

namespace ShootyTheShape.Ship;

/// <summary>
/// How much damage the ship can take. The shield is hit first and recharges by itself after a while without
/// being hit. Health only comes back by being repaired, and the ship is destroyed without any.
/// </summary>
public sealed class ShipDefences
{
	public const float MaximumHealth = 100;
	public const float MaximumShield = 50;

	/// <summary>How many frames without being hit it takes for the shield to start recharging.</summary>
	public const int ShieldRechargeDelay = 240;

	private const float ShieldRechargePerFrame = .3f;

	private int _framesUntilRecharge;

	public float Health { get; private set; } = MaximumHealth;
	public float Shield { get; private set; } = MaximumShield;
	public bool IsDestroyed => Health <= 0;
	public bool IsDamaged => Health < MaximumHealth;

	/// <summary>Recharges the shield. Call this once for each frame spent in space.</summary>
	public void Update()
	{
		if (IsDestroyed)
		{
			return;
		}

		if (_framesUntilRecharge > 0)
		{
			--_framesUntilRecharge;
			return;
		}

		Shield = Math.Min(Shield + ShieldRechargePerFrame, MaximumShield);
	}

	/// <summary>Damages the shield, with whatever it cannot absorb going through to the ship's health.</summary>
	public void TakeDamage(float damage)
	{
		float absorbed = Math.Min(damage, Shield);
		Shield -= absorbed;
		Health = Math.Max(Health - (damage - absorbed), 0);
		_framesUntilRecharge = ShieldRechargeDelay;
	}

	/// <returns>Whether there was anything to repair. A destroyed ship is beyond it.</returns>
	public bool TryRepair(float amount)
	{
		if (IsDestroyed || !IsDamaged)
		{
			return false;
		}

		Health = Math.Min(Health + amount, MaximumHealth);
		return true;
	}

	/// <summary>Goes back to being undamaged with a full shield.</summary>
	public void Restore()
	{
		Health = MaximumHealth;
		Shield = MaximumShield;
		_framesUntilRecharge = 0;
	}
}
