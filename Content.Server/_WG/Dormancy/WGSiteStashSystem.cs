using System.Numerics;
using Content.Server._Horizon.ExpeditionWaves;
using Content.Server.Atmos.Components;
using Content.Server.NPC.HTN;
using Content.Server.Power.Components;
using Content.Shared._WG.CCVar;
using Content.Shared._WG.Vehicles.Core;
using Content.Shared.Mind.Components;
using Robust.Shared;
using Robust.Shared.Configuration;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Player;
using Robust.Shared.Timing;

namespace Content.Server._WG.Dormancy;

/// <summary>
/// Pauses the NPCs and camp ships of a map with a biome where they stand while nobody is near, and wakes them before
/// anyone can see them. A paused entity keeps everything about it, its NPCs' memories included, and costs nothing a
/// tick; waking it is cheap, so a site is never seen half there.
/// </summary>
public sealed partial class WGSiteStashSystem : EntitySystem
{
    [Dependency] private IConfigurationManager _cfg = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private MetaDataSystem _meta = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private SharedPhysicsSystem _physics = default!;
    [Dependency] private WGDormancySystem _dormancy = default!;

    /// <summary>SharedBiomeSystem.ChunkSize, which is protected.</summary>
    private const int BiomeChunk = 8;

    /// <summary>Entities paused or woken between two looks at the clock.</summary>
    private const int Slice = 32;

    private static readonly TimeSpan EvaluateEvery = TimeSpan.FromSeconds(0.25);
    private static readonly TimeSpan SweepEvery = TimeSpan.FromSeconds(60);

    private readonly List<WGStashRegion> _regions = new();
    private readonly List<WGStashRegion> _work = new();
    private readonly List<EntityUid> _tree = new();
    private readonly System.Diagnostics.Stopwatch _watch = new();
    private TimeSpan _nextEvaluate;

    private bool _enabled;
    private float _idle;
    private float _restoreRange;
    private float _stashRange;
    private float _budget;
    private float _pvsRange;

    private EntityQuery<TransformComponent> _xformQuery;
    private EntityQuery<MetaDataComponent> _metaQuery;
    private EntityQuery<PhysicsComponent> _physicsQuery;

    /// <summary>Awake bodies put to sleep before being paused, since the round began.</summary>
    public int BodiesSlept;

    /// <summary>Every region being watched, for tests and the admin.</summary>
    public IReadOnlyList<WGStashRegion> Regions => _regions;

    /// <summary>The worst time one tick spent pausing and waking, since it was last reset.</summary>
    public double WorstTickMs;

    /// <summary>What the worst tick was doing: registering a world, waking, pausing or sweeping.</summary>
    public string WorstTickWork = string.Empty;

    private string _tickWork = string.Empty;

    public override void Initialize()
    {
        base.Initialize();

        _xformQuery = GetEntityQuery<TransformComponent>();
        _metaQuery = GetEntityQuery<MetaDataComponent>();
        _physicsQuery = GetEntityQuery<PhysicsComponent>();

        Subs.CVar(_cfg, DormancyCVars.SiteStash, OnEnabled, true);
        Subs.CVar(_cfg, DormancyCVars.SiteStashIdle, value => _idle = value, true);
        Subs.CVar(_cfg, DormancyCVars.SiteRestoreRange, value => _restoreRange = value, true);
        Subs.CVar(_cfg, DormancyCVars.SiteStashRange, value => _stashRange = value, true);
        Subs.CVar(_cfg, DormancyCVars.SiteStashBudget, value => _budget = value, true);
        Subs.CVar(_cfg, CVars.NetMaxUpdateRange, value => _pvsRange = value, true);
    }

    /// <summary>Turned off, everything paused wakes at once and nothing is watched any more.</summary>
    private void OnEnabled(bool enabled)
    {
        _enabled = enabled;
        if (enabled)
            return;

        foreach (var region in _regions)
        {
            WakeAll(region);
        }

        _regions.Clear();
        _cells.Clear();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (!_enabled)
            return;

        _watch.Restart();
        _tickWork = string.Empty;
        if (_timing.CurTime >= _nextEvaluate)
        {
            _nextEvaluate = _timing.CurTime + EvaluateEvery;
            RegisterCells();
            Evaluate();
        }

        DoWork();
        if (_watch.Elapsed.TotalMilliseconds > WorstTickMs)
        {
            WorstTickMs = _watch.Elapsed.TotalMilliseconds;
            WorstTickWork = _tickWork;
        }
    }

