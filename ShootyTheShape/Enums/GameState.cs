using System;

namespace ShootyTheShape.Enums;

public enum GameState
{
	[Obsolete("The wave game mode has been replaced by SpaceFlight and OnBoard.")]
	Playing,
	Paused,
	MainMenu,
	SpaceFlight,
	OnBoard,
	UniverseCollapse
}
