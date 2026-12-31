using System.Linq;
using Microsoft.Xna.Framework;
using ShootyTheShape.Items;
using ShootyTheShape.Items.Enums;
using ShootyTheShape.OnBoard;
using ShootyTheShape.OnBoard.Crew;
using ShootyTheShape.Ship.Hull;
using Xunit;

namespace ShootyTheShape.Tests.OnBoard;

public class CrewMemberTests
{
	private ShipHull _hull { get; } = new();
	private ShipInterior _interior { get; }

	public CrewMemberTests()
	{
		_interior = new ShipInterior(_hull);
	}

	[Theory]
	[InlineData(-1, 0)]
	[InlineData(1, 0)]
	[InlineData(0, -1)]
	[InlineData(0, 1)]
	[InlineData(1, 1)]
	public void CrewCannotWalkThroughWallsOrStations(float x, float y)
	{
		var crew = new CrewMember(_interior);

		for (int i = 0; i < 1000; i++)
		{
			crew.Walk(new Vector2(x, y));
			Assert.True(_interior.CanStandAt(crew.Position, CrewMember.Radius));
		}

		Assert.NotEqual(_interior.EntryPosition, crew.Position);
	}

	[Fact]
	public void CrewCanReachTheHelmByWalkingUpToIt()
	{
		var crew = new CrewMember(_interior);

		for (int i = 0; i < 100; i++)
		{
			crew.Walk(-Vector2.UnitY);
		}

		Assert.Equal(StationType.Helm, _interior.GetStationInReach(crew.Position)?.Type);
	}

	[Fact]
	public void CrewReturnToTheCoreWhenTheFloorBeneathThemIsGone()
	{
		HullSlot wing = _hull.Slots.Single(slot => slot.Side == HullSide.Starboard);
		var crew = new CrewMember(_interior);

		for (int i = 0; i < 1000; i++)
		{
			crew.Walk(Vector2.UnitX);
		}

		Assert.True(_interior.GetTileAt(crew.Position).X > ShipHull.CoreSize);

		var stub = new ShipPart(HullSegment.Wing, Color.White, "#");
		_hull.Replace(wing, new ItemInstance(new ItemDefinition { Category = ItemCategory.ShipPart, Part = stub }));
		crew.Walk(Vector2.Zero);

		Assert.Equal(_interior.EntryPosition, crew.Position);
	}
}
