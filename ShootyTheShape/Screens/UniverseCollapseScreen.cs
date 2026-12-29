using System;
using ShootyTheShape.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;
using ShootyTheShape.Universe;

namespace ShootyTheShape.Screens;

/// <summary>
/// The end of one iteration, showing what made it into the next.
/// </summary>
internal sealed class UniverseCollapseScreen : IGameScreen
{
	private static readonly TimeSpan ImplosionDuration = TimeSpan.FromSeconds(2.5);

	private readonly IterationManager _iterationManager;
	private readonly ShipState _ship;
	private readonly IInputService _inputService;
	private readonly UiCanvas _canvas;

	private TimeSpan elapsed;

	private bool HasImploded => elapsed >= ImplosionDuration;

	public GameState State => GameState.UniverseCollapse;

	public UniverseCollapseScreen(
		IterationManager iterationManager,
		ShipState ship,
		IInputService inputService,
		UiCanvas canvas)
	{
		_iterationManager = iterationManager;
		_ship = ship;
		_inputService = inputService;
		_canvas = canvas;
	}

	public void Enter()
	{
		elapsed = TimeSpan.Zero;
	}

	public void Update()
	{
		elapsed += GameRoot.GameTime.ElapsedGameTime;

		if (HasImploded && _inputService.InteractPressed())
		{
			_iterationManager.BeginNextIteration();
		}
	}

	public void Draw()
	{
		_canvas.Fill(UiCanvas.ScreenBounds, Color.Black);

		if (HasImploded)
		{
			DrawSummary();
		}
		else
		{
			DrawImplosion();
		}
	}

	private void DrawImplosion()
	{
		float remaining = 1 - (float)(elapsed / ImplosionDuration);
		Vector2 centre = UiCanvas.ScreenSize.ToVector2() / 2;

		_canvas.Shape(PlaceholderShape.Circle, centre, 2600 * remaining * remaining, Color.OrangeRed);
		_canvas.Shape(PlaceholderShape.Circle, centre, 2000 * remaining * remaining, Color.LightYellow);
	}

	private void DrawSummary()
	{
		float centre = UiCanvas.ScreenSize.X / 2f;
		string cause = _iterationManager.LastCollapseReason switch
		{
			CollapseReason.ShipDestroyed => "Your ship was lost. Without it, this universe has no future.",
			_ => "Heat death. Every star went out at once."
		};

		_canvas.CentredText($"Iteration {_iterationManager.Current.Number} has ended", new Vector2(centre, 260), Color.White, UiCanvas.TitleText);
		_canvas.CentredText(cause, new Vector2(centre, 350), Color.LightGray);
		_canvas.CentredText("Preserved in the Continuum Vault", new Vector2(centre, 460), Color.Gold);

		if (_ship.Vault.Items.Count == 0)
		{
			_canvas.CentredText("Nothing", new Vector2(centre, 510), Color.Gray);
		}

		for (int i = 0; i < _ship.Vault.Items.Count; i++)
		{
			ItemDefinition definition = _ship.Vault.Items[i].Definition;
			_canvas.CentredText(definition.Name, new Vector2(centre, 510 + i * 40), definition.Rarity.ToColor());
		}

		_canvas.CentredText("[E] Wake up again", new Vector2(centre, 860), Color.White);
	}
}
