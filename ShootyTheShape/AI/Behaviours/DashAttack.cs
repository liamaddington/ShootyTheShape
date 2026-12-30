using System.Linq;
using ShootyTheShape.AI.Movement;
using ShootyTheShape.AI.Targeting;
using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.Entities.Enemies.Enums;

namespace ShootyTheShape.AI.Behaviours;

/// <summary>
/// Approaches the target, and once it is in range winds up, dashes at it and drifts past.
/// The direction is fixed when the dash begins, so it can be dodged.
/// </summary>
internal class DashAttack : Behaviour
{
	private readonly Enemy _enemy;
	private readonly DashAttackConfig _config;

	private Stage _stage = Stage.Approach;
	private int _framesRemaining;

	/// <param name="approach">How the enemy moves between dashes.</param>
	/// <param name="targeting">Who to attack, with the range that dashes begin at.</param>
	public DashAttack(Enemy enemy, IMovementType approach, ITargeting targeting, DashAttackConfig config) : base(enemy)
	{
		_enemy = enemy;
		_config = config;
		_framesRemaining = config.InitialCooldownFrames;
		movementType = approach;
		Targets.Add(targeting);
	}

	public override void BehaviourLogic()
	{
		ITargeting target = Targets.First();
		target.TargetingLogic();
		_enemy.VectorDistanceToTarget = target.VectorDistance;
		_enemy.AimDirection = target.VectorDistance.ToAngle();

		if (_framesRemaining > 0)
		{
			--_framesRemaining;
		}
		else if (_stage != Stage.Approach || target.InRange)
		{
			StartNextStage();
		}

		if (_stage == Stage.Approach)
		{
			_enemy.Motion = EnemyMotion.Flying;
			movementType.MovementLogic();
		}
	}

	private void StartNextStage()
	{
		switch (_stage)
		{
			case Stage.Approach:
				StartStage(Stage.WindUp, EnemyMotion.WindingUp, _config.WindUpFrames);
				break;
			case Stage.WindUp:
				StartStage(Stage.Dash, EnemyMotion.Dashing, _config.DashFrames);
				_enemy.Velocity = _enemy.AimDirection.ToDirection() * _config.DashSpeed;
				break;
			case Stage.Dash:
				StartStage(Stage.Drift, EnemyMotion.Drifting, _config.DriftFrames);
				break;
			case Stage.Drift:
				StartStage(Stage.Approach, EnemyMotion.Flying, _config.CooldownFrames);
				break;
		}
	}

	private void StartStage(Stage stage, EnemyMotion motion, int frames)
	{
		_stage = stage;
		_enemy.Motion = motion;

		//The frame a stage starts on counts towards it
		_framesRemaining = frames - 1;
	}

	private enum Stage
	{
		Approach,
		WindUp,
		Dash,
		Drift
	}
}
