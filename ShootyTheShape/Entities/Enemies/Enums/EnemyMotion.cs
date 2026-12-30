namespace ShootyTheShape.Entities.Enemies.Enums;

/// <summary>How an enemy is currently moving, which decides how it handles and looks.</summary>
public enum EnemyMotion
{
	/// <summary>Goes the way it faces and stops quickly.</summary>
	Flying,

	/// <summary>Keeps its momentum while turning to face its target.</summary>
	Drifting,

	/// <summary>Faces its target and glows to warn of a dash.</summary>
	WindingUp,

	/// <summary>Carries on at the same speed without being able to turn.</summary>
	Dashing
}
