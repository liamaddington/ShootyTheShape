using System;

namespace ShootyTheShape.Levels;

[Obsolete("The wave game mode has been replaced by the rogue-like mode. See IterationManager and SpaceFlightScreen.")]
public interface ILevel
{
	void Update();
	void DrawHud();
}
