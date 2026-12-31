using ShootyTheShape.Ship;
using Xunit;

namespace ShootyTheShape.Tests.Ship;

public class ShipDefencesTests
{
	private readonly ShipDefences _defences = new();

	[Fact]
	public void ShieldTakesDamageBeforeHealth()
	{
		_defences.TakeDamage(20);
		Assert.Equal(30, _defences.Shield);
		Assert.Equal(100, _defences.Health);

		_defences.TakeDamage(40);
		Assert.Equal(0, _defences.Shield);
		Assert.Equal(90, _defences.Health);
	}

	[Fact]
	public void ShieldOnlyRechargesAfterADelay()
	{
		_defences.TakeDamage(50);

		Wait(ShipDefences.ShieldRechargeDelay);
		Assert.Equal(0, _defences.Shield);

		Wait(1);
		Assert.True(_defences.Shield > 0);

		Wait(1000);
		Assert.Equal(ShipDefences.MaximumShield, _defences.Shield);
	}

	[Fact]
	public void BeingHitAgainRestartsTheDelay()
	{
		_defences.TakeDamage(20);
		Wait(ShipDefences.ShieldRechargeDelay - 1);
		_defences.TakeDamage(10);
		Wait(ShipDefences.ShieldRechargeDelay);

		Assert.Equal(20, _defences.Shield);
	}

	[Fact]
	public void HealthNeverComesBackByItself()
	{
		_defences.TakeDamage(80);
		Wait(10000);

		Assert.Equal(70, _defences.Health);
		Assert.Equal(ShipDefences.MaximumShield, _defences.Shield);
	}

	[Fact]
	public void RepairsStopAtFullHealth()
	{
		Assert.False(_defences.TryRepair(25));

		_defences.TakeDamage(60);

		Assert.True(_defences.TryRepair(25));
		Assert.Equal(100, _defences.Health);
	}

	[Fact]
	public void DestroyedShipCannotRechargeOrBeRepaired()
	{
		_defences.TakeDamage(1000);
		Wait(10000);

		Assert.True(_defences.IsDestroyed);
		Assert.Equal(0, _defences.Shield);
		Assert.False(_defences.TryRepair(100));

		_defences.Restore();
		Assert.False(_defences.IsDestroyed);
		Assert.Equal(ShipDefences.MaximumShield, _defences.Shield);
	}

	private void Wait(int frames)
	{
		for (int i = 0; i < frames; i++)
		{
			_defences.Update();
		}
	}
}
