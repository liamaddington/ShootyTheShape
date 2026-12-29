using ShootyTheShape.Items;
using Xunit;

namespace ShootyTheShape.Tests.Items;

public class ItemContainerTests
{
	[Fact]
	public void MovingToAFullContainerLeavesTheItemWhereItWas()
	{
		var source = new ItemContainer("Source", 2);
		var destination = new ItemContainer("Destination", 1);
		var item = CreateItem();
		source.TryAdd(item);
		destination.TryAdd(CreateItem());

		Assert.False(source.TryMoveTo(destination, item));
		Assert.Contains(item, source.Items);
		Assert.Single(destination.Items);
	}

	[Fact]
	public void SameItemCannotBeAddedTwice()
	{
		var container = new ItemContainer("Container", 5);
		var item = CreateItem();

		Assert.True(container.TryAdd(item));
		Assert.False(container.TryAdd(item));
		Assert.Single(container.Items);
	}

	private static ItemInstance CreateItem()
	{
		return new ItemInstance(new ItemDefinition { Id = "test" });
	}
}
