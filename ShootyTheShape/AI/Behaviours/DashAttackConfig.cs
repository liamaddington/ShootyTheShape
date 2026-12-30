namespace ShootyTheShape.AI.Behaviours;

/// <summary>The speed and timings, in frames, of a <see cref="DashAttack"/>.</summary>
internal sealed record DashAttackConfig
{
	public float DashSpeed { get; init; } = 18;
	public int WindUpFrames { get; init; } = 35;
	public int DashFrames { get; init; } = 16;

	/// <summary>How long the enemy drifts out of control after a dash.</summary>
	public int DriftFrames { get; init; } = 45;

	/// <summary>How long the enemy flies normally before it can dash again.</summary>
	public int CooldownFrames { get; init; } = 90;

	/// <summary>The cooldown before the first dash. Vary it to stop groups from dashing in unison.</summary>
	public int InitialCooldownFrames { get; init; }
}
