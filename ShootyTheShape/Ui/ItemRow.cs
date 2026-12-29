using ShootyTheShape.Items;

namespace ShootyTheShape.Ui;

/// <summary>
/// A line in an <see cref="ItemListView"/>. An empty row has no item.
/// </summary>
internal readonly record struct ItemRow(ItemInstance Item, string Label = null);
