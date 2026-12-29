using Microsoft.Xna.Framework;
using ShootyTheShape.OnBoard;
using ShootyTheShape.OnBoard.Crew;
using Xunit;

namespace ShootyTheShape.Tests.OnBoard;

public class CrewMemberTests
{
	private ShipInterior _interior { get; } = new();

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
}
