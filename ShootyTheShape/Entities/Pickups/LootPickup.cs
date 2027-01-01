using System;
using ShootyTheShape.Entities.Player;
using ShootyTheShape.Items;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Rendering;

namespace ShootyTheShape.Entities.Pickups;

/// <summary>
/// A dropped item, floating in space until the player collects it.
/// </summary>
public class LootPickup : Entity
{
	private const float BaseAttractionRange = 220;
	private const float AttractionSpeed = 9;
	private const float SpinSpeed = .03f;

	private ItemInstance _item { get; }
	private Func<ItemInstance, bool> _tryCollect { get; }
	private Func<bool> _canCollect { get; }
	private Func<float> _getRangeMultiplier { get; }

	/// <param name="canCollect">Whether there is currently room for the item.</param>
	/// <param name="tryCollect">Gives the item to the player, returning whether they took it.</param>
	/// <param name="getRangeMultiplier">How much further than usual the player attracts items from.</param>
	public LootPickup(
		Vector2 position,
		ItemInstance item,
		Color tint,
		Func<bool> canCollect,
		Func<ItemInstance, bool> tryCollect,
		Func<float> getRangeMultiplier,
		IContentService contentService,
		IAudioService audioService,
		IRenderService renderService)
		: base(contentService, audioService, renderService)
	{
		Position = position;
		color = tint;
		scale = .6f;
		Radius = 30;
		texture = contentService.GetPlaceholderTexture(item.Definition.Shape);

		_item = item;
		_canCollect = canCollect;
		_tryCollect = tryCollect;
		_getRangeMultiplier = getRangeMultiplier;
	}

	public override void Update()
	{
		Orientation += SpinSpeed;

		PlayerShip player = PlayerShip.Instance;

		if (player.IsDead || !_canCollect())
		{
			return;
		}

		Vector2 toPlayer = player.Position - Position;
		float distance = toPlayer.Length();

		if (distance < Radius + player.Radius)
		{
			IsExpired = _tryCollect(_item);
		}
		else if (distance < BaseAttractionRange * _getRangeMultiplier())
		{
			Position += toPlayer / distance * AttractionSpeed;
		}
	}
}
