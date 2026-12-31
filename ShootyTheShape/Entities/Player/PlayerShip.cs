using System;
using Microsoft.Xna.Framework.Graphics;
using ShootyTheShape.Entities.Player.Weapons;
using ShootyTheShape.Entities.Projectiles;
using ShootyTheShape.Managers;
using ShootyTheShape.Services.Audio;
using ShootyTheShape.Services.Content;
using ShootyTheShape.Services.Content.Enums;
using ShootyTheShape.Services.Input;
using ShootyTheShape.Services.Rendering;
using ShootyTheShape.Ship;
using ShootyTheShape.Ship.Hull;
using ShootyTheShape.Ship.Stats;

namespace ShootyTheShape.Entities.Player;

public class PlayerShip : Entity
{
	/// <summary>Facing up, to match how the ship is shown on board.</summary>
	private const float StartingOrientation = -MathHelper.PiOver2;

	private const int InvulnerableFramesAfterHit = 60;
	private const int DestructionFrames = 60;
	private const int FlickerFrames = 5;
	private const int ShieldFlashFrames = 20;
	private const float ShieldDiameter = 110;

	private static PlayerShip instance;
	public static PlayerShip Instance
	{
		get
		{
			return instance ?? throw new InvalidOperationException("The player ship must be created during game startup.");
		}
	}

	public static PlayerShip Create(
		IContentService contentService,
		IAudioService audioService,
		IRenderService renderService,
		IInputService inputService,
		IShipStats shipStats,
		ShipHull hull,
		ShipDefences defences)
	{
		if (instance == null)
		{
			instance = new PlayerShip(contentService, audioService, renderService, inputService, shipStats, hull, defences);
		}

		return instance;
	}

	const int cooldownFrames = 10;
	int cooldownRemaining = 0;
	int invulnerabilityTimer = 0;
	public bool IsInvulnerable = false;

	int destructionFramesRemaining = 0;
	int shieldFlashFramesRemaining = 0;

	public ShipDefences Defences { get; }
	public bool IsDead { get { return Defences.IsDestroyed; } }

	/// <summary>Whether the ship was destroyed long enough ago for the player to have seen it happen.</summary>
	public bool IsLost { get { return IsDead && destructionFramesRemaining <= 0; } }

	public bool IsShooting { get; set; }

	static Random rand = new Random();

	private IInputService _inputService { get; }
	private IShipStats _shipStats { get; }
	private ShipHull _hull { get; }
	private ShipMovement _movement { get; }
	private MotionTrail _trail { get; } = new MotionTrail();

	/// <summary>How far the dash has recharged, where 1 is ready to use.</summary>
	public float DashCharge => _movement.DashCharge;

	public Quaternion AimQuaternion;

	private Weapon _primaryWeapon { get; }
	private Weapon _secondaryWeapon { get; }

	private PlayerShip(
		IContentService contentService,
		IAudioService audioService,
		IRenderService renderService,
		IInputService inputService,
		IShipStats shipStats,
		ShipHull hull,
		ShipDefences defences)
		: base(contentService, audioService, renderService)
	{
		_inputService = inputService;
		_shipStats = shipStats;
		_hull = hull;
		Defences = defences;
		_movement = new ShipMovement(this);

		_hull.Changed += PaintHull;
		PaintHull();
		Position = GameRoot.ArenaSize / 2;
		Radius = 10;
		Orientation = StartingOrientation;

		_primaryWeapon = new BasicShot(this, contentService, audioService, renderService, inputService, shipStats, 1, 1, 1, 1);
		_secondaryWeapon = new HomingPlasmaBurstCannon(this, contentService, audioService, renderService, inputService, shipStats, 1, 1, 1, 1);
	}

	private void PaintHull()
	{
		texture?.Dispose();
		texture = contentService.CreateTexture(HullPainter.TextureSize, HullPainter.Paint(_hull.Bricks));
	}

	public override void Update()
	{
		if (IsDead)
		{
			--destructionFramesRemaining;
			return;
		}

		Defences.Update();

		if (shieldFlashFramesRemaining > 0)
		{
			--shieldFlashFramesRemaining;
		}

		if (invulnerabilityTimer > 0)
		{
			--invulnerabilityTimer;
		}
		else
		{
			IsInvulnerable = false;
		}

		MoveShip();
		CheckShooting();
		ApplyWeaponCooldowns();
	}

