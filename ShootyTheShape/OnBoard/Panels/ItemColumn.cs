using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Ui;

namespace ShootyTheShape.OnBoard.Panels;

/// <summary>
/// A list of items within an <see cref="ItemColumnsPanel"/>.
/// </summary>
internal sealed class ItemColumn
{
	private readonly Func<string> _getTitle;
	private readonly Func<IReadOnlyList<ItemRow>> _getRows;
	private readonly Action<int> _onRowClicked;

	public string Title => _getTitle();
	public IReadOnlyList<ItemRow> Rows => _getRows();

	public ItemColumn(Func<string> getTitle, Func<IReadOnlyList<ItemRow>> getRows, Action<int> onRowClicked)
	{
		_getTitle = getTitle;
		_getRows = getRows;
		_onRowClicked = onRowClicked;
	}

	/// <summary>Shows every space in a container with a limited capacity.</summary>
	public static ItemColumn ForSlots(ItemContainer container, Action<ItemInstance> onItemClicked)
	{
		return ForItems(
			() => $"{container.Name}  {container.Items.Count} / {container.Capacity}",
			() => Enumerable.Range(0, container.Capacity ?? container.Items.Count)
				.Select(i => new ItemRow(i < container.Items.Count ? container.Items[i] : null))
				.ToList(),
			onItemClicked);
	}

	/// <summary>Groups identical items into one row, for containers which can hold any amount of them.</summary>
	//TODO: Add scrolling once there are more kinds of decoration than fit in a column
	public static ItemColumn ForStacks(ItemContainer container, Action<ItemInstance> onItemClicked)
	{
		return ForItems(
			() => $"{container.Name}  {container.Items.Count}",
			() => container.Items
				.GroupBy(item => item.Definition)
				.Select(stack => new ItemRow(stack.First(), $"x{stack.Count()}"))
				.ToList(),
			onItemClicked);
	}

	public void Click(int row)
	{
		_onRowClicked(row);
	}

	private static ItemColumn ForItems(
		Func<string> getTitle,
		Func<IReadOnlyList<ItemRow>> getRows,
		Action<ItemInstance> onItemClicked)
	{
		return new ItemColumn(getTitle, getRows, row =>
		{
			ItemInstance item = getRows()[row].Item;

			if (item != null)
			{
				onItemClicked(item);
			}
		});
	}
}
