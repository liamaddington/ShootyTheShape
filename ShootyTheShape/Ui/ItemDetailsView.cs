using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;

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
		string effects = string.Join(", ", definition.Modifiers.Select(modifier => modifier.Describe()));
		if (definition.Category == ItemCategory.Repair)
		{
			effects = $"Restores {definition.RepairAmount} hull, then is used up";
		}

		string details = definition.CanPersist ? $"{definition.Rarity}  {effects}" : $"{definition.Rarity}  {effects}  Cannot be stored in the vault";

		_canvas.Text(definition.Description, position, Color.White);
		_canvas.Text(details, position + new Vector2(0, 38), definition.Rarity.ToColor(), UiCanvas.SmallText);
	}
}
