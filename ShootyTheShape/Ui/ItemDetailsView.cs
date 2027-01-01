using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Ui;

/// <summary>
/// Describes an item and what it does.
/// </summary>
internal sealed class ItemDetailsView
{
	private readonly UiCanvas _canvas;

	public ItemDetailsView(UiCanvas canvas)
	{
		_canvas = canvas;
	}

	public void Draw(ItemInstance item, Vector2 position)
	{
		ItemDefinition definition = item.Definition;
		string effects = DescribeEffects(item);
		string details = definition.CanPersist ? $"{definition.Rarity}  {effects}" : $"{definition.Rarity}  {effects}  Cannot be stored in the vault";

		_canvas.Text(definition.Description, position, Color.White);
		_canvas.Text(details, position + new Vector2(0, 38), definition.Rarity.ToColor(), UiCanvas.SmallText);
	}

	private static string DescribeEffects(ItemInstance item)
	{
		return item.Definition.Category switch
		{
			ItemCategory.Repair => $"Restores {item.Definition.RepairAmount} hull, then is used up",
			ItemCategory.ShipPart => DescribeBlocks(item),
			_ => string.Join(", ", item.Definition.Modifiers.Select(modifier => modifier.Describe()))
		};
	}

	private static string DescribeBlocks(ItemInstance part)
	{
		IEnumerable<string> stats = part.Blocks
			.GroupBy(block => block.Stat)
			.OrderByDescending(blocks => blocks.Count())
			.Select(blocks => $"{blocks.Count()} {blocks.Key.GetName()}");
		int strongBlocks = part.Blocks.Count(block => block.Level == StatBlock.MaximumLevel);

		return $"Blocks: {string.Join(", ", stats)}   ({strongBlocks} at level {StatBlock.MaximumLevel})";
	}
}
