using System;
using System.Collections.Generic;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;

namespace ShootyTheShape.Ship.Decor;

/// <summary>
/// The decorations placed on the ship's floor, one per tile.
/// </summary>
public sealed class DecorLayout
{
	private readonly Dictionary<Point, ItemInstance> _placements = new();
	private readonly Predicate<Point> _isTileAvailable;

	public IReadOnlyDictionary<Point, ItemInstance> Placements => _placements;

	public DecorLayout(Predicate<Point> isTileAvailable)
	{
		_isTileAvailable = isTileAvailable;
	}

	public bool CanPlaceAt(Point tile)
	{
		return _isTileAvailable(tile) && !_placements.ContainsKey(tile);
	}

	public bool TryPlace(Point tile, ItemInstance item)
	{
		if (item.Definition.Category != ItemCategory.Decoration || !CanPlaceAt(tile))
		{
			return false;
		}

		_placements.Add(tile, item);
		return true;
	}

	public bool Remove(Point tile)
	{
		return _placements.Remove(tile);
	}

	public void Clear()
	{
		_placements.Clear();
	}
}
