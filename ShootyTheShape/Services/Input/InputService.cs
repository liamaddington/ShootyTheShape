using System;
using Microsoft.Xna.Framework.Input;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Services.Input;

public class InputService : GameComponent, IInputService
{
	//What the mouse reports for a single notch of its wheel
	private const float ScrollWheelNotch = 120;

	private KeyboardState keyboardState, lastKeyboardState;
	private MouseState mouseState, lastMouseState;
	private GamePadState gamepadState, lastGamepadState;

	public Vector2 MousePosition { get { return new Vector2(mouseState.X, mouseState.Y); } }

	private Keys exitGameKey;
	private Buttons exitGameButton;

	////Bindings
	//private Keys primaryFireButton; //TODO: Need to find a way to be able to rebind mouse buttons
	//private Buttons secondaryFireMouseButton;

	private KeyState abilityOneButtonState;
	private KeyState abilityTwoButtonState;
	private KeyState abilityThreeButtonState;
	private KeyState abilityFourButtonState;

	private KeyState ultimateButtonState;

	private KeyState dashButtonState;
	private IRenderService _renderService { get; }

	public InputService(Game game, IRenderService renderService) : base(game)
	{
		_renderService = renderService;
		this.exitGameKey = Keys.Escape;
		this.exitGameButton = Buttons.Start;

		this.abilityOneButtonState = keyboardState[Keys.NumPad1];
		this.abilityTwoButtonState = keyboardState[Keys.NumPad2];
		this.abilityThreeButtonState = keyboardState[Keys.NumPad3];
		this.abilityFourButtonState = keyboardState[Keys.NumPad4];

		this.ultimateButtonState = keyboardState[Keys.F];

		this.dashButtonState = keyboardState[Keys.LeftShift];

		game.Components.Add(this);
	}

	public void Update()
	{
		UpdateLastInputStates();
		GetInputStates();
	}

	private void UpdateLastInputStates()
	{
		lastKeyboardState = keyboardState;
		lastMouseState = mouseState;
		lastGamepadState = gamepadState;
	}

	public void GetInputStates()
	{
		keyboardState = Keyboard.GetState();
		mouseState = Mouse.GetState();
		gamepadState = GamePad.GetState(PlayerIndex.One);
	}

	private bool IsRightThumbstickActive()
	{
		return gamepadState.ThumbSticks.Right.X > 0 ||
			gamepadState.ThumbSticks.Right.X < 0 ||
			gamepadState.ThumbSticks.Right.Y > 0 ||
			gamepadState.ThumbSticks.Right.Y < 0;
	}

	public bool WasGamepadButtonPressed(Buttons button)
	{
		return lastGamepadState.IsButtonUp(button) && gamepadState.IsButtonDown(button);
	}

	public float GetThrottleInput()
	{
		float throttleInput = gamepadState.ThumbSticks.Left.Y;

		if (keyboardState.IsKeyDown(Keys.W))
		{
			throttleInput += 1;
		}

		if (keyboardState.IsKeyDown(Keys.S))
		{
			throttleInput -= 1;
		}

		return MathHelper.Clamp(throttleInput, -1, 1);
	}

	public float GetSteeringInput()
	{
		float steeringInput = gamepadState.ThumbSticks.Left.X;

		if (keyboardState.IsKeyDown(Keys.A))
		{
			steeringInput -= 1;
		}

		if (keyboardState.IsKeyDown(Keys.D))
		{
			steeringInput += 1;
		}

		return MathHelper.Clamp(steeringInput, -1, 1);
	}

	public bool ExitGame()
	{
		return keyboardState.IsKeyDown(exitGameKey) || gamepadState.IsButtonDown(exitGameButton);
	}

	public Vector2 GetAimDirection()
	{
		Vector2 mouseWorldPosition = _renderService.ScreenToWorld(MousePosition.PositionalOffset());
		Vector2 direction = mouseWorldPosition - PlayerShip.Instance.Position;

		if (direction == Vector2.Zero)
		{
			return Vector2.Zero;
		}
		else
		{
			return Vector2.Normalize(direction);
		}
	}

	public bool PrimaryFire()
	{
		if (mouseState.LeftButton == ButtonState.Pressed)
		{
			return true;
		}
		return IsRightThumbstickActive();
	}

	public bool SecondaryFire()
	{
		if (mouseState.RightButton == ButtonState.Pressed)
		{
			return true;
		}
		return IsRightThumbstickActive();
	}

	public bool PrimaryFirePressed()
	{
		return mouseState.LeftButton == ButtonState.Pressed && lastMouseState.LeftButton == ButtonState.Released;
	}

	public bool SecondaryFirePressed()
	{
		return mouseState.RightButton == ButtonState.Pressed && lastMouseState.RightButton == ButtonState.Released;
	}

	public bool InteractPressed()
	{
		return WasKeyPressed(Keys.E) || WasGamepadButtonPressed(Buttons.A);
	}

	public bool SwitchViewPressed()
	{
		return WasKeyPressed(Keys.Tab) || WasGamepadButtonPressed(Buttons.Y);
	}

	public bool RepairPressed()
	{
		return WasKeyPressed(Keys.R) || WasGamepadButtonPressed(Buttons.X);
	}

	public float GetZoomInput()
	{
		float zoomInput = (mouseState.ScrollWheelValue - lastMouseState.ScrollWheelValue) / ScrollWheelNotch;

		if (WasGamepadButtonPressed(Buttons.DPadUp))
		{
			zoomInput += 1;
		}

		if (WasGamepadButtonPressed(Buttons.DPadDown))
		{
			zoomInput -= 1;
		}

		return zoomInput;
	}

	public bool DebugSkipTimePressed()
	{
		return WasKeyPressed(Keys.F9);
	}

	public bool DebugSpawnLootPressed()
	{
		return WasKeyPressed(Keys.F10);
	}

	private bool WasKeyPressed(Keys key)
	{
		return keyboardState.IsKeyDown(key) && lastKeyboardState.IsKeyUp(key);
	}

	public bool AbilityOne()
	{
		throw new NotImplementedException();
	}

	public bool AbilityTwo()
	{
		throw new NotImplementedException();
	}

	public bool AbilityThree()
	{
		throw new NotImplementedException();
	}

	public bool AbilityFour()
	{
		throw new NotImplementedException();
	}

	public bool Ultimate()
	{
		throw new NotImplementedException();
	}

	public bool Dash()
	{
		return WasKeyPressed(Keys.LeftShift) || WasKeyPressed(Keys.RightShift) || WasGamepadButtonPressed(Buttons.RightShoulder);
	}

	public bool Drift()
	{
		return keyboardState.IsKeyDown(Keys.Space) || gamepadState.IsButtonDown(Buttons.LeftShoulder);
	}
}
