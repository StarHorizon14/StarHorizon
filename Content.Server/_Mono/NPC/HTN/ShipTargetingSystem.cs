using Content.Server._Mono.FireControl;
// using Content.Server._Mono.Projectiles.TargetSeeking; // StarHorizon: not in this fork
using Content.Server._WG.BoardingAction; // WOLFGATE(BoardingAction)
// using Content.Server._WG.ShipMissiles; // WG-PORT(ShipMissiles)
using Content.Shared._WG.Performance; // WOLFGATE(Performance)
// using Content.Shared.Weapons.Hitscan.Components; // StarHorizon: this engine has no hitscan components
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Ranged.Systems;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Timing; // WOLFGATE(Performance)
using System.Numerics;

namespace Content.Server._Mono.NPC.HTN;

public sealed partial class ShipTargetingSystem : EntitySystem
{
    // WOLFGATE(Performance): how often a ship's guns are aimed; a shot attempt lasts 0.2 s, so they keep firing between
    public const int WGAimPeriod = 2;
    [Dependency] private IGameTiming _wgTiming = default!;

    [Dependency] private EntityLookupSystem _lookup = default!;
    [Dependency] private FireControlSystem _cannon = default!;
    [Dependency] private SharedGunSystem _gun = default!;
    [Dependency] private SharedPhysicsSystem _physics = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    // [Dependency] private TargetSeekingSystem _seeking = default!; // StarHorizon: not in this fork
    [Dependency] private WGHackHarpoonSystem _wgHack = default!; // WOLFGATE(BoardingAction)

    // StarHorizon: engine v268 cannot inject entity queries
    private EntityQuery<GunComponent> _gunQuery;
    private EntityQuery<PhysicsComponent> _physQuery;

    private HashSet<Entity<FireControllableComponent>> _cannons = new();

    public override void Initialize()
    {
        base.Initialize();
        _gunQuery = GetEntityQuery<GunComponent>();
        _physQuery = GetEntityQuery<PhysicsComponent>();
    }

    // have to use this because RT's is broken and unusable for navigation
    // another algorithm stolen from myself from orbitfight
    public Angle ShortestAngleDistance(Angle from, Angle to)
    {
        var diff = (to - from) % Math.Tau;
        return diff + Math.Tau * (diff < -Math.PI ? 1 : diff > Math.PI ? -1 : 0);
    }

    public override void Update(float frameTime)
    {
        frameTime *= WGAimPeriod; // WOLFGATE(Performance): each turn covers the whole period
        var query = EntityQueryEnumerator<ShipTargetingComponent>();

        while (query.MoveNext(out var uid, out var comp))
        {
            // WOLFGATE(Performance): each ship aims on its own tick of the period
            if (!WGTickSpread.Due(uid, _wgTiming.CurTick, WGAimPeriod))
                continue;

            var pilotXform = Transform(uid);

            var shipUid = pilotXform.GridUid;

            var target = comp.Target;
            var targetUid = target.EntityId; // if we have a target try to lead it

            if (shipUid == null
                || TerminatingOrDeleted(targetUid)
                || !_physQuery.TryComp(shipUid, out var shipBody)
                || !TryComp<MapGridComponent>(shipUid, out var shipGrid)
            )
                continue;

            var targetGrid = Transform(targetUid).GridUid;

            // WOLFGATE(BoardingAction): an NPC's guns go silent on a ship it is locked out of.
            if (targetGrid is { } wgTarget && _wgHack.IsLockedOut(shipUid, wgTarget))
                continue;

            var shipXform = Transform(shipUid.Value);

            var mapTarget = _transform.ToMapCoordinates(target);
            var shipPos = _transform.GetMapCoordinates(shipXform);

            // we or target might just be in FTL so don't count us as finished
            if (mapTarget.MapId != shipPos.MapId)
                continue;

            var linVel = shipBody.LinearVelocity;
            var targetVel = targetGrid == null ? _physics.GetMapLinearVelocity(targetUid) : _physics.GetMapLinearVelocity(targetGrid.Value);
            var leadingAccuracy = targetGrid == null ? comp.OffgridLeadingAccuracy : comp.LeadingAccuracy;
            var leadBy = 1f - MathF.Pow(1f - leadingAccuracy, frameTime);
            comp.CurrentLeadingVelocity = Vector2.Lerp(comp.CurrentLeadingVelocity, targetVel, leadBy);

            comp.WeaponCheckAccum -= frameTime;
            if (comp.WeaponCheckAccum < 0f)
            {
                comp.Cannons.Clear();
                _lookup.GetLocalEntitiesIntersecting(shipUid.Value, shipGrid.LocalAABB, _cannons);
                foreach (var cannon in _cannons)
                    comp.Cannons.Add(cannon);
                _cannons.Clear();
                comp.WeaponCheckAccum += comp.WeaponCheckSpacing;
            }

            FireWeapons(shipUid.Value, comp.Cannons, mapTarget, linVel, comp.CurrentLeadingVelocity, uid); // WOLFGATE(NpcCrew): preserve the controller for autonomous cannon damage.
        }
    }

