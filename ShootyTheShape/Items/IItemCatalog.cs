using System.Collections.Generic;

namespace ShootyTheShape.Items;

public interface IItemCatalog
{
	IReadOnlyCollection<ItemDefinition> Definitions { get; }

	ItemInstance Create(string itemId);
}