	private void MoveShip()
	{
		var controls = new ShipControls(
			_inputService.GetThrottleInput(),
			_inputService.GetSteeringInput(),
			_inputService.Dash(),
			_inputService.Drift());

		_movement.Update(
			controls,
			_shipStats.GetMultiplier(StatType.ShipSpeed),
			_shipStats.GetMultiplier(StatType.ShipHandling));
		_trail.Update(this, _movement.IsDashing || _movement.IsDrifting);

		Position += Velocity;
		Position = GameRoot.ClampToArena(Position, Size / 2);
	}

	private void ApplyWeaponCooldowns()
	{
		_primaryWeapon.ApplyCooldowns();
		_secondaryWeapon.ApplyCooldowns();
	}

	public void CheckShooting()
	{
		if (_inputService.PrimaryFire())
		{
			if (cooldownRemaining <= 0)
			{
				_primaryWeapon.Fire();
			}
			return;
		}

		if (_inputService.SecondaryFire())
		{
			Vector2 aim = _inputService.GetAimDirection();
			if (aim.LengthSquared() > 0 && cooldownRemaining <= 0)
			{
				_secondaryWeapon.Fire();
			}
			return;
		}
	}

	public void Shoot(Vector2 aim)
	{
		cooldownRemaining = cooldownFrames;
		float aimAngle = aim.ToAngle();
		Quaternion aimQuat = Quaternion.CreateFromYawPitchRoll(0, 0, aimAngle);

		float randomSpread = rand.NextFloat(-0.04f, 0.04f) + rand.NextFloat(-0.04f, 0.04f);
		Vector2 velocity = 11f * new Vector2((float)Math.Cos(aimAngle + randomSpread), (float)Math.Sin(aimAngle + randomSpread));

		Vector2 offset = Vector2.Transform(new Vector2(35, -8), aimQuat);
		EntityManager.Add(new WeaponFire(Position + offset, velocity, contentService, audioService, renderService));

		offset = Vector2.Transform(new Vector2(35, 8), aimQuat);
		EntityManager.Add(new WeaponFire(Position + offset, velocity, contentService, audioService, renderService));

		audioService.PlayShotSfx();
	}

	public override void Draw()
	{
		if (IsDead)
		{
			return;
		}

		_trail.Draw(DrawAfterImage);

		if (invulnerabilityTimer / FlickerFrames % 2 == 0)
		{
			base.Draw();
		}

		if (shieldFlashFramesRemaining > 0)
		{
			DrawShield((float)shieldFlashFramesRemaining / ShieldFlashFrames);
		}
	}

	private void DrawShield(float opacity)
	{
		Texture2D ring = contentService.GetPlaceholderTexture(PlaceholderShape.Ring);
		var origin = new Vector2(ring.Width, ring.Height) / 2;
		renderService.DrawWorld(ring, Position, null, Color.DeepSkyBlue * opacity, 0, origin, ShieldDiameter / ring.Width, 0, 0);
	}

	private void DrawAfterImage(Vector2 position, float orientation, float opacity)
	{
		renderService.DrawWorld(texture, position, null, Color.CornflowerBlue * opacity, orientation, Size / 2f, scale, 0, 0);
	}

	/// <summary>Hits the ship, which then can't be hit again for a moment.</summary>
	public void TakeDamage(float damage)
	{
		if (IsDead || IsInvulnerable)
		{
			return;
		}

		if (Defences.Shield > 0)
		{
			shieldFlashFramesRemaining = ShieldFlashFrames;
		}

		Defences.TakeDamage(damage);

		if (IsDead)
		{
			destructionFramesRemaining = DestructionFrames;
			_movement.Reset();
			_trail.Clear();
			audioService.PlayExplosionSfx();
			return;
		}

		IsInvulnerable = true;
		invulnerabilityTimer = InvulnerableFramesAfterHit;
	}

	/// <summary>Moves the ship somewhere new and stops everything it was doing. Its defences are unaffected.</summary>
	public void Reset(Vector2 position)
	{
		Position = position;
		Orientation = StartingOrientation;
		_movement.Reset();
		_trail.Clear();
		destructionFramesRemaining = 0;
		shieldFlashFramesRemaining = 0;
		invulnerabilityTimer = 0;
		IsInvulnerable = false;
	}
}
