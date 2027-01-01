using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Ship.Hull;

/// <summary>
/// Gives every brick of a ship part a random stat, out of those which belong to its segment.
/// </summary>
public sealed class StatBlockRoller
{
	private const int FavouredWeight = 3;

	private readonly Random _random;

	public StatBlockRoller(Random random)
	{
		_random = random;
	}

	/// <returns>A block for each of the part's bricks, in the same order. Empty for anything but ship parts.</returns>
	public IReadOnlyList<StatBlock> Roll(ItemDefinition definition)
	{
		if (definition.Part == null)
		{
			return Array.Empty<StatBlock>();
		}

		//The favoured stat is listed more than once, making it more likely to be picked
		List<StatType> stats = definition.Part.Segment.GetStats()
			.SelectMany(stat => Enumerable.Repeat(stat, stat == definition.FavouredStat ? FavouredWeight : 1))
			.ToList();

		return definition.Part.Bricks
			.Select(_ => new StatBlock(stats[_random.Next(stats.Count)], RollLevel(definition.Rarity)))
			.ToList();
	}

	private int RollLevel(ItemRarity rarity)
	{
		(int levelTwoChance, int levelThreeChance) = rarity switch
		{
			ItemRarity.Common => (20, 0),
			ItemRarity.Uncommon => (35, 10),
			ItemRarity.Rare => (45, 25),
			_ => (50, 50)
		};
		int roll = _random.Next(100);

		if (roll < levelThreeChance)
		{
			return 3;
		}

		return roll < levelThreeChance + levelTwoChance ? 2 : 1;
	}
}
