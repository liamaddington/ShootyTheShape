using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.OnBoard;
using ShootyTheShape.Ship.Decor;
using ShootyTheShape.Universe;

namespace ShootyTheShape.Ship;

/// <summary>
/// Everything stored on the player's ship, and the only place items move between those stores.
/// </summary>
public sealed class ShipState
{
	/// <summary>Limited storage for everything except decorations.</summary>
	public ItemContainer Cargo { get; }

	/// <summary>Unlimited storage for decorations which are not placed in the ship. Kept between iterations.</summary>
	public ItemContainer Decorations { get; }

	/// <summary>The special storage which carries equipment into the next iteration.</summary>
	public ItemContainer Vault { get; }

	public ShipLoadout Loadout { get; }
	public DecorLayout Decor { get; }

	public ShipState(RogueLikeSettings settings, ShipLoadout loadout, ShipInterior interior)
	{
		Cargo = new ItemContainer("Cargo Hold", settings.CargoCapacity, item => !IsDecoration(item));
		Decorations = new ItemContainer("Decorations", null, IsDecoration);
		Vault = new ItemContainer("Continuum Vault", settings.VaultCapacity, item => item.Definition.CanPersist && !IsDecoration(item));
		Loadout = loadout;
		Decor = new DecorLayout(interior.IsFloorTile);
	}

	/// <summary>Whether there is currently room on board for an item.</summary>
	public bool CanStore(ItemInstance item)
	{
		return !GetStorageFor(item).IsFull;
	}

	/// <summary>Puts a newly acquired item wherever its kind is kept.</summary>
	public bool TryStore(ItemInstance item)
	{
		return GetStorageFor(item).TryAdd(item);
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
		return Decorations.Items.Contains(item) && Decor.TryPlace(tile, item) && Decorations.Remove(item);
	}

	public bool TryPickUpDecoration(Point tile)
	{
		return Decor.Placements.TryGetValue(tile, out ItemInstance item) && Decorations.TryAdd(item) && Decor.Remove(tile);
	}

	/// <summary>Discards everything except decorations and the contents of the vault.</summary>
	public void ResetForNewIteration()
	{
		Cargo.Clear();
		Loadout.Clear();
	}

	private ItemContainer GetStorageFor(ItemInstance item)
	{
		return IsDecoration(item) ? Decorations : Cargo;
	}

	private static bool IsDecoration(ItemInstance item)
	{
		return item.Definition.Category == ItemCategory.Decoration;
	}
}
