using System.Numerics;
using Content.Shared.Movement.Pulling.Components;
using Content.Shared.Movement.Pulling.Systems;
using Content.Shared.Projectiles;
using Robust.Shared.Map;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Systems;

namespace Content.Shared._Horizon.SeamlessPortal;

/// <summary>
/// Moves entities crossing a <see cref="SeamlessPortalComponent"/> opening to the same spot of the linked opening,
/// keeping their velocity and rotation relative to the openings, so walking through looks like walking through a doorway.
/// </summary>
/// <remarks>
/// The mapping between two openings A and B is a rigid transform:
/// <c>T(x) = q + R(s - r) * (x - p)</c> with p, r and q, s being the world position and rotation of A and B.
/// Whatever is on one side of A continues on the same side of B.
/// </remarks>
public abstract class SharedSeamlessPortalSystem : EntitySystem
{
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly SharedPhysicsSystem _physics = default!;
    [Dependency] private readonly PullingSystem _pulling = default!;

    /// <summary>
    /// Biggest distance between the two markers of an opening, in tiles.
    /// </summary>
    public const float MaxWidth = 10f;

    /// <summary>
    /// How far from the opening line entities are tracked, in tiles.
    /// Has to be bigger than the distance anything travels in one tick to not tunnel through.
    /// </summary>
    public const float TrackDepth = 1.5f;

    private readonly HashSet<EntityUid> _nearby = new();
    private readonly HashSet<EntityUid> _seen = new();
    private readonly List<EntityUid> _toRemove = new();

    private EntityQuery<PhysicsComponent> _physicsQuery;
    private EntityQuery<SeamlessPortalTravelerComponent> _travelerQuery;
    private EntityQuery<SeamlessPortalComponent> _portalQuery;

    public override void Initialize()
    {
        base.Initialize();

        _physicsQuery = GetEntityQuery<PhysicsComponent>();
        _travelerQuery = GetEntityQuery<SeamlessPortalTravelerComponent>();
        _portalQuery = GetEntityQuery<SeamlessPortalComponent>();
    }

    /// <summary>
    /// Whether this side of the network should move the entity. The server moves everything,
    /// the client only predicts what it controls.
    /// </summary>
    protected abstract bool ShouldProcess(EntityUid uid);

    protected virtual void LogTeleport(EntityUid portal, EntityUid subject, MapCoordinates source, MapCoordinates target)
    {
    }

    #region Math

    /// <summary>
    /// Transforms world positions near <paramref name="from"/> into world positions near <paramref name="to"/>.
    /// </summary>
    /// <returns>The matrix and the rotation delta between the openings.</returns>
    public (Matrix3x2 Matrix, Angle Delta) GetPortalTransform(EntityUid from, EntityUid to)
    {
        var (p, r) = _transform.GetWorldPositionRotation(from);
        var (q, s) = _transform.GetWorldPositionRotation(to);
        var delta = s - r;

        // x -> q + R(delta) * (x - p)
        var matrix = Matrix3x2.CreateTranslation(-p)
                     * Matrix3x2.CreateRotation((float) delta.Theta)
                     * Matrix3x2.CreateTranslation(q);

        return (matrix, delta);
    }

    /// <summary>
    /// Position in the frame of the opening: X along the opening, Y away from it.
    /// </summary>
    public Vector2 ToLocal(EntityUid portal, Vector2 worldPos)
    {
        var (p, r) = _transform.GetWorldPositionRotation(portal);
        return (-r).RotateVec(worldPos - p);
    }

    /// <summary>
    /// World positions of both ends of the opening.
    /// </summary>
    public (Vector2 Start, Vector2 End) GetEnds(Entity<SeamlessPortalComponent> portal)
    {
        var (p, r) = _transform.GetWorldPositionRotation(portal);
        var along = r.RotateVec(new Vector2(portal.Comp.HalfWidth, 0f));
        return (p - along, p + along);
    }

    /// <summary>
    /// Whether the opening is linked to another existing opening on a valid map.
    /// </summary>
    public bool TryGetLinked(Entity<SeamlessPortalComponent> portal, out Entity<SeamlessPortalComponent> linked)
    {
        linked = default;

        if (portal.Comp.Linked is not { } other
            || !_portalQuery.TryComp(other, out var otherComp)
            || TerminatingOrDeleted(other)
            || Transform(other).MapID == MapId.Nullspace
            || Transform(portal).MapID == MapId.Nullspace)
            return false;

        linked = (other, otherComp);
        return true;
    }

    #endregion

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        _seen.Clear();

