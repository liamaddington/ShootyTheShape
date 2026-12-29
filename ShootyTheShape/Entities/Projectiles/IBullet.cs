using ShootyTheShape.AI.Behaviours;

namespace ShootyTheShape.Entities.Projectiles;

internal interface IBullet
{
	float Damage { get; set; }

	void Update();
	void AddBehaviour(Behaviour behaviour);
}
