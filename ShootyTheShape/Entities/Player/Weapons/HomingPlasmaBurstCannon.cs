using ShootyTheShape.AI.Behaviours;
using ShootyTheShape.AI.Movement.MovementsTypes;
using ShootyTheShape.AI.Targeting.TargetingTypes;
using ShootyTheShape.Entities.Enums;
using ShootyTheShape.Entities.Player.Weapons.Enums;
using ShootyTheShape.Entities.Projectiles;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Entities.Player.Weapons;

internal class HomingPlasmaBurstCannon : Weapon
{
	public override WeaponName Name => WeaponName.HomingPlasmaBurstCannon;

	internal override float BaseDamage { get; set; } = 1f;
	internal override float BaseFireRate { get; set; } = 10;
	internal override float BaseShotVelocity { get; set; } = 1f;
	internal override float BaseAccuracy { get; set; } = .2F;
	internal override float BulletRadius { get; set; } = 8f;

	public HomingPlasmaBurstCannon(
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
		var aimAngle = inputService.GetAimDirection().ToAngle();

		if (ShotCooldown >= CurrentCooldown)
		{
			var positionOffset = new Vector2(1, 1);

			var bullet = new Bullet(entityWithWeaponEquipped.Position + positionOffset, contentService, audioService, renderService)
			{
				Damage = CurrentDamage
			};

			bullet.AddBehaviour(
				new FollowEntity(
					entity: bullet,
					movementType: new SmoothFlying(bullet, CurrentShotVelocity),
					targeting: new ClosestEntity(bullet, new() { EntityTypes.Enemy })
				));

			base.ActiveBullets.Add(bullet.Id, bullet);

			audioService.PlayShotSfx();

			ShotCooldown = 0;
		}
	}
}
