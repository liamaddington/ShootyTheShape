using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.Entities.Enemies.Enums;

namespace ShootyTheShape.AI.Movement.MovementsTypes;

/// <summary>
/// Pushes an enemy towards its target while it keeps its momentum, so that it slides wide when the target turns.
/// </summary>
internal class DriftFlying : IMovementType
{
	private Enemy _enemy { get; }
	private float _topSpeed { get; }

	public DriftFlying(Enemy enemy, float topSpeed)
	{
		_enemy = enemy;
		_topSpeed = topSpeed;
	}

	public void MovementLogic()
	{
		_enemy.Motion = EnemyMotion.Drifting;

		if (_enemy.VectorDistanceToTarget != Vector2.Zero)
		{
			//Balances out the momentum lost each frame once top speed has been reached
			float thrust = _topSpeed * (1 - Enemy.DriftMomentum);
			_enemy.Velocity += Vector2.Normalize(_enemy.VectorDistanceToTarget) * thrust;
		}
	}

	public void DecelerateLogic()
	{
		// The enemy slowly loses its momentum by itself.
	}
}
