using System;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Enums;
using ShootyTheShape.GameModes;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Ship;
using ShootyTheShape.Ui;
using ShootyTheShape.Universe;
using ShootyTheShape.Universe.Sectors;

namespace ShootyTheShape.SpaceFlight;

internal sealed class FlightHud : IHud
{
	private const int MapRadius = 2;
	private const int MapCellWidth = 48;
	private const int MapCellHeight = 27;
	private const int Margin = 40;
	private const int DashBarWidth = 160;
	private const int DashBarHeight = 12;

	private readonly UiCanvas _canvas;
	private readonly IterationManager _iterationManager;
	private readonly SectorDirector _sectorDirector;
	private readonly ShipState _ship;
	private readonly CollapseClockView _clockView;

	public SpriteFont Font { get; set; }
	public float FontScale { get; set; } = UiCanvas.NormalText;
	public bool Visible { get; set; } = true;

	public FlightHud(
		UiCanvas canvas,
		IterationManager iterationManager,
		SectorDirector sectorDirector,
		ShipState ship,
		CollapseClockView clockView,
		IContentService contentService)
	{
		_canvas = canvas;
		_iterationManager = iterationManager;
		_sectorDirector = sectorDirector;
		_ship = ship;
		_clockView = clockView;
		Font = contentService.GetFont(FontStyles.Default);
	}

	public void Draw()
	{
		if (!Visible)
		{
			return;
		}

		_clockView.Draw(_iterationManager.Current);
		DrawSectorDetails();
		DrawShipDetails();
		DrawMap();

		string controls = GameRoot.DebugModeStats
			? "[Shift] Dash   [Space] Drift   [Tab] Board ship   Debug: [F9] Skip to collapse   [F10] Spawn loot"
			: "[Shift] Dash   [Space] Drift   [Tab] Board ship";
		_canvas.Text(controls, new Vector2(Margin, UiCanvas.ScreenSize.Y - 60), Color.Gray, UiCanvas.SmallText);
	}

	private void DrawSectorDetails()
	{
		Sector sector = _sectorDirector.CurrentSector;

		if (sector == null)
		{
			return;
		}

		_canvas.Text(sector.Name, new Vector2(Margin, 30), Color.White, UiCanvas.LargeText);
		_canvas.Text(
			$"Sector {sector.Coordinate.X}, {sector.Coordinate.Y}   Danger {sector.DangerLevel}",
			new Vector2(Margin, 82), Color.LightGray, FontScale);
		_canvas.Text(DescribeThreat(sector), new Vector2(Margin, 116), sector.IsCleared ? Color.LimeGreen : Color.Orange, FontScale);
	}

	private static string DescribeThreat(Sector sector)
	{
		if (sector.IsCleared)
		{
			return "Safe";
		}

		return sector.IsBossAlive
			? $"Boss + {sector.RemainingEnemies} hostiles"
			: $"{sector.RemainingEnemies} hostiles";
	}

	private void DrawShipDetails()
	{
		float right = UiCanvas.ScreenSize.X - Margin;
		int remainingLives = Math.Max(CurrentGameStats.RemainingLives, 0);

		_canvas.RightAlignedText($"Lives: {remainingLives}", new Vector2(right, 30), Color.White, FontScale);
		_canvas.RightAlignedText(
			$"Cargo: {_ship.Cargo.Items.Count} / {_ship.Cargo.Capacity}",
			new Vector2(right, 64), _ship.Cargo.IsFull ? Color.Orange : Color.White, FontScale);
		DrawDashCharge((int)right);
	}

	private void DrawDashCharge(int right)
	{
		float charge = PlayerShip.Instance.DashCharge;
		var bar = new Rectangle(right - DashBarWidth, 108, DashBarWidth, DashBarHeight);

		_canvas.RightAlignedText("Dash:", new Vector2(bar.Left - 12, 98), Color.White, FontScale);
		_canvas.Fill(bar, Color.White * .15f);
		_canvas.Fill(
			new Rectangle(bar.X, bar.Y, (int)(bar.Width * charge), bar.Height),
			charge >= 1 ? Color.CornflowerBlue : Color.Gray);
	}

	private void DrawMap()
	{
		if (_sectorDirector.CurrentSector == null)
		{
			return;
		}

		SectorCoordinate centre = _sectorDirector.CurrentSector.Coordinate;
		int mapSize = MapRadius * 2 + 1;
		var origin = new Point(
			UiCanvas.ScreenSize.X - Margin - mapSize * MapCellWidth,
			UiCanvas.ScreenSize.Y - Margin - mapSize * MapCellHeight);

		for (int x = 0; x < mapSize; x++)
		{
			for (int y = 0; y < mapSize; y++)
			{
				var coordinate = new SectorCoordinate(centre.X + x - MapRadius, centre.Y + y - MapRadius);
				var cell = new Rectangle(
					origin.X + x * MapCellWidth,
					origin.Y + y * MapCellHeight,
					MapCellWidth - 2,
					MapCellHeight - 2);

				_canvas.Fill(cell, GetMapColor(coordinate));

				if (coordinate == centre)
				{
					_canvas.Outline(cell, Color.White);
				}
			}
		}
	}

	private Color GetMapColor(SectorCoordinate coordinate)
	{
		SectorMap sectors = _iterationManager.Current.Sectors;

		if (!sectors.IsDiscovered(coordinate))
		{
			return Color.White * .08f;
		}

		Sector sector = sectors.GetSector(coordinate);

		if (sector.Type == SectorType.Home)
		{
			return Color.CornflowerBlue * .8f;
		}

		if (sector.IsCleared)
		{
			return Color.SeaGreen * .8f;
		}

		return (sector.IsBossAlive ? Color.Red : Color.DarkOrange) * .8f;
	}
}
