using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.OnBoard;
using ShootyTheShape.Ship.Decor;
using ShootyTheShape.Ship.Hull;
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
	public ShipHull Hull { get; }
	public DecorLayout Decor { get; }
	public ShipDefences Defences { get; } = new ShipDefences();

	public ShipState(RogueLikeSettings settings, ShipLoadout loadout, ShipHull hull, ShipInterior interior)
	{
		Cargo = new ItemContainer("Cargo Hold", settings.CargoCapacity, item => !IsDecoration(item));
		Decorations = new ItemContainer("Decorations", null, IsDecoration);
		Vault = new ItemContainer("Continuum Vault", settings.VaultCapacity, item => item.Definition.CanPersist && !IsDecoration(item));
		Loadout = loadout;
		Hull = hull;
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

	/// <summary>
	/// Attaches a part from the cargo hold to the ship, returning any replaced part to it.
	/// Decorations in that piece of the ship go back to storage if its shape changes.
	/// </summary>
	public bool TryFitPart(ItemInstance item, HullSlot slot)
	{
		if (!slot.Accepts(item) || !Cargo.Remove(item))
		{
			return false;
		}

		ItemInstance previous = ReplacePart(slot, item);

		if (previous != null)
		{
			Cargo.TryAdd(previous);
		}

		return true;
	}

	/// <summary>Swaps a fitted part for the standard one, with the same effect on decorations as fitting one.</summary>
	public bool TryRemovePart(HullSlot slot)
	{
		if (slot.IsStandard || !Cargo.TryAdd(slot.Item))
		{
			return false;
		}

		ReplacePart(slot, null);
		return true;
	}

	/// <summary>Uses up a repair kit from the cargo hold, unless there is nothing to repair.</summary>
	public bool TryRepair(ItemInstance kit)
	{
		if (kit.Definition.Category != ItemCategory.Repair || !Cargo.Items.Contains(kit))
		{
			return false;
		}

		return Defences.TryRepair(kit.Definition.RepairAmount) && Cargo.Remove(kit);
	}

	/// <summary>
	/// Finds the strongest repair kit in the cargo hold which wouldn't be partly wasted, or the weakest if all would.
	/// </summary>
	/// <returns>The kit, or null when there are none.</returns>
	public ItemInstance FindRepairKit()
	{
		float missingHealth = ShipDefences.MaximumHealth - Defences.Health;
		List<ItemInstance> kits = Cargo.Items
			.Where(item => item.Definition.Category == ItemCategory.Repair)
			.OrderBy(item => item.Definition.RepairAmount)
			.ToList();

		return kits.LastOrDefault(kit => kit.Definition.RepairAmount <= missingHealth) ?? kits.FirstOrDefault();
	}

	public bool TryPlaceDecoration(ItemInstance item, Point tile)
	{
		return Decorations.Items.Contains(item) && Decor.TryPlace(tile, item) && Decorations.Remove(item);
	}

	public bool TryPickUpDecoration(Point tile)
	{
		return Decor.Placements.TryGetValue(tile, out ItemInstance item) && Decorations.TryAdd(item) && Decor.Remove(tile);
	}

	/// <summary>Goes back to the default ship, discarding everything except decorations and the contents of the vault.</summary>
	public void ResetForNewIteration()
	{
		Cargo.Clear();
		Loadout.Clear();
		Defences.Restore();

		foreach (HullSlot slot in Hull.Slots.Where(slot => !slot.IsStandard))
		{
			ReplacePart(slot, null);
		}
	}

	private ItemInstance ReplacePart(HullSlot slot, ItemInstance item)
	{
		HashSet<Point> previousTiles = GetTiles(slot);
		ItemInstance previousItem = Hull.Replace(slot, item);

		if (!previousTiles.SetEquals(GetTiles(slot)))
		{
			foreach (Point tile in Decor.Placements.Keys.Where(previousTiles.Contains).ToList())
			{
				TryPickUpDecoration(tile);
			}
		}

		return previousItem;
	}

	private static HashSet<Point> GetTiles(HullSlot slot)
	{
		return slot.Bricks.Select(brick => brick.Cell).ToHashSet();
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
