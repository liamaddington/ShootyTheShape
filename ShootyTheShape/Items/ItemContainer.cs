using System;
using System.Collections.Generic;

namespace ShootyTheShape.Items;

/// <summary>
/// Item storage which can optionally limit how much, and what, it accepts.
/// </summary>
public sealed class ItemContainer
{
	private readonly List<ItemInstance> _items = new();
	private readonly Predicate<ItemInstance> _acceptsItem;

	public string Name { get; }

	/// <summary>The most items which fit, or null when there is no limit.</summary>
	public int? Capacity { get; }

	public IReadOnlyList<ItemInstance> Items => _items;
	public bool IsFull => _items.Count >= Capacity;

	public ItemContainer(string name, int? capacity, Predicate<ItemInstance> acceptsItem = null)
	{
		Name = name;
		Capacity = capacity;
		_acceptsItem = acceptsItem ?? (_ => true);
	}

	public bool Accepts(ItemInstance item)
	{
		return _acceptsItem(item);
	}

	public bool TryAdd(ItemInstance item)
	{
		if (IsFull || !Accepts(item) || _items.Contains(item))
		{
			return false;
		}

		_items.Add(item);
		return true;
	}

	public bool Remove(ItemInstance item)
	{
		return _items.Remove(item);
	}

	public bool TryMoveTo(ItemContainer destination, ItemInstance item)
	{
		if (!_items.Contains(item) || !destination.TryAdd(item))
		{
			return false;
		}

		_items.Remove(item);
		return true;
	}

	public void Clear()
	{
		_items.Clear();
	}
}
