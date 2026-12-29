using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// Shows columns of clickable items side by side, with details about the one being hovered.
/// </summary>
internal abstract class ItemColumnsPanel : IShipPanel
{
	private const int Padding = 40;
	private const int Top = 130;
	private const int Height = 830;
	private const int MaximumColumnWidth = 640;
	private const int MaximumWidth = 1720;

	private readonly UiCanvas _canvas;
	private readonly IInputService _inputService;
	private readonly string _hint;
	private readonly Rectangle _bounds;
	private readonly List<(ItemColumn Column, ItemListView View)> _columns;

	protected ItemColumnsPanel(UiCanvas canvas, IInputService inputService, string hint, params ItemColumn[] columns)
	{
		_canvas = canvas;
		_inputService = inputService;
		_hint = hint;

		int columnWidth = Math.Min(MaximumColumnWidth, (MaximumWidth - Padding) / columns.Length - Padding);
		int width = Padding + columns.Length * (columnWidth + Padding);
		_bounds = new Rectangle((UiCanvas.ScreenSize.X - width) / 2, Top, width, Height);

		_columns = columns
			.Select((column, i) => (column, new ItemListView(canvas, new Rectangle(
				_bounds.Left + Padding + i * (columnWidth + Padding),
				_bounds.Top + Padding,
				columnWidth,
				_bounds.Height - Padding * 2))))
			.ToList();
	}

	public void Update()
	{
		if (!_inputService.PrimaryFirePressed())
		{
			return;
		}

		foreach ((ItemColumn column, ItemListView view) in _columns)
		{
			int row = view.GetRowAt(_inputService.MousePosition, column.Rows.Count);

			if (row >= 0)
			{
				column.Click(row);
				return;
			}
		}
	}

	public void Draw()
	{
		_canvas.Fill(UiCanvas.ScreenBounds, Color.Black * .5f);
		_canvas.Fill(_bounds, new Color(18, 22, 34));
		_canvas.Outline(_bounds, Color.SlateGray, 3);

		ItemInstance hoveredItem = null;

		foreach ((ItemColumn column, ItemListView view) in _columns)
		{
			IReadOnlyList<ItemRow> rows = column.Rows;
			int hoveredRow = view.GetRowAt(_inputService.MousePosition, rows.Count);
			view.Draw(column.Title, rows, hoveredRow);

			if (hoveredRow >= 0)
			{
				hoveredItem = rows[hoveredRow].Item;
			}
		}

		DrawFooter(hoveredItem);
	}

	private void DrawFooter(ItemInstance item)
	{
		var position = new Vector2(_bounds.Left + Padding, _bounds.Bottom - 150);

		if (item != null)
		{
			ItemDefinition definition = item.Definition;
			string effects = string.Join(", ", definition.Modifiers.Select(modifier => modifier.Describe()));
			string details = definition.CanPersist ? $"{definition.Rarity}  {effects}" : $"{definition.Rarity}  {effects}  Cannot be stored in the vault";

			_canvas.Text(definition.Description, position, Color.White);
			_canvas.Text(details, position + new Vector2(0, 38), definition.Rarity.ToColor(), UiCanvas.SmallText);
		}

		_canvas.Text($"{_hint}   [E] Close", new Vector2(position.X, _bounds.Bottom - 55), Color.Gray, UiCanvas.SmallText);
	}
}
