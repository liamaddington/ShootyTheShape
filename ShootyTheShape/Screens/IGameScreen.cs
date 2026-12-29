using ShootyTheShape.Enums;

namespace ShootyTheShape.Screens;

/// <summary>
/// What the game shows and does during a <see cref="GameState"/>. Register one in the bootstrapper to use it.
/// </summary>
public interface IGameScreen
{
	GameState State { get; }

	/// <summary>Called when the game changes to this screen's state.</summary>
	void Enter();

	void Update();

	void Draw();
}
