using System;
using System.Collections.Generic;
using ShootyTheShape.Ship.Hull;

namespace ShootyTheShape.Items;

public sealed class ItemInstance
{
	public Guid Id { get; } = Guid.NewGuid();
	public ItemDefinition Definition { get; }

	/// <summary>The stat of each brick, in the same order as the part's. Empty for anything but ship parts.</summary>
	public IReadOnlyList<StatBlock> Blocks { get; }

	public ItemInstance(ItemDefinition definition, IReadOnlyList<StatBlock> blocks = null)
	{
		Definition = definition ?? throw new ArgumentNullException(nameof(definition));
		Blocks = blocks ?? Array.Empty<StatBlock>();
	}
}
