using System.Numerics;
using Content.Shared._Horizon.SeamlessPortal;
using Content.Shared.Administration.Logs;
using Content.Shared.Database;
using Content.Shared.Ghost;
using Content.Shared.Mind.Components;
using Robust.Server.GameObjects;
using Robust.Server.Player;
using Robust.Shared.Enums;
using Robust.Shared.Map;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._Horizon.SeamlessPortal;

/// <summary>
/// Builds seamless portal openings out of <see cref="SeamlessPortalMarkerComponent"/> pairs, links them together
/// and makes sure players near an opening receive the area around the other one, so they can see through it.
/// </summary>
public sealed class SeamlessPortalSystem : SharedSeamlessPortalSystem
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly ISharedAdminLogManager _adminLogger = default!;
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly ViewSubscriberSystem _viewSubscriber = default!;

    public static readonly EntProtoId PortalPrototype = "SeamlessPortal";

    /// <summary>
    /// Players closer than this to an opening get the area around the linked opening.
    /// </summary>
    public const float ViewRange = 24f;

    private static readonly TimeSpan UpdateInterval = TimeSpan.FromSeconds(0.5);
    private TimeSpan _nextUpdate;

    private readonly Dictionary<ICommonSession, HashSet<EntityUid>> _subscriptions = new();
    private readonly HashSet<Entity<SeamlessPortalComponent>> _portals = new();
    private readonly HashSet<EntityUid> _wanted = new();
    private readonly List<EntityUid> _toRemove = new();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<SeamlessPortalMarkerComponent, MapInitEvent>(OnMarkerMapInit);
        SubscribeLocalEvent<SeamlessPortalMarkerComponent, ComponentShutdown>(OnMarkerShutdown);
        SubscribeLocalEvent<SeamlessPortalComponent, ComponentShutdown>(OnPortalShutdown);

        _player.PlayerStatusChanged += OnPlayerStatusChanged;
    }

    public override void Shutdown()
    {
        base.Shutdown();

        _player.PlayerStatusChanged -= OnPlayerStatusChanged;
    }

    protected override bool ShouldProcess(EntityUid uid)
    {
        return true;
    }

    protected override void GetSubjects(MapId map, Box2 bounds, HashSet<EntityUid> subjects)
    {
        // Sensors too: ghosts and projectiles have only non-hard fixtures.
        _lookup.GetEntitiesIntersecting(map, bounds, subjects, LookupFlags.Dynamic | LookupFlags.Sundries | LookupFlags.Sensors);
    }

    protected override void OnTeleported(EntityUid from, EntityUid to, EntityUid subject, MapCoordinates source, MapCoordinates target)
    {
        if (HasComp<MindContainerComponent>(subject) && !HasComp<GhostComponent>(subject))
            _adminLogger.Add(LogType.Teleport, LogImpact.Low, $"{ToPrettyString(subject):player} went through seamless portal {ToPrettyString(from)} from {source} to {target}");

        // The area left behind has to stay visible through the portal right away, not only on the next update,
        // or it would vanish from the view back for a moment.
        if (TryComp<ActorComponent>(subject, out var actor))
            UpdateSession(actor.PlayerSession);
    }

    #region Building

    private void OnMarkerMapInit(Entity<SeamlessPortalMarkerComponent> ent, ref MapInitEvent args)
    {
        // Find the other end of this opening. It may not be initialized yet, then it will find us instead.
        var query = EntityQueryEnumerator<SeamlessPortalMarkerComponent>();
        while (query.MoveNext(out var uid, out var other))
        {
            if (uid == ent.Owner
                || other.Id != ent.Comp.Id
                || other.End == ent.Comp.End
                || other.Portal != null
                || !Initialized(uid)
                || MetaData(uid).EntityLifeStage < EntityLifeStage.MapInitialized
                || Transform(uid).ParentUid != Transform(ent).ParentUid
                || (Transform(uid).LocalPosition - Transform(ent).LocalPosition).LengthSquared() < 0.25f)
                continue;

            var (start, end) = ent.Comp.End == SeamlessPortalMarkerEnd.Start
                ? (ent.Owner, uid)
                : (uid, ent.Owner);

            var portal = CreateOpening(start, end, ent.Comp.Id, ent.Comp.Link);
            if (portal == null)
                return;

            ent.Comp.Portal = portal;
            other.Portal = portal;
            return;
        }
    }

    private void OnMarkerShutdown(Entity<SeamlessPortalMarkerComponent> ent, ref ComponentShutdown args)
    {
        if (ent.Comp.Portal is not { } portal)
            return;

        var query = EntityQueryEnumerator<SeamlessPortalMarkerComponent>();
        while (query.MoveNext(out _, out var other))
        {
            if (other.Portal == portal)
                other.Portal = null;
        }

        if (!TerminatingOrDeleted(portal))
            QueueDel(portal);
    }

    private void OnPortalShutdown(Entity<SeamlessPortalComponent> ent, ref ComponentShutdown args)
    {
        if (ent.Comp.Linked is not { } linked || !TryComp<SeamlessPortalComponent>(linked, out var other))
            return;

        if (other.Linked == ent.Owner)
        {
            other.Linked = null;
            Dirty(linked, other);
        }
    }

    /// <summary>
    /// Spawns an opening between the positions of <paramref name="start"/> and <paramref name="end"/>
    /// and links it to the opening named <paramref name="link"/>, if there is one.
    /// </summary>
    /// <returns>The opening, or null if the positions are not valid.</returns>
    public EntityUid? CreateOpening(EntityUid start, EntityUid end, string? id, string? link)
    {
        var startXform = Transform(start);
        var endXform = Transform(end);

        if (startXform.MapID == MapId.Nullspace || startXform.ParentUid != endXform.ParentUid)
        {
            Log.Error($"Seamless portal {id}: {ToPrettyString(start)} and {ToPrettyString(end)} have to be on the same grid.");
            return null;
        }

        var a = startXform.LocalPosition;
        var b = endXform.LocalPosition;
        var length = (b - a).Length();

        if (length < 0.5f || length > MaxWidth + 0.01f)
        {
            Log.Error($"Seamless portal {id}: {ToPrettyString(start)} and {ToPrettyString(end)} are {length} tiles apart, has to be between 0.5 and {MaxWidth}.");
            return null;
        }

        var portal = Spawn(PortalPrototype, new EntityCoordinates(startXform.ParentUid, (a + b) / 2f));
        _transform.SetLocalRotation(portal, new Angle(MathF.Atan2(b.Y - a.Y, b.X - a.X)));

        var comp = EnsureComp<SeamlessPortalComponent>(portal);
        comp.HalfWidth = length / 2f;
        comp.PortalId = id;
        comp.LinkId = link;
        Dirty(portal, comp);

        if (link != null)
        {
            var query = EntityQueryEnumerator<SeamlessPortalComponent>();
            while (query.MoveNext(out var uid, out var other))
            {
                if (uid == portal || other.PortalId != link)
                    continue;

                Link((portal, comp), (uid, other));
                break;
            }
        }

        return portal;
    }

    /// <summary>
    /// Links two openings to each other, unlinking whatever they were linked to before.
    /// </summary>
    public void Link(Entity<SeamlessPortalComponent> a, Entity<SeamlessPortalComponent> b)
    {
        Unlink(a);
        Unlink(b);

        a.Comp.Linked = b;
        b.Comp.Linked = a;
        Dirty(a);
        Dirty(b);
    }

    public void Unlink(Entity<SeamlessPortalComponent> ent)
    {
        if (ent.Comp.Linked is { } old && TryComp<SeamlessPortalComponent>(old, out var oldComp) && oldComp.Linked == ent.Owner)
        {
            oldComp.Linked = null;
            Dirty(old, oldComp);
        }

        ent.Comp.Linked = null;
        Dirty(ent);
    }

    #endregion

    #region View subscriptions

    private void OnPlayerStatusChanged(object? sender, SessionStatusEventArgs e)
    {
        if (e.NewStatus != SessionStatus.Disconnected)
            return;

        // The player manager already drops all view subscriptions of a disconnected session.
        _subscriptions.Remove(e.Session);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_timing.CurTime < _nextUpdate)
            return;

        _nextUpdate = _timing.CurTime + UpdateInterval;

        foreach (var session in _player.Sessions)
        {
            UpdateSession(session);
        }
    }

    private void UpdateSession(ICommonSession session)
    {
        _wanted.Clear();

        if (session.Status == SessionStatus.InGame && session.AttachedEntity is { } attached)
        {
            var coords = _transform.GetMapCoordinates(attached);

            _portals.Clear();
            _lookup.GetEntitiesInRange(coords, ViewRange, _portals);

            foreach (var portal in _portals)
            {
                if (portal.Comp.Linked is { } linked && !TerminatingOrDeleted(linked))
                    _wanted.Add(linked);
            }
        }

        if (!_subscriptions.TryGetValue(session, out var current))
        {
            if (_wanted.Count == 0)
                return;

            current = new HashSet<EntityUid>();
            _subscriptions[session] = current;
        }

        _toRemove.Clear();
        foreach (var target in current)
        {
            if (!_wanted.Contains(target))
                _toRemove.Add(target);
        }

        foreach (var target in _toRemove)
        {
            current.Remove(target);

            if (!TerminatingOrDeleted(target))
                _viewSubscriber.RemoveViewSubscriber(target, session);
        }

        foreach (var target in _wanted)
        {
            if (current.Add(target))
                _viewSubscriber.AddViewSubscriber(target, session);
        }

        if (current.Count == 0)
            _subscriptions.Remove(session);
    }

    #endregion
}