    /// <summary>Decides, from where everyone is, which regions to wake and which have been left alone long enough to pause.</summary>
    private void Evaluate()
    {
        var now = _timing.CurTime;
        for (var i = _regions.Count - 1; i >= 0; i--)
        {
            var region = _regions[i];
            if (TerminatingOrDeleted(region.Ground)
                || region.Hull is { } hull && (TerminatingOrDeleted(hull) || !Lies(hull, region.Ground))
                || _dormancy.PlanetOf(region.Ground) == null)
            {
                Forget(i);
                continue;
            }

            region.Distance = Nearest(region);
            switch (region.State)
            {
                case WGStashState.Awake:
                    if (region.Distance <= _stashRange)
                    {
                        region.IdleSince = null;
                        region.StashNow = false;
                    }
                    else if (region.StashNow || region.IdleSince is { } since && (now - since).TotalSeconds >= _idle)
                    {
                        region.State = WGStashState.Stashing;
                        region.Pending.Clear();
                        region.Paused.Clear();
                        region.Cursor = 0;
                        region.Gathered = false;
                    }
                    else
                    {
                        region.IdleSince ??= now;
                    }
                    break;
                case WGStashState.Stashing:
                case WGStashState.Stashed:
                    if (region.Distance <= _restoreRange)
                    {
                        region.State = WGStashState.Waking;
                        region.Pending.Clear();
                        region.Cursor = 0;
                    }
                    break;
            }
        }
    }

    /// <summary>Wakes regions nearest first, then pauses and sweeps, within the tick's budget.</summary>
    private void DoWork()
    {
        _work.Clear();
        foreach (var region in _regions)
        {
            if (region.State == WGStashState.Waking)
                _work.Add(region);
        }

        _work.Sort(static (a, b) => a.Distance.CompareTo(b.Distance));

        // Someone about to see a region gets all of it this tick, whatever it costs.
        var urgent = _pvsRange + BiomeChunk;
        foreach (var region in _work)
        {
            _tickWork += $" wake {region.Label};";
            var now = region.Distance <= urgent;
            while (region.Cursor < region.Paused.Count)
            {
                if (!now && OverBudget())
                    return;

                var end = Math.Min(region.Paused.Count, region.Cursor + Slice);
                for (; region.Cursor < end; region.Cursor++)
                {
                    Wake(region.Paused[region.Cursor]);
                }
            }

            region.State = WGStashState.Awake;
            region.Paused.Clear();
            region.Cursor = 0;
            region.IdleSince = null;
            region.StashNow = false;
        }

        foreach (var region in _regions)
        {
            if (region.State != WGStashState.Stashing)
                continue;

            if (OverBudget())
                return;

            _tickWork += $" pause {region.Label};";
            if (!region.Gathered)
            {
                Gather(region);
                region.Gathered = true;
            }

            while (region.Cursor < region.Pending.Count)
            {
                if (OverBudget())
                    return;

                var end = Math.Min(region.Pending.Count, region.Cursor + Slice);
                for (; region.Cursor < end; region.Cursor++)
                {
                    Pause(region, region.Pending[region.Cursor]);
                }
            }

            region.State = WGStashState.Stashed;
            region.Pending.Clear();
            region.Cursor = 0;
            region.NextSweep = _timing.CurTime + SweepEvery;
        }

        // Whatever has turned up in a paused region since, such as an event's spawn, is paused with it.
        foreach (var region in _regions)
        {
            if (region.State != WGStashState.Stashed || _timing.CurTime < region.NextSweep)
                continue;

            if (OverBudget())
                return;

            region.NextSweep = _timing.CurTime + SweepEvery;
            _tickWork += $" sweep {region.Label};";
            WakeStrays(region);
            Gather(region);
            foreach (var uid in region.Pending)
            {
                Pause(region, uid);
            }

            region.Pending.Clear();
        }
    }

    private bool OverBudget()
    {
        return _watch.Elapsed.TotalMilliseconds >= _budget;
    }

    /// <summary>Pauses one entity and remembers it; one paused already, by its map or anyone else, is left to them.</summary>
    private void Pause(WGStashRegion region, EntityUid uid)
    {
        if (!_metaQuery.TryComp(uid, out var meta) || meta.EntityLifeStage >= EntityLifeStage.Terminating || meta.EntityPaused)
            return;

        // Physics ignores pausing, so an awake body would keep its contacts in the solver forever.
        if (_physicsQuery.TryComp(uid, out var body) && body.Awake && !body.IgnorePaused)
        {
            _physics.SetAwake((uid, body), false);
            BodiesSlept++;
        }

        _meta.SetEntityPaused(uid, true, meta);
        region.Paused.Add(uid);
    }

    private void Wake(EntityUid uid)
    {
        if (_metaQuery.TryComp(uid, out var meta) && meta.EntityLifeStage < EntityLifeStage.Terminating)
            _meta.SetEntityPaused(uid, false, meta);
    }

    private void WakeAll(WGStashRegion region)
    {
        foreach (var uid in region.Paused)
        {
            Wake(uid);
        }

        region.Paused.Clear();
    }

