using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Enums;
using ShootyTheShape.GameModes;
using ShootyTheShape.Items.Enums;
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

	private static readonly Rectangle DashBar = new Rectangle(1580, 104, 300, 12);

	private readonly UiCanvas _canvas;
	private readonly IterationManager _iterationManager;
	private readonly SectorDirector _sectorDirector;
	private readonly ShipState _ship;
	private readonly CollapseClockView _clockView;
	private readonly ShipDefencesView _defencesView;
	private readonly RadarView _radarView;

	public SpriteFont Font { get; set; }
	public float FontScale { get; set; } = UiCanvas.NormalText;
	public bool Visible { get; set; } = true;

	public FlightHud(
		UiCanvas canvas,
		IterationManager iterationManager,
		SectorDirector sectorDirector,
		ShipState ship,
		CollapseClockView clockView,
		ShipDefencesView defencesView,
		RadarView radarView,
		IContentService contentService)
	{
		_canvas = canvas;
		_iterationManager = iterationManager;
		_sectorDirector = sectorDirector;
		_ship = ship;
		_clockView = clockView;
		_defencesView = defencesView;
		_radarView = radarView;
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
		_radarView.Draw();

		string controls = GameRoot.DebugModeStats
			? "[Shift] Dash   [Space] Drift   [Scroll] Zoom   [Tab] Board ship   Debug: [F9] Skip to collapse   [F10] Spawn loot"
			: "[Shift] Dash   [Space] Drift   [Scroll] Zoom   [Tab] Board ship";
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
		float dashCharge = PlayerShip.Instance.DashCharge;

		_defencesView.Draw();
		_canvas.Bar("Dash", DashBar, dashCharge, dashCharge >= 1 ? Color.CornflowerBlue : Color.Gray);
		_canvas.RightAlignedText(
			$"Cargo: {_ship.Cargo.Items.Count} / {_ship.Cargo.Capacity}",
			new Vector2(right, 130), _ship.Cargo.IsFull ? Color.Orange : Color.White, FontScale);

		int repairKits = _ship.Cargo.Items.Count(item => item.Definition.Category == ItemCategory.Repair);

		if (repairKits > 0)
		{
			_canvas.RightAlignedText($"[R] Repair kits: {repairKits}", new Vector2(right, 164), Color.LightGreen, FontScale);
		}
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
