using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ShootyTheShape.AI.Behaviours;
using ShootyTheShape.AI.Movement.MovementsTypes;
using ShootyTheShape.AI.Targeting.TargetingTypes;
using ShootyTheShape.Entities;
using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.PlayAreas;
using Xunit;

namespace ShootyTheShape.Tests.AI;

[Collection("Game state")]
public class EnemyMovementTests : IDisposable
{
	private readonly IPlayArea _originalPlayArea = GameRoot.PlayArea;
	private readonly Enemy _enemy = new Enemy(Vector2.Zero, null, null, null);
	private readonly TestEntity _target = new TestEntity { Position = new Vector2(300, 0) };

	public EnemyMovementTests()
	{
		GameRoot.PlayArea = new OpenPlayArea(() => Vector2.Zero, 10000);
	}

	[Fact]
	public void DriftingEnemyKeepsSlidingWhileItTurnsToFaceItsTarget()
	{
		var behaviour = new FollowEntity(_enemy, new DriftFlying(_enemy, 5), new TargetEntity(_enemy, _target, -1));
		_enemy.Velocity = new Vector2(5, 0);
		_target.Position = new Vector2(0, 5000);

		Run(behaviour, 13);

		Assert.Equal(MathHelper.PiOver2, _enemy.Orientation, 1);
		Assert.True(_enemy.Velocity.X > 2);
	}

	[Fact]
	public void DriftingEnemySettlesAtItsTopSpeed()
	{
		_target.Position = new Vector2(100000, 0);
		var behaviour = new FollowEntity(_enemy, new DriftFlying(_enemy, 5), new TargetEntity(_enemy, _target, -1));

		for (int i = 0; i < 200; i++)
		{
			behaviour.RunBehaviour();
			Assert.True(_enemy.Velocity.Length() <= 5.01f);
			_enemy.Velocity *= Enemy.DriftMomentum;
		}

		Assert.InRange(_enemy.Velocity.Length(), 4.7f, 5);
	}

	[Fact]
	public void DashAttackWindsUpDashesDriftsAndThenWaitsBeforeRepeating()
	{
		List<EnemyMotion> motions = Run(CreateDashAttack(range: 1000), 16);

		var expected = Enumerable.Repeat(EnemyMotion.WindingUp, 3)
			.Concat(Enumerable.Repeat(EnemyMotion.Dashing, 4))
			.Concat(Enumerable.Repeat(EnemyMotion.Drifting, 5))
			.Concat(Enumerable.Repeat(EnemyMotion.Flying, 2))
			.Concat(Enumerable.Repeat(EnemyMotion.WindingUp, 2));
		Assert.Equal(expected, motions);
	}

	[Fact]
	public void DashDoesNotFollowATargetThatDodges()
	{
		DashAttack behaviour = CreateDashAttack(range: 1000);
		Run(behaviour, 4);
		_target.Position = new Vector2(0, 300);
		Run(behaviour, 3);

		Assert.Equal(EnemyMotion.Dashing, _enemy.Motion);
		Assert.Equal(20, _enemy.Velocity.X, 3);
		Assert.Equal(0, _enemy.Velocity.Y, 3);
	}

	[Fact]
	public void DashAttackOnlyApproachesWhileOutOfRange()
	{
		List<EnemyMotion> motions = Run(CreateDashAttack(range: 50), 10);

		Assert.All(motions, motion => Assert.Equal(EnemyMotion.Flying, motion));
	}

	public void Dispose()
	{
		GameRoot.PlayArea = _originalPlayArea;
	}

	private DashAttack CreateDashAttack(float range)
	{
		return new DashAttack(
			_enemy,
			new SmoothFlying(_enemy, .8f),
			new TargetEntity(_enemy, _target, range),
			new DashAttackConfig { DashSpeed = 20, WindUpFrames = 3, DashFrames = 4, DriftFrames = 5, CooldownFrames = 2 });
	}

	//A new enemy doesn't run its own behaviours for the first 60 frames, so they are run by hand
	private List<EnemyMotion> Run(Behaviour behaviour, int frames)
	{
		var motions = new List<EnemyMotion>();

		for (int i = 0; i < frames; i++)
		{
			behaviour.RunBehaviour();
			_enemy.Update();
			motions.Add(_enemy.Motion);
		}

		return motions;
	}

	private sealed class TestEntity : Entity
	{
		public TestEntity() : base(null, null, null)
		{
		}

		public override void Update()
		{
		}
	}
}
