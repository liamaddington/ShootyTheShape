using System;
using NSubstitute;
using ShootyTheShape.Enums;
using ShootyTheShape.Managers;
using ShootyTheShape.Runtime;
using ShootyTheShape.Screens;
using ShootyTheShape.Services.Rendering;
using Xunit;

namespace ShootyTheShape.Tests.Managers;

public class ScreenStateManagerTests
{
	private static readonly TimeSpan Frame = TimeSpan.FromSeconds(.1);

	private GameSession _session { get; } = new();
	private IRenderService _renderService { get; } = Substitute.For<IRenderService>();
	private IGameScreen _onBoard { get; } = CreateScreen(GameState.OnBoard);
	private IGameScreen _space { get; } = CreateScreen(GameState.SpaceFlight);
	private IGameScreen _collapse { get; } = CreateScreen(GameState.UniverseCollapse);
	private ScreenStateManager _manager { get; }

	public ScreenStateManagerTests()
	{
		_manager = new ScreenStateManager(
			_session, _renderService, new BoardingTransition(), new[] { _onBoard, _space, _collapse });
		_manager.Update(Frame);
	}

	[Theory]
	[InlineData(GameState.OnBoard, GameState.SpaceFlight)]
	[InlineData(GameState.SpaceFlight, GameState.OnBoard)]
	public void NothingUpdatesUntilTheTransitionHasFinished(GameState from, GameState to)
	{
		IGameScreen origin = from == GameState.OnBoard ? _onBoard : _space;
		IGameScreen destination = to == GameState.OnBoard ? _onBoard : _space;
		_session.CurrentGameState = from;
		RunFrames(20);
		origin.ClearReceivedCalls();
		destination.ClearReceivedCalls();

		_session.CurrentGameState = to;
		RunFrames(3);
		origin.Received(3).Draw();
		destination.DidNotReceive().Enter();

		RunFrames(4);
		destination.Received(1).Enter();
		origin.DidNotReceive().Update();
		destination.DidNotReceive().Update();

		RunFrames(5);
		destination.Received(1).Enter();
		destination.Received().Update();
		Assert.Equal(1, _renderService.ScreenZoom);
	}

	[Fact]
	public void SlowFramesDoNotRestartTheTransition()
	{
		_session.CurrentGameState = GameState.SpaceFlight;

		for (int i = 0; i < 6; i++)
		{
			_manager.Update(TimeSpan.FromSeconds(5));
		}

		_space.Received(1).Enter();
		_space.Received().Update();
	}

	[Fact]
	public void TheUniverseCollapsesWithoutABoardingTransition()
	{
		_session.CurrentGameState = GameState.UniverseCollapse;

		_manager.Update(Frame);

		_collapse.Received(1).Enter();
		_collapse.Received(1).Update();
	}

	private void RunFrames(int count)
	{
		for (int i = 0; i < count; i++)
		{
			_manager.Update(Frame);
		}
	}

	private static IGameScreen CreateScreen(GameState state)
	{
		var screen = Substitute.For<IGameScreen>();
		screen.State.Returns(state);
		return screen;
	}
}
