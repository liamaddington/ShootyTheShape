using ShootyTheShape.Enums;
using ShootyTheShape.Menus.MainMenu;

namespace ShootyTheShape.Screens;

internal sealed class MainMenuScreen : IGameScreen
{
	private readonly MainMenu _mainMenu;

	public GameState State => GameState.MainMenu;

	public MainMenuScreen(MainMenu mainMenu)
	{
		_mainMenu = mainMenu;
	}

	public void Enter()
	{
	}

	public void Update()
	{
		_mainMenu.Update();
	}

	public void Draw()
	{
		_mainMenu.Draw();
	}
}
