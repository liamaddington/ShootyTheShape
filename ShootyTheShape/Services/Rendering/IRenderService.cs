using Microsoft.Xna.Framework.Graphics;

namespace ShootyTheShape.Services.Rendering;

public interface IRenderService
{
	/// <summary>Magnifies the finished frame around the middle of the screen, where 1 is normal.</summary>
	float ScreenZoom { get; set; }

	/// <summary>How much more of the world fits on the screen, where 1 is normal.</summary>
	float ViewDistance { get; set; }

	void StartRenderer();

	void StopRenderer();

	void Draw(Texture2D texture, Vector2 position, Color color);

	void DrawWorld(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth);

	/// <summary>Draws something stretched, where the X scale is along the way it is facing.</summary>
	void DrawWorld(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, float layerDepth);

	void Draw(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth);

	void DrawString(SpriteFont spriteFont, string text, Vector2 position, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth);

	void FillRectangle(Rectangle rectangle, Color color);

	void OutlineRectangle(Rectangle rectangle, Color color, int thickness);

	void FillWorldRectangle(Rectangle worldRectangle, Color color);

	void OutlineWorldRectangle(Rectangle worldRectangle, Color color, int thickness);

	/// <summary>The area of the world the camera can currently see.</summary>
	Rectangle VisibleWorldBounds { get; }

	/// <summary>Smoothly moves the camera towards a position.</summary>
	void SetCameraPosition(Vector2 worldPosition);

	/// <summary>Moves the camera straight to a position.</summary>
	void SnapCameraPosition(Vector2 worldPosition);

	Vector2 ScreenToWorld(Vector2 screenPosition);

	Vector2 PositionalOffset();

	Rectangle ScaleOffset(Rectangle rectangle);
}
