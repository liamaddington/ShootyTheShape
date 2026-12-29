namespace ShootyTheShape.Services.Input;

public interface IInputService
{
	void Update();

	Vector2 MousePosition { get; }

	float GetThrottleInput();

	float GetSteeringInput();

	Vector2 GetAimDirection();

	bool ExitGame();

	bool PrimaryFire();

	bool SecondaryFire();

	/// <summary>Whether primary fire was pressed this frame, rather than being held.</summary>
	bool PrimaryFirePressed();

	/// <summary>Whether secondary fire was pressed this frame, rather than being held.</summary>
	bool SecondaryFirePressed();

	bool InteractPressed();

	bool BoardShipPressed();

	bool DebugSkipTimePressed();

	bool DebugSpawnLootPressed();

	bool AbilityOne();
	bool AbilityTwo();
	bool AbilityThree();
	bool AbilityFour();

	bool Ultimate();

	bool Dash();
}
