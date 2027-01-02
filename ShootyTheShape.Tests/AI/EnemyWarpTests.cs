using System;
using Microsoft.Xna.Framework;
using ShootyTheShape.Entities;
using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.PlayAreas;
using Xunit;

namespace ShootyTheShape.Tests.AI;

[Collection("Game state")]
public class EnemyWarpTests : IDisposable
{
	private const int ArrivalFrames = WarpIn.OpeningFrames + WarpIn.EmergingFrames;

	private readonly IPlayArea _originalPlayArea = GameRoot.PlayArea;
	private readonly Enemy _enemy = new Enemy(new Vector2(100, 100), null, null, null);

	public EnemyWarpTests()
	{
		GameRoot.PlayArea = new OpenPlayArea(() => Vector2.Zero, 10000);
	}

	[Fact]
	public void EnemyIsInactiveUntilItHasArrived()
	{
		_enemy.WarpInFacing(Vector2.Zero);

		Run(ArrivalFrames - 1);
		Assert.False(_enemy.IsActive);

		Run(1);
		Assert.True(_enemy.IsActive);
	}

	[Fact]
	public void EnemyFacesItsTargetAndStaysPutWhileArriving()
	{
		_enemy.WarpInFacing(new Vector2(100, 500));
		_enemy.Velocity = new Vector2(5, 0);

		Run(ArrivalFrames - 1);

		Assert.Equal(MathHelper.PiOver2, _enemy.Orientation, 3);
		Assert.Equal(new Vector2(100, 100), _enemy.Position);
	}

	[Fact]
	public void EnemyWhichDoesNotWarpIsActiveStraightAway()
	{
		Assert.True(_enemy.IsActive);
	}

	public void Dispose()
	{
		GameRoot.PlayArea = _originalPlayArea;
	}

	private void Run(int frames)
	{
		for (int i = 0; i < frames; i++)
		{
			_enemy.Update();
		}
	}
}
