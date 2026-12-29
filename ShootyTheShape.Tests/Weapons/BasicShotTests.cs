using System;
using Microsoft.Xna.Framework;
using NSubstitute;
using ShootyTheShape.Entities;
using ShootyTheShape.Entities.Player.Weapons;
using ShootyTheShape.Entities.Projectiles;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Ship.Stats;
using Xunit;

namespace ShootyTheShape.Tests.Weapons;

[Collection("Game state")]
public class BasicShotTests : IDisposable
{
	[Theory]
	[InlineData(0f, 1, 0)]
	[InlineData(MathHelper.PiOver2, 0, 1)]
	[InlineData(MathHelper.Pi, -1, 0)]
	public void FiresTheWayTheShipFacesInsteadOfWhereThePlayerAims(float orientation, float expectedX, float expectedY)
	{
		var expectedDirection = new Vector2(expectedX, expectedY);
		var sideways = new Vector2(-expectedDirection.Y, expectedDirection.X);
		var ship = new TestShip { Orientation = orientation, Position = new Vector2(100, 200), Velocity = expectedDirection * 5 + sideways * 6 };
		var input = Substitute.For<IInputService>();
		input.GetAimDirection().Returns(Vector2.Normalize(new Vector2(-1, -1)));
		var weapon = new BasicShot(
			ship,
			Substitute.For<IContentService>(),
			Substitute.For<IAudioService>(),
			Substitute.For<IRenderService>(),
			input,
			new ShipStats(Array.Empty<IStatModifierSource>()),
			1, 1, 1, 1);

		for (int i = 0; i < 10; i++)
		{
			weapon.ApplyCooldowns();
		}

		weapon.Fire();

		Bullet bullet = Assert.Single(EntityManager.Bullets.Values);
		Assert.True(Vector2.Distance(expectedDirection * 19, bullet.Velocity) < .001f);
		Assert.True(Vector2.Distance(ship.Position + expectedDirection * 40, bullet.Position) < .001f);
	}

	public void Dispose()
	{
		EntityManager.RemoveAllExceptPlayers();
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
