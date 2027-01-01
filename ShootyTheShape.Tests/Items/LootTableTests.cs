using System;
using System.Linq;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using Xunit;

namespace ShootyTheShape.Tests.Items;

public class LootTableTests
{
	[Fact]
	public void BossesAlwaysDropRareItemsOrBetter()
	{
		var lootTable = new LootTable(new ItemCatalog(new Random(1)), new Random(1));

		for (int i = 0; i < 200; i++)
		{
			ItemInstance item = lootTable.RollEnemyDrop(EnemyName.Zain, isBoss: true, dangerLevel: 0);

			Assert.NotNull(item);
			Assert.True(item.Definition.Rarity >= ItemRarity.Rare);
		}
	}

	[Fact]
	public void RegularEnemiesOnlyDropItemsSometimes()
	{
		var lootTable = new LootTable(new ItemCatalog(new Random(1)), new Random(1));

		int drops = Enumerable.Range(0, 1000).Count(_ => lootTable.RollEnemyDrop(EnemyName.Seeker, isBoss: false, dangerLevel: 1) != null);

		Assert.InRange(drops, 200, 300);
	}

	[Fact]
	public void EveryItemInTheCatalogCanDrop()
	{
		var catalog = new ItemCatalog(new Random(1));
		var lootTable = new LootTable(catalog, new Random(1));

		int uniqueDrops = Enumerable.Range(0, 5000).Select(_ => lootTable.RollItem(1).Definition.Id).Distinct().Count();

		Assert.Equal(catalog.Definitions.Count, uniqueDrops);
	}
}
