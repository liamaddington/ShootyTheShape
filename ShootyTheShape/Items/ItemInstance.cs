using System;

namespace ShootyTheShape.Items;

public sealed class ItemInstance
{
	public Guid Id { get; } = Guid.NewGuid();
	public ItemDefinition Definition { get; }

	public ItemInstance(ItemDefinition definition)
	{
		Definition = definition ?? throw new ArgumentNullException(nameof(definition));
	}
}