    /// <summary>StarHorizon: wakes whatever was taken off the ground while it slept, such as by an admin.</summary>
    private void WakeStrays(WGStashRegion region)
    {
        for (var i = region.Paused.Count - 1; i >= 0; i--)
        {
            var uid = region.Paused[i];
            if (_xformQuery.TryComp(uid, out var xform) && xform.MapUid == region.Ground)
                continue;

            Wake(uid);
            region.Paused.RemoveAt(i);
        }
    }

    /// <summary>
    /// Lists what a region pauses, with what each holds: a camp's ship whole, or the NPCs standing in a square of open
    /// world. Bodies without an AI, such as a player's, and anything built there are left alone.
    /// </summary>
    private void Gather(WGStashRegion region)
    {
        region.Pending.Clear();
        if (region.Hull is { } hull)
        {
            AddTree(region, hull);
            return;
        }

        var query = EntityQueryEnumerator<HTNComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out var xform))
        {
            if (!xform.Anchored && xform.ParentUid == region.Ground && region.Box.Contains(xform.LocalPosition))
                AddTree(region, uid);
        }
    }

    /// <summary>
    /// Adds an entity and all it holds, unless someone is in it: a player, a mind, or a vehicle with a cabin, whose
    /// crew is elsewhere and drives it, stays awake.
    /// </summary>
    private void AddTree(WGStashRegion region, EntityUid root)
    {
        _tree.Clear();
        _tree.Add(root);
        for (var i = 0; i < _tree.Count; i++)
        {
            var uid = _tree[i];
            if (Blocks(uid))
                return;

            var children = Transform(uid).ChildEnumerator;
            while (children.MoveNext(out var child))
            {
                _tree.Add(child);
            }
        }

        foreach (var uid in _tree)
        {
            if (uid == root || !IsInert(uid, Transform(uid)))
                region.Pending.Add(uid);
        }
    }

    /// <summary>Whether an entity keeps the whole thing it is part of awake.</summary>
    private bool Blocks(EntityUid uid)
    {
        return HasComp<ActorComponent>(uid)
               || TryComp<MindContainerComponent>(uid, out var mind) && mind.HasMind
               || HasComp<ExpeditionWaveMobComponent>(uid) // Horizon: expedition wave mobs never sleep
               || HasComp<VehicleInteriorComponent>(uid)
               || HasComp<VehicleEnterComponent>(uid);
    }

    /// <summary>An anchored wall, window, door or cable: nothing to pause, as it does nothing a tick.</summary>
    private bool IsInert(EntityUid uid, TransformComponent xform)
    {
        return xform.Anchored && (HasComp<AirtightComponent>(uid) || HasComp<CableComponent>(uid));
    }

    /// <summary>Metres from a region's box to the nearest viewer on its planet.</summary>
    private float Nearest(WGStashRegion region)
    {
        var nearest = float.MaxValue;
        foreach (var viewer in _dormancy.Viewers(region.Ground))
        {
            var dx = MathF.Max(0f, MathF.Max(region.Box.Left - viewer.X, viewer.X - region.Box.Right));
            var dy = MathF.Max(0f, MathF.Max(region.Box.Bottom - viewer.Y, viewer.Y - region.Box.Top));
            nearest = MathF.Min(nearest, MathF.Sqrt(dx * dx + dy * dy));
        }

        return nearest;
    }
}

/// <summary>Where a stash region is between awake and paused.</summary>
public enum WGStashState : byte
{
    Awake,
    Stashing,
    Stashed,
    Waking,
}

/// <summary>One part of a world that sleeps as a whole: the NPCs of a square of open world, or a camp's ship.</summary>
public sealed class WGStashRegion
{
    /// <summary>The map, which is its own ground.</summary>
    public EntityUid Ground;
    public string Label = string.Empty;

    /// <summary>The box, in the ground's coordinates.</summary>
    public Box2 Box;

    /// <summary>The ship that sleeps whole; null for a square of open world, which holds only the NPCs in it.</summary>
    public EntityUid? Hull;

    /// <summary>The square's index, when there is no <see cref="Hull"/>.</summary>
    public Vector2i Cell;

    public WGStashState State;

    /// <summary>Since when nobody has been within stash range; null while someone is.</summary>
    public TimeSpan? IdleSince;

    /// <summary>Paused at the next look if nobody is near, without waiting out the idle time.</summary>
    public bool StashNow;

    /// <summary>Metres to the nearest viewer at the last look.</summary>
    public float Distance;

    /// <summary>What this region paused, in the order it went: mobs last.</summary>
    public readonly List<EntityUid> Paused = new();

    public readonly List<EntityUid> Pending = new();
    public int Cursor;
    public bool Gathered;
    public TimeSpan NextSweep;
}
