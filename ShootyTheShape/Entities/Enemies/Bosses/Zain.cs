using ShootyTheShape.AI.Behaviours;
using ShootyTheShape.AI.Movement.MovementsTypes;
using ShootyTheShape.AI.Targeting.TargetingTypes;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Entities.Enemies.Bosses;

internal class Zain : Enemy
{
	public Zain(Vector2 position, IContentService contentService, IAudioService audioService, IRenderService renderService)
		: base(position, contentService, audioService, renderService)
	{
		base.Name = EnemyName.Zain;
		texture = contentService.GetEnemyTexture(Name);
		HitPoints = 100;
		ContactDamage = 50;
		IsBoss = true;
		Radius = texture.Width / 2f;

		Behaviours.Add(
			new DashAttack(
				enemy: this,
				approach: new DriftFlying(this, topSpeed: 2.5f),
				targeting: new TargetEntity(this, targetRange: 900),
				config: new DashAttackConfig
				{
					DashSpeed = 14,
					WindUpFrames = 70,
					DashFrames = 40,
					DriftFrames = 60,
					CooldownFrames = 150,
					InitialCooldownFrames = 60
				}));

		EntityManager.Add(this);
	}
}
