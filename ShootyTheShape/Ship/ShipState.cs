using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.OnBoard;
using ShootyTheShape.Ship.Decor;
using ShootyTheShape.Universe;

namespace ShootyTheShape.Ship;

/// <summary>
/// Everything stored on the player's ship, and the only place items move between those stores.
/// </summary>
public sealed class ShipState
{
	public ItemContainer Cargo { get; }

	/// <summary>The special storage whose contents are carried into the next iteration.</summary>
	public ItemContainer Vault { get; }

	public ShipLoadout Loadout { get; }
	public DecorLayout Decor { get; }

	public ShipState(RogueLikeSettings settings, ShipLoadout loadout, ShipInterior interior)
	{
		Cargo = new ItemContainer("Cargo Hold", settings.CargoCapacity);
		Vault = new ItemContainer("Continuum Vault", settings.VaultCapacity, item => item.Definition.CanPersist);
		Loadout = loadout;
		Decor = new DecorLayout(interior.IsFloorTile);
	}

	/// <summary>Equips an item from the cargo hold, returning any replaced item to it.</summary>
	public bool TryEquip(ItemInstance item)
	{
		EquipmentSlot slot = Loadout.FindSlotFor(item);

		if (slot == null || !Cargo.Remove(item))
		{
			return false;
		}

		if (!slot.IsEmpty)
		{
			Cargo.TryAdd(slot.Item);
		}

		slot.Item = item;
		return true;
	}

	public bool TryUnequip(EquipmentSlot slot)
	{
		if (slot.IsEmpty || !Cargo.TryAdd(slot.Item))
		{
			return false;
		}

		slot.Item = null;
		return true;
	}

	public bool TryPlaceDecoration(ItemInstance item, Point tile)
	{
		return Cargo.Items.Contains(item) && Decor.TryPlace(tile, item) && Cargo.Remove(item);
	}

	public bool TryPickUpDecoration(Point tile)
	{
		return Decor.Placements.TryGetValue(tile, out ItemInstance item) && Cargo.TryAdd(item) && Decor.Remove(tile);
	}

	/// <summary>Discards everything which is not protected by the vault.</summary>
	public void ResetForNewIteration()
	{
		Cargo.Clear();
		Loadout.Clear();
		Decor.Clear();
	}
}
