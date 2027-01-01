using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.Entities.Pickups;
using ShootyTheShape.Items;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.Ui;

namespace ShootyTheShape.SpaceFlight;

/// <summary>
/// Drops items from destroyed enemies and moves collected ones onto the ship.
/// </summary>
internal sealed class LootDirector
{
	private readonly LootTable _lootTable;
	private readonly ShipState _ship;
	private readonly IShipStats _shipStats;
	private readonly SectorDirector _sectorDirector;
	private readonly NotificationFeed _notifications;
	private readonly IContentService _contentService;
	private readonly IAudioService _audioService;
	private readonly IRenderService _renderService;

	private int DangerLevel => _sectorDirector.CurrentSector?.DangerLevel ?? 0;

	public LootDirector(
		LootTable lootTable,
		ShipState ship,
		IShipStats shipStats,
		SectorDirector sectorDirector,
		NotificationFeed notifications,
		IContentService contentService,
		IAudioService audioService,
		IRenderService renderService)
	{
		_lootTable = lootTable;
		_ship = ship;
		_shipStats = shipStats;
		_sectorDirector = sectorDirector;
		_notifications = notifications;
		_contentService = contentService;
		_audioService = audioService;
		_renderService = renderService;

		EntityManager.EnemyKilled += DropLoot;
	}

	public void DropRandomItem(Vector2 position)
	{
		SpawnPickup(_lootTable.RollItem(DangerLevel), position);
	}

	private void DropLoot(Enemy enemy)
	{
		ItemInstance item = _lootTable.RollEnemyDrop(enemy.Name, enemy.IsBoss, DangerLevel);

		if (item != null)
		{
			SpawnPickup(item, enemy.Position);
		}
	}

	private void SpawnPickup(ItemInstance item, Vector2 position)
	{
		EntityManager.Add(new LootPickup(
			position,
			item,
			item.Definition.Rarity.ToColor(),
			() => _ship.CanStore(item),
			TryCollect,
			() => _shipStats.GetMultiplier(StatType.SalvageRange),
			_contentService,
			_audioService,
			_renderService));
	}

	private bool TryCollect(ItemInstance item)
	{
		if (!_ship.TryStore(item))
		{
			return false;
		}

		_notifications.Post($"Collected {item.Definition.Name}", item.Definition.Rarity.ToColor());

		if (!_ship.CanStore(item))
		{
			_notifications.Post("Cargo hold full", Color.Orange);
		}

		return true;
	}
}
