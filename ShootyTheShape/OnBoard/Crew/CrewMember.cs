using System.Collections.Generic;
using System.Linq;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.OnBoard.Crew;

/// <summary>
/// The character the player controls on board. Unlike the ship, they are unaffected by the universe collapsing.
/// </summary>
public sealed class CrewMember : IStatModifierSource
{
	public const float Radius = 12;

	private const float WalkingSpeed = 4;

	private readonly ShipInterior _interior;

	public Vector2 Position { get; private set; }
	public Vector2 Facing { get; private set; } = Vector2.UnitY;

	//TODO: Decide which proficiencies exist and how they are earned. Any added here already affect the ship
	public IList<Proficiency> Proficiencies { get; } = new List<Proficiency>();

	public IEnumerable<StatModifier> Modifiers => Proficiencies.SelectMany(proficiency => proficiency.Modifiers);

	public CrewMember(ShipInterior interior)
	{
		_interior = interior;
		ReturnToEntry();
	}

	public void ReturnToEntry()
	{
		Position = _interior.EntryPosition;
	}

	public void Walk(Vector2 direction)
	{
		//The part of the ship they were in may have been swapped for one with a different shape
		if (!_interior.CanStandAt(Position, Radius))
		{
			ReturnToEntry();
		}

		if (direction == Vector2.Zero)
		{
			return;
		}

		if (direction.LengthSquared() > 1)
		{
			direction.Normalize();
		}

		Facing = Vector2.Normalize(direction);

		//Each axis moves separately so that walking into something at an angle slides along it
		TryMove(new Vector2(direction.X * WalkingSpeed, 0));
		TryMove(new Vector2(0, direction.Y * WalkingSpeed));
	}

	private void TryMove(Vector2 movement)
	{
		if (_interior.CanStandAt(Position + movement, Radius))
		{
			Position += movement;
		}
	}
}
