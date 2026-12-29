using ShootyTheShape.AI.Behaviours;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Entities.Enemies.Generic;

internal class Seeker : Enemy
{
	public EnemyName EnemyName = EnemyName.Seeker;

	public Seeker(Vector2 position, IContentService contentService, IAudioService audioService, IRenderService renderService)
		: base(position, contentService, audioService, renderService)
	{
		base.texture = contentService.GetEnemyTexture(EnemyName);
		base.HitPoints = 1;
		base.Radius = base.texture.Width / 2f;

		var followPlayerBehaviour = new FollowEntity(entity: this, acceleration: .7f);

		this.AddBehaviour(followPlayerBehaviour);

		base.Name = EnemyName;

		EntityManager.Add(this);
	}
}
