using Microsoft.Xna.Framework.Graphics;

namespace ShootyTheShape.Services.Rendering;

public class RenderService : IRenderService
{
	private const float CameraFollowSmoothing = 0.1f;

	private RenderTarget2D _mainRenderTarget { get; }
	private SpriteBatch _spriteBatch { get; }
	private Texture2D _pixel { get; }

	private GraphicsDevice _graphicsDevice { get; }
	private Vector2 _renderTargetSize { get; }
	private Vector2 _cameraPosition { get; set; }
	private bool _cameraHasBeenInitialized { get; set; }

	public float ScreenZoom { get; set; } = 1;
	public float ViewDistance { get; set; } = 1;

	private Vector2 ViewSize => _renderTargetSize * ViewDistance;

	public RenderService(Game game,
		GraphicsDevice graphicsDevice,
		int width,
		int height,
		bool mipMap,
		SurfaceFormat preferredFormat,
		DepthFormat preferredDepthFormat,
		SpriteBatch spriteBatch)
	{
		_mainRenderTarget = new RenderTarget2D(graphicsDevice,
			width,
			height,
			mipMap,
			preferredFormat,
			preferredDepthFormat);

		_graphicsDevice = graphicsDevice;
		_renderTargetSize = new Vector2(width, height);

		_spriteBatch = spriteBatch;

		_pixel = new Texture2D(graphicsDevice, 1, 1);
		_pixel.SetData(new[] { Color.White });
	}

	public void StartRenderer()
	{
		_graphicsDevice.Clear(Color.Blue);
		_graphicsDevice.SetRenderTarget(_mainRenderTarget);
		//Deferred draws in the order it is called, which overlapping UI and backgrounds rely on
		_spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
			SamplerState.LinearClamp, DepthStencilState.Default,
			RasterizerState.CullNone);
	}

	public void StopRenderer()
	{
		_spriteBatch.End();
		_graphicsDevice.SetRenderTarget(null);
		_graphicsDevice.Clear(Color.Black);

		DrawAllTexturesToDisplay();
	}

	private void DrawAllTexturesToDisplay()
	{
		_spriteBatch.Begin(SpriteSortMode.Texture, BlendState.AlphaBlend,
			SamplerState.LinearClamp, DepthStencilState.Default,
			RasterizerState.CullNone);
		Draw(_mainRenderTarget,
			_renderTargetSize / 2f,
			null,
			Color.White,
			0f,
			_renderTargetSize / 2f,
			ScreenZoom, //TODO: Create calculation that will scale the game to any resolution
			SpriteEffects.None,
			0);
		_spriteBatch.End();
	}

	public void Draw(Texture2D texture, Vector2 position, Color color)
	{
		_spriteBatch.Draw(texture, position, color);
	}

	public void DrawWorld(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin,
		float scale, SpriteEffects effects, float layerDepth)
	{
		Draw(texture, WorldToScreen(position), sourceRectangle, color, rotation, origin, scale / ViewDistance, effects, layerDepth);
	}

	public void DrawWorld(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin,
		Vector2 scale, SpriteEffects effects, float layerDepth)
	{
		_spriteBatch.Draw(texture, WorldToScreen(position), sourceRectangle, color, rotation, origin, scale / ViewDistance, effects, layerDepth);
	}

	public void Draw(Texture2D texture, Vector2 position, Rectangle? sourceRectangle, Color color, float rotation, Vector2 origin,
		float scale, SpriteEffects effects, float layerDepth)
	{
		_spriteBatch.Draw(texture, position, sourceRectangle, color, rotation, origin, scale, effects, layerDepth);
	}

	public void DrawString(SpriteFont spriteFont, string text, Vector2 position, Color color, float rotation, Vector2 origin,
		float scale, SpriteEffects effects, float layerDepth)
	{
		_spriteBatch.DrawString(spriteFont, text, position, color, rotation, origin, scale, effects, layerDepth);
	}

	public void SetCameraPosition(Vector2 worldPosition)
	{
		Vector2 halfViewSize = ViewSize / 2f;
		Vector2 targetCameraPosition = GameRoot.PlayArea.Clamp(worldPosition, halfViewSize);

		if (!_cameraHasBeenInitialized)
		{
			_cameraPosition = targetCameraPosition;
			_cameraHasBeenInitialized = true;
			return;
		}

		_cameraPosition = Vector2.Lerp(_cameraPosition, targetCameraPosition, CameraFollowSmoothing);
		_cameraPosition = GameRoot.PlayArea.Clamp(_cameraPosition, halfViewSize);
	}

	public void SnapCameraPosition(Vector2 worldPosition)
	{
		_cameraHasBeenInitialized = false;
		SetCameraPosition(worldPosition);
	}

	public Rectangle VisibleWorldBounds => new Rectangle(
		(_cameraPosition - (ViewSize / 2f)).ToPoint(),
		ViewSize.ToPoint());

	public void FillRectangle(Rectangle rectangle, Color color)
	{
		_spriteBatch.Draw(_pixel, rectangle, color);
	}

	public void OutlineRectangle(Rectangle rectangle, Color color, int thickness)
	{
		FillRectangle(new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, thickness), color);
		FillRectangle(new Rectangle(rectangle.Left, rectangle.Bottom - thickness, rectangle.Width, thickness), color);
		FillRectangle(new Rectangle(rectangle.Left, rectangle.Top, thickness, rectangle.Height), color);
		FillRectangle(new Rectangle(rectangle.Right - thickness, rectangle.Top, thickness, rectangle.Height), color);
	}

	public void FillWorldRectangle(Rectangle worldRectangle, Color color)
	{
		FillRectangle(WorldToScreen(worldRectangle), color);
	}

	public void OutlineWorldRectangle(Rectangle worldRectangle, Color color, int thickness)
	{
		OutlineRectangle(WorldToScreen(worldRectangle), color, thickness);
	}

	public Vector2 ScreenToWorld(Vector2 screenPosition)
	{
		return (screenPosition - _renderTargetSize / 2f) * ViewDistance + _cameraPosition;
	}

	//TODO Find way to use this rather than calculating inside the InputService method
	public Vector2 PositionalOffset()
	{
		//Adjust measurments based on preffered height/width vs actual height/width of the users screen
		return new Vector2(
			GameRoot.Graphics.PreferredBackBufferWidth - _graphicsDevice.Viewport.Width,
			GameRoot.Graphics.PreferredBackBufferHeight - _graphicsDevice.Viewport.Width);
	}

	public Rectangle ScaleOffset(Rectangle rectangle)
	{
		rectangle.Height *= (_graphicsDevice.Viewport.Height / GameRoot.Graphics.PreferredBackBufferHeight);
		rectangle.Width *= (_graphicsDevice.Viewport.Width / GameRoot.Graphics.PreferredBackBufferWidth);

		return rectangle;
	}

	private Rectangle WorldToScreen(Rectangle worldRectangle)
	{
		//Both corners are converted so that rectangles which touch in the world still do when scaled
		Point topLeft = WorldToScreen(worldRectangle.Location.ToVector2()).ToPoint();
		Point bottomRight = WorldToScreen(new Vector2(worldRectangle.Right, worldRectangle.Bottom)).ToPoint();
		return new Rectangle(topLeft, bottomRight - topLeft);
	}

	private Vector2 WorldToScreen(Vector2 worldPosition)
	{
		return (worldPosition - _cameraPosition) / ViewDistance + _renderTargetSize / 2f;
	}
}
