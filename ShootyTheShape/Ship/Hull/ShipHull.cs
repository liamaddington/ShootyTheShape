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

	public IEnumerable<HullBrick> Bricks => Core.Concat(Slots.SelectMany(slot => slot.Attach(slot.Part)));

	public IEnumerable<StatModifier> Modifiers => Slots
		.Where(slot => !slot.IsStandard)
		.SelectMany(slot => slot.Item.Definition.Modifiers);

	/// <summary>Goes back to the default ship, discarding any fitted parts.</summary>
	public void Reset()
	{
		foreach (HullSlot slot in Slots)
		{
			slot.Item = null;
		}

		Changed?.Invoke();
	}

	/// <summary>Attaches a part, or the standard one when given null.</summary>
	/// <returns>The item which was there before, or null when it was the standard part.</returns>
	internal ItemInstance Replace(HullSlot slot, ItemInstance item)
	{
		ItemInstance previous = slot.Item;
		slot.Item = item;
		Changed?.Invoke();
		return previous;
	}
}
