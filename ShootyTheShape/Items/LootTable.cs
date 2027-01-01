using System;
using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Items.Enums;

namespace ShootyTheShape.Items;

/// <summary>
/// Decides what, if anything, an enemy drops. More dangerous sectors favour rarer items.
/// </summary>
public sealed class LootTable
{
	private const float DefaultDropChance = .25f;

	private static readonly Dictionary<EnemyName, float> DropChances = new()
	{
		[EnemyName.Seeker] = .25f,
		[EnemyName.Dasher] = .4f,
		[EnemyName.Zain] = 1f
	};

	private readonly IItemCatalog _catalog;
	private readonly Random _random;

	public LootTable(IItemCatalog catalog, Random random)
	{
		_catalog = catalog;
		_random = random;
	}

	/// <returns>The dropped item, or null when nothing dropped.</returns>
	public ItemInstance RollEnemyDrop(EnemyName enemy, bool isBoss, int dangerLevel)
	{
		float dropChance = DropChances.TryGetValue(enemy, out float chance) ? chance : DefaultDropChance;

		if (_random.NextDouble() >= dropChance)
		{
			return null;
		}

		return RollItem(dangerLevel, isBoss ? ItemRarity.Rare : ItemRarity.Common);
	}

	public ItemInstance RollItem(int dangerLevel, ItemRarity minimumRarity = ItemRarity.Common)
	{
		List<ItemDefinition> candidates = _catalog.Definitions
			.Where(definition => definition.Rarity >= minimumRarity)
			.ToList();
		int roll = _random.Next(candidates.Sum(definition => GetWeight(definition, dangerLevel)));

		foreach (ItemDefinition candidate in candidates)
		{
			roll -= GetWeight(candidate, dangerLevel);

			if (roll < 0)
			{
				return _catalog.Create(candidate.Id);
			}
		}

		throw new InvalidOperationException("Item weights changed while rolling loot.");
	}

	private static int GetWeight(ItemDefinition definition, int dangerLevel)
	{
		return GetWeight(definition.Rarity, dangerLevel) * definition.DropWeight;
	}

	private static int GetWeight(ItemRarity rarity, int dangerLevel)
	{
		return rarity switch
		{
			ItemRarity.Common => 60,
			ItemRarity.Uncommon => 30 + dangerLevel * 5,
			ItemRarity.Rare => 10 + dangerLevel * 5,
			ItemRarity.Epic => 2 + dangerLevel * 3,
			_ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, null)
		};
	}
}
