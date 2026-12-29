using System;
using System.Collections.Generic;
using ShootyTheShape.Items;

namespace ShootyTheShape.Universe;

/// <summary>
/// The tunable rules of a run.
/// </summary>
public sealed class RogueLikeSettings
{
	public TimeSpan IterationDuration { get; init; } = TimeSpan.FromMinutes(30);

	/// <summary>How long before the collapse the player starts being warned about it.</summary>
	public TimeSpan CollapseWarningDuration { get; init; } = TimeSpan.FromMinutes(1);

	/// <summary>Whether time keeps passing while the player is walking around their ship.</summary>
	public bool ClockRunsOnBoard { get; init; } = true;

	public Point SectorSize { get; init; } = new Point(5760, 3240);
	public int CargoCapacity { get; init; } = 12;
	public int VaultCapacity { get; init; } = 4;

	/// <summary>Items placed in the cargo hold at the beginning of every iteration.</summary>
	public IReadOnlyList<string> StartingItemIds { get; init; } = new[] { ItemCatalog.PottedFern };
}
