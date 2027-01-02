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

	/// <summary>Whether the player asked to go between the ship's interior and space this frame.</summary>
	bool SwitchViewPressed();

	/// <summary>Whether the player asked to use a repair kit this frame.</summary>
	bool RepairPressed();

	/// <summary>How many notches the player zoomed the view by this frame, where positive zooms in.</summary>
	float GetZoomInput();

	bool DebugSkipTimePressed();

	bool DebugSpawnLootPressed();

	bool AbilityOne();
	bool AbilityTwo();
	bool AbilityThree();
	bool AbilityFour();

	bool Ultimate();

	/// <summary>Whether the player asked to dash this frame, rather than holding the button.</summary>
	bool Dash();

	/// <summary>Whether the player is holding the button to drift.</summary>
	bool Drift();
}
