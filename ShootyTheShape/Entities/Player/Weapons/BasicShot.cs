using System;
using ShootyTheShape.Entities.Player.Weapons.Enums;
using ShootyTheShape.Entities.Projectiles;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Entities.Player.Weapons;

/// <summary>
/// Fires straight ahead from the front of the ship, wherever the player is aiming.
/// </summary>
internal class BasicShot : Weapon
{
	private const float MuzzleDistance = 40;

	public override WeaponName Name => WeaponName.BasicShot;

	internal override float BaseDamage { get; set; } = 1f;
	internal override float BaseFireRate { get; set; } = 10;
	internal override float BaseShotVelocity { get; set; } = 14f;
	internal override float BaseAccuracy { get; set; } = .2F;
	internal override float BulletRadius { get; set; } = 8f;

	public BasicShot(
		Entity entityWithWeaponEquipped,
		IContentService contentService,
		IAudioService audioService,
		IRenderService renderService,
		IInputService inputService,
		IShipStats shipStats,
		float damageMultiplier,
		float fireRateMultiplier,
		float shotSpeedMultiplier,
		float accuracyMultiplier)
		: base(
			  entityWithWeaponEquipped,
			  contentService,
			  audioService,
			  renderService,
			  inputService,
			  shipStats,
			  damageMultiplier,
			  fireRateMultiplier,
			  shotSpeedMultiplier,
			  accuracyMultiplier)
	{
		BaseFireRate *= fireRateMultiplier;
	}

	public override void Fire()
	{
		if (ShotCooldown >= CurrentCooldown)
		{
			Vector2 forward = entityWithWeaponEquipped.Orientation.ToDirection();

			//Includes the ship's own forward movement, otherwise flying fast would let it catch up with its bullets.
			//Sideways and backwards movement is left out so that drifting doesn't bend or slow the shot
			float shipForwardSpeed = Math.Max(Vector2.Dot(entityWithWeaponEquipped.Velocity, forward), 0);

			var bullet = new Bullet(entityWithWeaponEquipped.Position + forward * MuzzleDistance, contentService, audioService, renderService)
			{
				Damage = CurrentDamage,
				Orientation = entityWithWeaponEquipped.Orientation,
				Velocity = forward * (CurrentShotVelocity + shipForwardSpeed)
			};

			ActiveBullets.Add(bullet.Id, bullet);

			audioService.PlayShotSfx();

			ShotCooldown = 0;
		}
	}
}
