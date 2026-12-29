using ShootyTheShape.Items.Enums;

namespace ShootyTheShape.Ui;

internal static class ItemRarityExtensions
{
	public static Color ToColor(this ItemRarity rarity)
	{
		return rarity switch
		{
			ItemRarity.Uncommon => Color.LimeGreen,
			ItemRarity.Rare => Color.DeepSkyBlue,
			ItemRarity.Epic => Color.Orchid,
			_ => Color.LightGray
		};
	}
}
