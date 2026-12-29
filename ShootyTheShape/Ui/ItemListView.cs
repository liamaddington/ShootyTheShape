using System.Collections.Generic;
using ShootyTheShape.Items;

namespace ShootyTheShape.Ui;

/// <summary>
/// A titled column of items.
/// </summary>
internal sealed class ItemListView
{
	private const int HeaderHeight = 56;
	private const int RowHeight = 42;
	private const int RowSpacing = 4;

	private readonly UiCanvas _canvas;
	private readonly Rectangle _bounds;

	public ItemListView(UiCanvas canvas, Rectangle bounds)
	{
		_canvas = canvas;
		_bounds = bounds;
	}

	/// <returns>The index of the row under a point, or -1 when there is not one.</returns>
	public int GetRowAt(Vector2 position, int rowCount)
	{
		for (int i = 0; i < rowCount; i++)
		{
			if (GetRowBounds(i).Contains(position))
			{
				return i;
			}
		}

		return -1;
	}

	public void Draw(string title, IReadOnlyList<ItemRow> rows, int hoveredRow)
	{
		_canvas.Text(title, _bounds.Location.ToVector2(), Color.White, .65f);

		for (int i = 0; i < rows.Count; i++)
		{
			DrawRow(rows[i], GetRowBounds(i), i == hoveredRow);
		}
	}

	private void DrawRow(ItemRow row, Rectangle bounds, bool isHovered)
	{
		_canvas.Fill(bounds, Color.White * (isHovered && row.Item != null ? .2f : .06f));

		ItemInstance item = row.Item;
		var textPosition = new Vector2(bounds.Left + 48, bounds.Top + 8);

		if (item == null)
		{
			_canvas.Text(row.Label ?? "- empty -", textPosition, Color.Gray, UiCanvas.SmallText);
			return;
		}

		ItemDefinition definition = item.Definition;
		_canvas.Shape(definition.Shape, new Vector2(bounds.Left + 24, bounds.Center.Y), 26, definition.Tint);
		_canvas.Text(definition.Name, textPosition, definition.Rarity.ToColor(), UiCanvas.SmallText);

		if (row.Label != null)
		{
			_canvas.RightAlignedText(row.Label, new Vector2(bounds.Right - 12, textPosition.Y), Color.Gray, UiCanvas.SmallText);
		}
	}

	private Rectangle GetRowBounds(int index)
	{
		return new Rectangle(
			_bounds.Left,
			_bounds.Top + HeaderHeight + index * (RowHeight + RowSpacing),
			_bounds.Width,
			RowHeight);
	}
}
