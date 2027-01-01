using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// The body of the ship: a core which never changes, with a part attached to each side.
/// </summary>
public sealed class ShipHull : IStatModifierSource
{
	/// <summary>The width and height of the core in bricks.</summary>
	public const int CoreSize = 6;

	/// <summary>The width and height of the space a ship can take up, with the core in the middle.</summary>
	public const int MaximumSize = CoreSize + ShipPart.MaximumReach * 2;

	/// <summary>Raised whenever a different part gets attached.</summary>
	public event Action Changed;

	public IReadOnlyList<HullBrick> Core { get; } = ShipPart.CreateBricks(
		new[]
		{
			"######",
			"#====#",
			"#=**=#",
			"#=**=#",
			"#====#",
			"######"
		},
		new Color(96, 104, 120));

	public IReadOnlyList<HullSlot> Slots { get; } = new[]
	{
		new HullSlot("Cockpit", HullSide.Front, HullSegment.Cockpit),
		new HullSlot("Port Wing", HullSide.Port, HullSegment.Wing),
		new HullSlot("Starboard Wing", HullSide.Starboard, HullSegment.Wing),
		new HullSlot("Engine Bay", HullSide.Rear, HullSegment.EngineBay)
	};

	public IEnumerable<HullBrick> Bricks => Core.Concat(Slots.SelectMany(slot => slot.Bricks));

	public IEnumerable<StatModifier> Modifiers => Slots
		.Where(slot => !slot.IsStandard)
		.SelectMany(slot => slot.Item.Definition.Modifiers.Concat(
			slot.Item.Blocks.Where(block => block.IsPowered).Select(block => block.Modifier)));

	/// <summary>How many stat blocks the core can power in all of a segment's slots together.</summary>
	public int GetCapacity(HullSegment segment)
	{
		return segment switch
		{
			HullSegment.Cockpit => 8,
			HullSegment.Wing => 12,
			HullSegment.EngineBay => 8,
			_ => throw new ArgumentOutOfRangeException(nameof(segment), segment, null)
		};
	}

	public IEnumerable<StatBlock> GetBlocks(HullSegment segment)
	{
		return Slots
			.Where(slot => slot.Segment == segment && !slot.IsStandard)
			.SelectMany(slot => slot.Item.Blocks);
	}

	public int GetPoweredCount(HullSegment segment)
	{
		return GetBlocks(segment).Count(block => block.IsPowered);
	}

	/// <summary>Switches a block on, if the core has power left for its segment, or off.</summary>
	public bool TryTogglePower(StatBlock block, HullSegment segment)
	{
		if (!GetBlocks(segment).Contains(block))
		{
			return false;
		}

		if (!block.IsPowered && GetPoweredCount(segment) >= GetCapacity(segment))
		{
			return false;
		}

		block.IsPowered = !block.IsPowered;
		return true;
	}

	/// <summary>Attaches a part, or the standard one when given null.</summary>
	/// <returns>The item which was there before, or null when it was the standard part.</returns>
	internal ItemInstance Replace(HullSlot slot, ItemInstance item)
	{
		ItemInstance previous = slot.Item;
		SwitchOff(previous);
		slot.Item = item;
		PowerStrongestBlocks(slot);
		Changed?.Invoke();
		return previous;
	}

	private static void SwitchOff(ItemInstance item)
	{
		if (item == null)
		{
			return;
		}

		foreach (StatBlock block in item.Blocks)
		{
			block.IsPowered = false;
		}
	}

	//Gives a new part something to start with, but leaves an equal share of the power for the segment's other slots
	private void PowerStrongestBlocks(HullSlot slot)
	{
		if (slot.IsStandard)
		{
			return;
		}

		int share = GetCapacity(slot.Segment) / Slots.Count(other => other.Segment == slot.Segment);
		int available = GetCapacity(slot.Segment) - GetPoweredCount(slot.Segment);

		foreach (StatBlock block in slot.Item.Blocks.OrderByDescending(block => block.Level).Take(Math.Min(share, available)))
		{
			block.IsPowered = true;
		}
	}
}