        var query = EntityQueryEnumerator<SeamlessPortalComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var portal, out var xform))
        {
            if (xform.MapID == MapId.Nullspace)
                continue;

            UpdatePortal((uid, portal, xform));
        }

        // Forget about everything that walked away from its portal.
        _toRemove.Clear();
        var travelers = EntityQueryEnumerator<SeamlessPortalTravelerComponent>();
        while (travelers.MoveNext(out var uid, out _))
        {
            if (!_seen.Contains(uid) && ShouldProcess(uid))
                _toRemove.Add(uid);
        }

        foreach (var uid in _toRemove)
        {
            RemComp<SeamlessPortalTravelerComponent>(uid);
        }
    }

    private void UpdatePortal(Entity<SeamlessPortalComponent, TransformComponent> ent)
    {
        var (uid, portal, xform) = ent;

        var (p, r) = _transform.GetWorldPositionRotation(xform);
        var box = new Box2Rotated(
            Box2.CenteredAround(p, new Vector2(portal.HalfWidth + 1f, TrackDepth) * 2f),
            r,
            p);

        _nearby.Clear();
        _lookup.GetEntitiesIntersecting(xform.MapID, box.CalcBoundingBox(), _nearby, LookupFlags.Dynamic | LookupFlags.Sundries);

        TryGetLinked((uid, portal), out var linked);

        foreach (var subject in _nearby)
        {
            if (subject == uid
                || _seen.Contains(subject)
                || !ShouldProcess(subject)
                || !_physicsQuery.TryComp(subject, out var body)
                || body.BodyType == BodyType.Static)
                continue;

            var subjectXform = Transform(subject);
            if (subjectXform.Anchored)
                continue;

            var local = (-r).RotateVec(_transform.GetWorldPosition(subjectXform) - p);
            if (MathF.Abs(local.Y) > TrackDepth || MathF.Abs(local.X) > portal.HalfWidth + 1f)
                continue;

            _seen.Add(subject);

            var side = (sbyte) (local.Y >= 0f ? 1 : -1);

            if (!_travelerQuery.TryComp(subject, out var traveler) || traveler.Portal != uid)
            {
                SetTraveler(subject, uid, side, false);
                continue;
            }

            if (traveler.Side == side)
                continue;

            // Crossed the line. Only teleport if it went through the opening itself, not around its ends.
            if (traveler.Suppressed || linked.Owner == default || MathF.Abs(local.X) > portal.HalfWidth)
            {
                SetTraveler(subject, uid, side, traveler.Suppressed);
                continue;
            }

            Teleport((uid, portal), linked, subject);
        }
    }

    private void SetTraveler(EntityUid subject, EntityUid portal, sbyte side, bool suppressed)
    {
        var traveler = EnsureComp<SeamlessPortalTravelerComponent>(subject);
        if (traveler.Portal == portal && traveler.Side == side && traveler.Suppressed == suppressed)
            return;

        traveler.Portal = portal;
        traveler.Side = side;
        traveler.Suppressed = suppressed;
        Dirty(subject, traveler);
    }

    /// <summary>
    /// Moves <paramref name="subject"/> (and whatever it pulls) through the opening.
    /// </summary>
    public void Teleport(Entity<SeamlessPortalComponent> from, Entity<SeamlessPortalComponent> to, EntityUid subject)
    {
        var (matrix, delta) = GetPortalTransform(from, to);

        // Whatever is pulled by or pulling the subject goes with it, so the pull isn't stretched across the portal.
        EntityUid? partner = null;
        EntityUid? pulledUid = null;
        PullableComponent? pullable = null;
        if (TryComp<PullerComponent>(subject, out var puller) && puller.Pulling is { } pulling)
        {
            partner = pulling;
            pulledUid = pulling;
            TryComp(pulling, out pullable);
        }
        else if (TryComp<PullableComponent>(subject, out var subjectPullable) && subjectPullable.Puller is { } pullerUid)
        {
            partner = pullerUid;
            pulledUid = subject;
            pullable = subjectPullable;
        }

        if (partner != null && !ShouldProcess(partner.Value))
            partner = null;

        var sameMap = Transform(from).MapID == Transform(to).MapID;
        var pullerOf = pulledUid == subject ? partner : subject;

        // Joints don't survive a map change, re-pull on the other side.
        var repull = false;
        if (pullable != null && pulledUid != null && (!sameMap || partner == null))
        {
            _pulling.TryStopPull(pulledUid.Value, pullable);
            repull = partner != null;
        }

        MoveThrough(from, to, subject, matrix, delta, false);

        if (partner == null)
            return;

        MoveThrough(from, to, partner.Value, matrix, delta, true);

        if (repull && pullerOf != null && pulledUid != null)
            _pulling.TryStartPull(pullerOf.Value, pulledUid.Value);
    }

    private void MoveThrough(EntityUid from, EntityUid to, EntityUid subject, Matrix3x2 matrix, Angle delta, bool suppressed)
    {
        var xform = Transform(subject);
        var (worldPos, worldRot) = _transform.GetWorldPositionRotation(xform);
        var source = new MapCoordinates(worldPos, xform.MapID);
        var oldParentRot = _transform.GetWorldRotation(xform.ParentUid);

        _physicsQuery.TryComp(subject, out var body);
        var velocity = body?.LinearVelocity ?? Vector2.Zero;

        // Bullets that went through the portal can hit whoever fired them, so they don't pile up between two portals.
        if (TryComp<ProjectileComponent>(subject, out var projectile))
            projectile.IgnoreShooter = false;

        var target = new MapCoordinates(Vector2.Transform(worldPos, matrix), Transform(to).MapID);
        _transform.SetMapCoordinates(subject, target);
        _transform.SetWorldRotation(subject, worldRot + delta);

        if (body != null)
        {
            // Velocity is relative to the parent, keep it the same relative to the openings.
            var newParentRot = _transform.GetWorldRotation(Transform(subject).ParentUid);
            var worldVelocity = (oldParentRot + delta).RotateVec(velocity);
            _physics.SetLinearVelocity(subject, (-newParentRot).RotateVec(worldVelocity), body: body);
        }

        var local = ToLocal(to, target.Position);
        SetTraveler(subject, to, (sbyte) (local.Y >= 0f ? 1 : -1), suppressed);
        _seen.Add(subject);

        LogTeleport(from, subject, source, target);
    }
}
