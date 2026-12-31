using System;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Entities.Projectiles;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Entities.Enemies;

public class Enemy : Entity
{
	/// <summary>The part of its velocity a drifting enemy keeps each frame.</summary>
	public const float DriftMomentum = .95f;

	private const float FlyingMomentum = .8f;
	private const float DriftTurnSpeed = .12f;
	private const float GlowSize = 3;
	private const float MinimumTrailSpeed = 2;
	private const float MinimumTrailAngle = .5f;

	public static Random rand = new Random();

	public EnemyName Name { get; set; }
	private int timeUntilStart = 60;
	public bool IsActive { get { return timeUntilStart <= 0; } }
	public int PointValue { get; }
	public float HitPoints = 1;

	/// <summary>How much damage flying into this does to the player's ship.</summary>
	public float ContactDamage { get; protected set; } = 20;

	public bool IsBoss { get; set; }
	public EnemyMotion Motion { get; set; } = EnemyMotion.Flying;

	private readonly MotionTrail _trail = new MotionTrail();

	public Enemy(Vector2 position, IContentService contentService, IAudioService audioService, IRenderService renderService)
		: base(contentService, audioService, renderService)
	{
		Position = position;
		color = Color.Transparent;
		PointValue = 1;
		IsBoss = false;
	}

	public override void Update()
	{
		if (timeUntilStart <= 0)
		{
			RunAllBehaviours();
			color = Color.White;
		}
		else
		{
			timeUntilStart--;
			color = Color.White * (1 - timeUntilStart / 60f);
		}

		Position += Velocity;
		UpdateOrientation();
		_trail.Update(this, IsLeavingTrail());
		Position = GameRoot.ClampToArena(Position, Size / 2);

		Velocity *= GetMomentum();
	}

	public override void Draw()
	{
		_trail.Draw(DrawAfterImage);

		if (Motion == EnemyMotion.WindingUp)
		{
			DrawWindUpGlow();
		}

		base.Draw();
	}

	private void DrawAfterImage(Vector2 position, float orientation, float opacity)
	{
		renderService.DrawWorld(texture, position, null, Color.White * opacity, orientation, Size / 2f, scale, 0, 0);
	}

	private void DrawWindUpGlow()
	{
		Texture2D glow = contentService.GetPlaceholderTexture(PlaceholderShape.Circle);
		var origin = new Vector2(glow.Width, glow.Height) / 2;
		float glowScale = Radius * GlowSize / glow.Width;

		//Two layers, so that it is brighter towards the middle
		renderService.DrawWorld(glow, Position, null, Color.OrangeRed * .35f, 0, origin, glowScale, 0, 0);
		renderService.DrawWorld(glow, Position, null, Color.OrangeRed * .5f, 0, origin, glowScale * .75f, 0, 0);
	}

	private void UpdateOrientation()
	{
		if (Motion is EnemyMotion.Drifting or EnemyMotion.WindingUp)
		{
			float turn = MathHelper.WrapAngle(AimDirection - Orientation);
			Orientation = MathHelper.WrapAngle(Orientation + MathHelper.Clamp(turn, -DriftTurnSpeed, DriftTurnSpeed));
		}
		else
		{
			Orientation = Velocity.ToAngle();
		}
	}

	private float GetMomentum()
	{
		return Motion switch
		{
			EnemyMotion.Dashing => 1,
			EnemyMotion.Drifting => DriftMomentum,
			_ => FlyingMomentum
		};
	}

	private bool IsLeavingTrail()
	{
		if (Motion == EnemyMotion.Dashing)
		{
			return true;
		}

		//Only when visibly sliding, rather than drifting straight ahead
		return Motion == EnemyMotion.Drifting
			&& Velocity.Length() > MinimumTrailSpeed
			&& Math.Abs(MathHelper.WrapAngle(Velocity.ToAngle() - Orientation)) > MinimumTrailAngle;
	}

	public void MoveAwayFromCollidingEnemy(Enemy other)
	{
		var distanceFromOtherEnemy = Position - other.Position;
		Velocity += 10 * distanceFromOtherEnemy / (distanceFromOtherEnemy.LengthSquared() + 1);
	}

	public void WasShot(Bullet bullet)
	{
		HitPoints -= bullet.Damage;

		if (HitPoints <= 0)
		{
			IsExpired = true;
			//deathSound.Play(0.5f, rand.NextFloat(-0.2f, 0.2f), 0); TODO: Implement enemy specific sounds
			if (!IsBoss)
			{
				++CurrentGameStats.KillCounter;
			}
			else
			{
				++CurrentGameStats.BossKillCounter;
			}

			EntityManager.NotifyEnemyKilled(this);
		}
	}

	public void WasTouched()
	{
		IsExpired = true;
		audioService.PlayExplosionSfx();
	}
}