    public void FireWeapons(EntityUid shipUid, List<EntityUid> cannons, MapCoordinates destMapPos, Vector2 ourVel, Vector2 otherVel, EntityUid? user = null) // WOLFGATE(NpcCrew): carry the NPC controlling this burst; public so a gunner can lay part of the guns on a second target.
    {
        var shipXform = Transform(shipUid);
        if (!_physQuery.TryComp(shipUid, out var shipBody))
            return;

        if (!CanFireWeapons(shipUid)) // StarHorizon: this fork's FireControlSystem has no CanFireWeapons
            return;

        var shipAngVel = shipBody.AngularVelocity;
        var shipCenter = shipBody.LocalCenter;

        foreach (var uid in cannons)
        {
            if (TerminatingOrDeleted(uid))
                continue;

            var gXform = Transform(uid);

            if (!gXform.Anchored || !_gunQuery.TryComp(uid, out var gun))
                continue;

            var hitTime = 0f;
            var leadBy = Vector2.Zero;
            // StarHorizon: Wolfgate reads the next round's prototype for hitscan range, seeking missiles and despawn time;
            // this fork's gun system has none of that, so every gun is led as a plain projectile at the gun's speed.
            {
                var gunToDestVec = destMapPos.Position - _transform.GetWorldPosition(gXform);
                var centerToGunVec = gXform.LocalPosition - shipBody.LocalCenter;
                // rotate 90deg left
                var gunAngVel = new Vector2(-centerToGunVec.Y, centerToGunVec.X) * shipAngVel;
                gunAngVel = shipXform.LocalRotation.RotateVec(gunAngVel);
                leadBy = otherVel - ourVel - gunAngVel;

                var gunToDestDir = NormalizedOrZero(gunToDestVec);
                var projVel = gun.ProjectileSpeedModified;
                var normVel = gunToDestDir * Vector2.Dot(leadBy, gunToDestDir);
                var tgVel = leadBy - normVel;
                // going too fast to the side, we can't possibly hit it
                if (tgVel.Length() > projVel)
                    continue;

                var normTarget = gunToDestDir * MathF.Sqrt(projVel * projVel - tgVel.LengthSquared());
                // going too fast away, we can't hit it
                if (Vector2.Dot(normTarget, normVel) > 0f && normVel.Length() > normTarget.Length())
                    continue;

                var approachVel = (normTarget - normVel).Length();
                hitTime = gunToDestVec.Length() / approachVel;
            }

            var targetMapPos = destMapPos.Offset(leadBy * hitTime);

            // WOLFGATE(Drones) START: a drone holds fire while its carrier or a friendly ship is in the line
            if (WGDroneHoldsFire(user, uid, targetMapPos))
                continue;
            // WOLFGATE END

            // WOLFGATE(NpcCrew): attribute crew bursts without changing the muzzle. A crew needs no gunnery server, as in
            // Wolfgate; StarHorizon's own NPC ships keep needing one.
            _cannon.AttemptFire(uid, user ?? uid, _transform.ToCoordinates(targetMapPos),
                noServer: HasComp<Content.Server._WG.NpcCrew.Components.WGCrewComponent>(user));
        }
    }

    /// <summary>
    /// StarHorizon: Wolfgate's FireControlSystem.CanFireWeapons. No guns fire in FTL, from a grid whose artillery is
    /// disabled, or on an expedition.
    /// </summary>
    public bool CanFireWeapons(EntityUid grid)
    {
        if (TerminatingOrDeleted(grid)
            || HasComp<Content.Shared.Shuttles.Components.FTLComponent>(grid)
            || HasComp<Content.Server._Mono.SpaceArtillery.SpaceArtilleryDisabledGridComponent>(grid))
            return false;

        var gridXform = Transform(grid);
        return gridXform.MapUid == null
            || !HasComp<Content.Server.Salvage.Expeditions.SalvageExpeditionComponent>(gridXform.MapUid.Value);
    }

    public Vector2 NormalizedOrZero(Vector2 vec)
    {
        return vec.LengthSquared() == 0 ? Vector2.Zero : vec.Normalized();
    }

    /// <summary>
    /// Adds the AI to the steering system to move towards a specific target.
    /// Returns null on failure.
    /// </summary>
    public ShipTargetingComponent? Target(Entity<ShipTargetingComponent?> ent, EntityCoordinates coordinates)
    {
        var xform = Transform(ent);
        var shipUid = xform.GridUid;

        if (!Resolve(ent, ref ent.Comp, false))
            ent.Comp = AddComp<ShipTargetingComponent>(ent);

        ent.Comp.Target = coordinates;

        return ent.Comp;
    }

    /// <summary>
    /// Stops the steering behavior for the AI and cleans up.
    /// </summary>
    public void Stop(Entity<ShipTargetingComponent?> ent)
    {
        if (!Resolve(ent, ref ent.Comp, false))
            return;

        RemComp<ShipTargetingComponent>(ent);
    }
}
