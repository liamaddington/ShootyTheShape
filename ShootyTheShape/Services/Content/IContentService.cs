using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Entities.Enemies.Enums;
using ShootyTheShape.Entities.Projectiles.Enums;
using ShootyTheShape.Enums;
using ShootyTheShape.Menus;
using ShootyTheShape.Menus.MainMenu.Enums;
using ShootyTheShape.Services.Content.Enums;

namespace ShootyTheShape.Services.Content;

public interface IContentService
{
	[Obsolete("The player's ship is now drawn from its parts by HullPainter.")]
	Texture2D GetPlayerShipTexture();
	void LoadEnemies(IList<EnemyName> enemy);
	void LoadBulletType(BulletTypes bullet);
	void LoadButtons();

	void LoadBackgrounds();
	Texture2D GetBackground(Backgrounds background);
	void LoadHudElements();
	void LoadFonts();
	SpriteFont GetFont(FontStyles font);
	Texture2D GetEnemyTexture(EnemyName enemy);
	Texture2D GetBulletTexture(BulletTypes bullet);
	Texture2D GetButtonTexture(UiButtons button);
	Texture2D GetPlaceholderTexture(PlaceholderShape shape);

	/// <summary>Creates a square texture from its pixels. The caller has to dispose of it.</summary>
	Texture2D CreateTexture(int size, Color[] pixels);

	void UnloadAssets();
}
