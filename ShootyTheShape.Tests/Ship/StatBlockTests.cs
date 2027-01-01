using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;
using Xunit;

namespace ShootyTheShape.Tests.Ship;

public class StatBlockTests
{
	private readonly ItemCatalog _catalog = new(new Random(1));
	private readonly ShipHull _hull = new();

	private HullSlot PortWing => GetSlot(HullSide.Port);
	private HullSlot StarboardWing => GetSlot(HullSide.Starboard);
	private HullSlot Cockpit => GetSlot(HullSide.Front);

	[Fact]
	public void EveryBrickOfAPartHasAStatOfItsSegment()
	{
		foreach (ItemDefinition definition in _catalog.Definitions.Where(definition => definition.Category == ItemCategory.ShipPart))
		{
			ItemInstance item = _catalog.Create(definition.Id);

			Assert.Equal(definition.Part.Bricks.Count, item.Blocks.Count);
			Assert.All(item.Blocks, block => Assert.Contains(block.Stat, definition.Part.Segment.GetStats()));
			Assert.All(item.Blocks, block => Assert.InRange(block.Level, 1, StatBlock.MaximumLevel));
			Assert.Contains(definition.FavouredStat.Value, definition.Part.Segment.GetStats());
		}
	}

	[Fact]
	public void CopiesOfAPartHaveDifferentAssortments()
	{
		IEnumerable<(StatType, int)> first = _catalog.Create("gun-wing").Blocks.Select(block => (block.Stat, block.Level));
		IEnumerable<(StatType, int)> second = _catalog.Create("gun-wing").Blocks.Select(block => (block.Stat, block.Level));

		Assert.NotEqual(first, second);
	}

	[Fact]
	public void RarerPartsHaveStrongerBlocks()
	{
		double common = Enumerable.Range(0, 50).SelectMany(_ => _catalog.Create("swept-wing").Blocks).Average(block => block.Level);
		double rare = Enumerable.Range(0, 50).SelectMany(_ => _catalog.Create("razor-wing").Blocks).Average(block => block.Level);

		Assert.True(rare > common + .5);
	}

	[Fact]
	public void FittingPartsPowersTheirStrongestBlocksAndSharesPowerBetweenWings()
	{
		_hull.Replace(PortWing, _catalog.Create("gun-wing"));
		Assert.Equal(6, _hull.GetPoweredCount(HullSegment.Wing));

		_hull.Replace(StarboardWing, _catalog.Create("razor-wing"));
		Assert.Equal(12, _hull.GetPoweredCount(HullSegment.Wing));

		foreach (HullSlot slot in new[] { PortWing, StarboardWing })
		{
			int weakestPowered = slot.Item.Blocks.Where(block => block.IsPowered).Min(block => block.Level);
			int strongestUnpowered = slot.Item.Blocks.Where(block => !block.IsPowered).Max(block => block.Level);
			Assert.True(weakestPowered >= strongestUnpowered);
		}
	}

	[Fact]
	public void CoreLimitsEachPartitionSeparately()
	{
		_hull.Replace(Cockpit, _catalog.Create("needle-cockpit"));
		_hull.Replace(PortWing, _catalog.Create("gun-wing"));
		StatBlock unpoweredHelmBlock = Cockpit.Item.Blocks.First(block => !block.IsPowered);
		StatBlock unpoweredWingBlock = PortWing.Item.Blocks.First(block => !block.IsPowered);

		Assert.Equal(_hull.GetCapacity(HullSegment.Cockpit), _hull.GetPoweredCount(HullSegment.Cockpit));
		Assert.False(_hull.TryTogglePower(unpoweredHelmBlock, HullSegment.Cockpit));
		Assert.True(_hull.TryTogglePower(unpoweredWingBlock, HullSegment.Wing));

		Assert.True(_hull.TryTogglePower(Cockpit.Item.Blocks.First(block => block.IsPowered), HullSegment.Cockpit));
		Assert.True(_hull.TryTogglePower(unpoweredHelmBlock, HullSegment.Cockpit));
		Assert.True(unpoweredHelmBlock.IsPowered);
	}

	[Fact]
	public void OnlyPoweredBlocksAffectTheShip()
	{
		var stats = new ShipStats(new[] { _hull });
		var strong = new StatBlock(StatType.WeaponDamage, 3);
		var weak = new StatBlock(StatType.WeaponDamage, 1);
		_hull.Replace(PortWing, CreateWing(strong, weak));

		Assert.Equal(1.06f, stats.GetMultiplier(StatType.WeaponDamage), 3);

		_hull.TryTogglePower(strong, HullSegment.Wing);
		Assert.Equal(1.015f, stats.GetMultiplier(StatType.WeaponDamage), 3);
	}

	[Fact]
	public void RemovedPartsGiveTheirPowerBack()
	{
		ItemInstance wing = _catalog.Create("gun-wing");
		_hull.Replace(PortWing, wing);

		_hull.Replace(PortWing, null);

		Assert.Equal(0, _hull.GetPoweredCount(HullSegment.Wing));
		Assert.All(wing.Blocks, block => Assert.False(block.IsPowered));
		Assert.Empty(_hull.Modifiers);
		Assert.False(_hull.TryTogglePower(wing.Blocks[0], HullSegment.Wing));
	}

	private static ItemInstance CreateWing(params StatBlock[] blocks)
	{
		var part = new ShipPart(HullSegment.Wing, Color.White, new string('#', blocks.Length));
		return new ItemInstance(new ItemDefinition { Category = ItemCategory.ShipPart, Part = part }, blocks);
	}

	private HullSlot GetSlot(HullSide side)
	{
		return _hull.Slots.Single(slot => slot.Side == side);
	}
}
