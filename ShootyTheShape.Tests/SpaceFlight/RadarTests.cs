using System.Linq;
using Microsoft.Xna.Framework;
using NSubstitute;
using ShootyTheShape.Entities;
using ShootyTheShape.Entities.Enemies;
using ShootyTheShape.Ship.Stats;
using ShootyTheShape.SpaceFlight;
using Xunit;

namespace ShootyTheShape.Tests.SpaceFlight;

public class RadarTests
{
	private readonly IShipStats _stats = Substitute.For<IShipStats>();
	private readonly Radar _radar;

	public RadarTests()
	{
		_stats.GetMultiplier(StatType.RadarRange).Returns(1);
		_radar = new Radar(_stats);
	}

	[Fact]
	public void FindsEnemiesInRangeRelativeToTheShip()
	{
		var centre = new Vector2(5000, 5000);
		Entity[] entities =
		{
			CreateEnemy(centre + new Vector2(Radar.BaseRange / 2, 0)),
			CreateEnemy(centre + new Vector2(0, Radar.BaseRange + 1))
		};

		RadarContact contact = Assert.Single(_radar.Scan(centre, entities));

		Assert.Equal(new Vector2(.5f, 0), contact.Offset);
		Assert.Equal(RadarContactType.Enemy, contact.Type);
	}

	[Fact]
	public void RangeStatReachesFurther()
	{
		Entity[] entities = { CreateEnemy(new Vector2(Radar.BaseRange * 1.4f, 0)) };
		Assert.Empty(_radar.Scan(Vector2.Zero, entities));

		_stats.GetMultiplier(StatType.RadarRange).Returns(1.5f);

		Assert.Single(_radar.Scan(Vector2.Zero, entities));
	}

	[Fact]
	public void BossesStandOut()
	{
		Enemy boss = CreateEnemy(Vector2.Zero);
		boss.IsBoss = true;

		Assert.Equal(RadarContactType.Boss, _radar.Scan(Vector2.Zero, new[] { boss }).Single().Type);
	}

	private static Enemy CreateEnemy(Vector2 position)
	{
		return new Enemy(position, null, null, null);
	}
}
