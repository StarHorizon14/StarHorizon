using System.Linq;
using System.Numerics;
using Content.Server.Ghost.Roles.Components;
using Content.Server.NPC;
using Content.Server.NPC.HTN;
using Content.Server.NPC.Systems;
using Content.Server.Salvage.Expeditions;
using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Events;
using Content.Server.Spawners.Components;
using Content.Shared._Horizon.ExpeditionWaves;
using Content.Shared.Construction.EntitySystems;
using Content.Shared.EntityTable;
using Content.Shared.Examine;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Physics;
using Content.Shared.Procedural;
using Content.Shared.Random;
using Content.Shared.Salvage;
using Content.Shared.Salvage.Expeditions;
using Content.Shared.StepTrigger.Components;
using Content.Shared.Weapons.Ranged.Components;
using Robust.Server.Audio;
using Robust.Server.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Spawners;
using Robust.Shared.Timing;

namespace Content.Server._Horizon.ExpeditionWaves;

/// <summary>
/// Expedition waves: every few minutes mobs of the mission's faction drop near the players in pods and hunt them.
/// </summary>
public sealed class ExpeditionWavesSystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly IComponentFactory _factory = default!;
    [Dependency] private readonly AnchorableSystem _anchorable = default!;
    [Dependency] private readonly AppearanceSystem _appearance = default!;
    [Dependency] private readonly AudioSystem _audio = default!;
    [Dependency] private readonly EntityTableSystem _entityTable = default!;
    [Dependency] private readonly ExamineSystemShared _examine = default!;
    [Dependency] private readonly HTNSystem _htn = default!;
    [Dependency] private readonly MapSystem _map = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly NPCSystem _npc = default!;
    [Dependency] private readonly RandomSystem _randomSystem = default!;
    [Dependency] private readonly SharedSalvageSystem _salvage = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    private const string ChaseCompound = "HorizonExpeditionWaveChaseCompound";
    private const float EngageRange = 9f;
    private const float ProgressStep = 1.5f;
    private static readonly TimeSpan StuckTime = TimeSpan.FromSeconds(25);
    private static readonly TimeSpan MobCheckEvery = TimeSpan.FromSeconds(1);

    private readonly List<(EntityUid Uid, Vector2 Pos)> _players = new();
    private readonly List<(Vector2 Centre, float Radius)> _safeZones = new();

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<FTLCompletedEvent>(OnFTLCompleted);
    }

    private void OnFTLCompleted(ref FTLCompletedEvent args)
    {
        if (!TryComp<SalvageExpeditionComponent>(args.MapUid, out var expedition) || expedition.Completed
            || HasComp<ExpeditionWavesComponent>(args.MapUid))
            return;

        var waves = AddComp<ExpeditionWavesComponent>(args.MapUid);
        waves.NextWave = _timing.CurTime + RandomTime(waves.FirstWaveMin, waves.FirstWaveMax);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var now = _timing.CurTime;

        var waves = EntityQueryEnumerator<ExpeditionWavesComponent, SalvageExpeditionComponent>();
        while (waves.MoveNext(out var map, out var comp, out var expedition))
        {
            if (now < comp.NextWave)
                continue;

            comp.NextWave = now + RandomTime(comp.IntervalMin, comp.IntervalMax);
            if (expedition.Completed || expedition.Stage >= ExpeditionStage.FinalCountdown)
                continue;

            SpawnWave((map, comp, expedition));
        }

        UpdateActiveWaves();

        var pods = EntityQueryEnumerator<ExpeditionWavePodComponent>();
        while (pods.MoveNext(out var uid, out var pod))
        {
            if (now >= pod.NextStage)
                AdvancePod((uid, pod), now);
        }

        var mobs = EntityQueryEnumerator<ExpeditionWaveMobComponent, HTNComponent, TransformComponent>();
        while (mobs.MoveNext(out var uid, out var mob, out var htn, out var xform))
        {
            if (now < mob.NextCheck)
                continue;

            mob.NextCheck = now + MobCheckEvery;
            UpdateMob((uid, mob, htn, xform), now);
        }
    }

    #region Waves

    /// <summary>Drops a wave on an expedition map now. Returns how many mobs it sends.</summary>
    public int SpawnWave(Entity<ExpeditionWavesComponent, SalvageExpeditionComponent> map)
    {
        CollectPlayers(map);
        if (_players.Count == 0)
            return 0;

        var mobs = PickWaveMobs(map.Comp2.MissionParams, map.Comp1.BudgetFraction);
        if (mobs.Count == 0)
            return 0;

        map.Comp1.Wave++;
        _random.Shuffle(mobs);

        var sent = 0;
        for (var i = 0; i < mobs.Count; i += map.Comp1.MobsPerPod)
        {
            var (target, _) = _random.Pick(_players);
            var cargo = mobs.GetRange(i, Math.Min(map.Comp1.MobsPerPod, mobs.Count - i));
            if (TrySpawnPod(map, target, cargo))
                sent += cargo.Count;
        }

        if (sent > 0)
            EnsureComp<ExpeditionWaveActiveComponent>(map);

        return sent;
    }

    /// <summary>A wave is over once none of its pods or living mobs are left on the map.</summary>
    private void UpdateActiveWaves()
    {
        var active = EntityQueryEnumerator<ExpeditionWaveActiveComponent>();
        while (active.MoveNext(out var map, out _))
        {
            if (!WaveLeft(map))
                RemCompDeferred<ExpeditionWaveActiveComponent>(map);
        }
    }

    private bool WaveLeft(EntityUid map)
    {
        var pods = EntityQueryEnumerator<ExpeditionWavePodComponent, TransformComponent>();
        while (pods.MoveNext(out _, out var xform))
        {
            if (xform.MapUid == map)
                return true;
        }

        var mobs = EntityQueryEnumerator<ExpeditionWaveMobComponent, TransformComponent>();
        while (mobs.MoveNext(out var uid, out _, out var xform))
        {
            if (xform.MapUid == map && _mobState.IsAlive(uid))
                return true;
        }

        return false;
    }

    /// <summary>Mobs for one wave: the faction's mob groups bought with a share of the difficulty's mob budget.</summary>
    public List<EntProtoId> PickWaveMobs(SalvageMissionParams mission, float budgetFraction)
    {
        var picked = new List<EntProtoId>();
        if (!_proto.TryIndex<SalvageDifficultyPrototype>(mission.Difficulty, out var difficulty))
            return picked;

        var faction = _proto.Index<SalvageFactionPrototype>(
            _salvage.GetMission(mission.MissionType, difficulty, mission.Seed, mission.Biome).Faction);

        var entries = new List<IBudgetEntry>();
        foreach (var entry in faction.MobGroups)
        {
            entries.Add(entry);
        }

        var budget = difficulty.MobBudget * budgetFraction;
        var probSum = entries.Sum(x => x.Prob);
        var rand = new System.Random(_random.Next());

        while (budget > 0f)
        {
            if (_randomSystem.GetBudgetEntry(ref budget, ref probSum, entries, rand) is not { } entry)
                break;

            ResolveMobs(entry.Proto, picked, 0);
        }

        return picked;
    }

    /// <summary>Turns a faction entry into the mobs it stands for: spawners are opened up, things with no mob state (turrets) left out.</summary>
    private void ResolveMobs(EntProtoId id, List<EntProtoId> into, int depth)
    {
        if (depth > 3 || !_proto.TryIndex(id, out var proto))
            return;

        if (proto.TryGetComponent<MobStateComponent>(out _, _factory))
        {
            into.Add(id);
            return;
        }

        if (proto.TryGetComponent<EntityTableSpawnerComponent>(out var table, _factory))
        {
            foreach (var spawn in _entityTable.GetSpawns(table.Table))
            {
                ResolveMobs(spawn, into, depth + 1);
            }

            return;
        }

        if (proto.TryGetComponent<RandomSpawnerComponent>(out var random, _factory))
        {
            var pool = random.RarePrototypes.Count > 0 && _random.Prob(random.RareChance) ? random.RarePrototypes : random.Prototypes;
            if (pool.Count > 0)
                ResolveMobs(_random.Pick(pool), into, depth + 1);

            return;
        }

        if (proto.TryGetComponent<ConditionalSpawnerComponent>(out var conditional, _factory) && conditional.Prototypes.Count > 0)
            ResolveMobs(_random.Pick(conditional.Prototypes), into, depth + 1);
    }

    #endregion

    #region Pods

    private bool TrySpawnPod(EntityUid map, EntityUid target, List<EntProtoId> cargo)
    {
        var waves = CompOrNull<ExpeditionWavesComponent>(map) ?? new ExpeditionWavesComponent();
        if (FindDropSite(map, target, waves) is not { } site)
            return false;

        var pod = Spawn(waves.Pod, site);
        var comp = EnsureComp<ExpeditionWavePodComponent>(pod);
        comp.Cargo = cargo;
        comp.Target = target;
        comp.Stage = ExpeditionWavePodStage.Marked;
        comp.NextStage = _timing.CurTime + comp.MarkTime;
        _appearance.SetData(pod, ExpeditionWavePodVisuals.Stage, comp.Stage);
        return true;
    }

    private void AdvancePod(Entity<ExpeditionWavePodComponent> pod, TimeSpan now)
    {
        switch (pod.Comp.Stage)
        {
            case ExpeditionWavePodStage.Marked:
                Spawn(pod.Comp.FallEffect, Transform(pod).Coordinates);
                SetStage(pod, ExpeditionWavePodStage.Falling, now + pod.Comp.FallTime);
                break;
            case ExpeditionWavePodStage.Falling:
                _audio.PlayPvs(pod.Comp.LandSound, pod);
                SetStage(pod, ExpeditionWavePodStage.Landed, now + pod.Comp.OpenDelay);
                break;
            case ExpeditionWavePodStage.Landed:
                SetStage(pod, ExpeditionWavePodStage.Open, now);
                OpenPod(pod);
                break;
        }
    }

    private void SetStage(Entity<ExpeditionWavePodComponent> pod, ExpeditionWavePodStage stage, TimeSpan next)
    {
        pod.Comp.Stage = stage;
        pod.Comp.NextStage = next;
        _appearance.SetData(pod, ExpeditionWavePodVisuals.Stage, stage);
    }

    private void OpenPod(Entity<ExpeditionWavePodComponent> pod)
    {
        var coords = Transform(pod).Coordinates;
        foreach (var proto in pod.Comp.Cargo)
        {
            var offset = new Vector2(_random.NextFloat(-0.3f, 0.3f), _random.NextFloat(-0.3f, 0.3f));
            var mob = Spawn(proto, coords.Offset(offset));
            RemComp<GhostRoleComponent>(mob);
            RemComp<GhostTakeoverAvailableComponent>(mob);
            MakeWaveMob(mob, proto, pod.Comp.Target);
        }

        EnsureComp<TimedDespawnComponent>(pod).Lifetime = (float) pod.Comp.EmptyLifetime.TotalSeconds;
        RemCompDeferred<ExpeditionWavePodComponent>(pod);
    }

    /// <summary>
    /// A spot near the target for a pod: open ground on the planet itself, not on rock, lava or a chasm, and out of
    /// every landed shuttle's safe zone. When the target is inside a safe zone, the pod lands just past its edge.
    /// </summary>
    public EntityCoordinates? FindDropSite(EntityUid map, EntityUid target, ExpeditionWavesComponent waves)
    {
        if (!TryComp<MapGridComponent>(map, out var grid) || !TryComp(target, out TransformComponent? targetXform)
            || targetXform.MapUid != map)
            return null;

        CollectSafeZones(map, waves.ShuttleSafeRadius);
        var origin = _transform.GetWorldPosition(targetXform);

        for (var ring = 0; ring < 3; ring++)
        {
            var min = waves.DropMinRange + ring * waves.DropMaxRange;
            var max = waves.DropMaxRange * (ring + 1);
            for (var attempt = 0; attempt < 20; attempt++)
            {
                var pos = origin + _random.NextAngle().ToVec() * _random.NextFloat(min, max);
                if (IsDropSite(map, grid, pos))
                    return new EntityCoordinates(map, pos);
            }
        }

        // The target is deep in a safe zone: land just past the edge on its side.
        foreach (var (centre, radius) in _safeZones)
        {
            if (Vector2.DistanceSquared(origin, centre) > radius * radius)
                continue;

            var towards = origin - centre;
            var angle = towards.LengthSquared() > 0.01f ? new Angle(towards) : _random.NextAngle();
            for (var attempt = 0; attempt < 30; attempt++)
            {
                var dir = (angle + Angle.FromDegrees(_random.NextFloat(-60f, 60f))).ToVec();
                var pos = centre + dir * (radius + _random.NextFloat(2f, 10f));
                if (IsDropSite(map, grid, pos))
                    return new EntityCoordinates(map, pos);
            }
        }

        return null;
    }

    private bool IsDropSite(EntityUid map, MapGridComponent grid, Vector2 pos)
    {
        foreach (var (centre, radius) in _safeZones)
        {
            if (Vector2.DistanceSquared(pos, centre) < radius * radius)
                return false;
        }

        var tile = _map.WorldToTile(map, grid, pos);
        if (!_map.TryGetTileRef(map, grid, tile, out var tileRef) || tileRef.Tile.IsEmpty)
            return false;

        if (!_anchorable.TileFree((map, grid), tile, (int) CollisionGroup.Impassable, (int) CollisionGroup.Impassable))
            return false;

        var anchored = _map.GetAnchoredEntitiesEnumerator(map, grid, tile);
        while (anchored.MoveNext(out var ent))
        {
            if (HasComp<StepTriggerComponent>(ent))
                return false;
        }

        return true;
    }

    /// <summary>Circles round every shuttle grid on the map, measured from the grid's centre.</summary>
    private void CollectSafeZones(EntityUid map, float radius)
    {
        _safeZones.Clear();
        var query = EntityQueryEnumerator<ShuttleComponent, MapGridComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out var grid, out var xform))
        {
            if (uid == map || xform.MapUid != map)
                continue;

            var centre = Vector2.Transform(grid.LocalAABB.Center, _transform.GetWorldMatrix(xform));
            _safeZones.Add((centre, radius));
        }
    }

    #endregion

    #region Mobs

    private void MakeWaveMob(EntityUid uid, EntProtoId proto, EntityUid? target)
    {
        var mob = EnsureComp<ExpeditionWaveMobComponent>(uid);
        mob.Proto = proto;
        mob.Target = target;
        mob.StuckAt = _timing.CurTime + StuckTime;
        mob.NextCheck = _timing.CurTime;

        if (!TryComp<HTNComponent>(uid, out var htn))
            return;

        // Mobs go round walls, never through them.
        _npc.SetBlackboard(uid, NPCBlackboard.NavSmash, false, htn);
        _npc.WakeNPC(uid, htn);
    }

    private void UpdateMob(Entity<ExpeditionWaveMobComponent, HTNComponent, TransformComponent> ent, TimeSpan now)
    {
        var (uid, mob, htn, xform) = ent;
        if (!_mobState.IsAlive(uid))
        {
            SetChasing(ent, false);
            RemCompDeferred<ExpeditionWaveMobComponent>(uid);
            return;
        }

        if (xform.MapUid is not { } map)
            return;

        if (!IsValidTarget(mob.Target, map))
        {
            mob.Target = NearestPlayer(map, _transform.GetWorldPosition(xform));
            mob.BestDistance = float.MaxValue;
            mob.StuckAt = now + StuckTime;
        }

        if (mob.Target is not { } target)
        {
            SetChasing(ent, false);
            return;
        }

        if (!_npc.IsAwake(uid, htn))
            _npc.WakeNPC(uid, htn);

        var distance = (_transform.GetWorldPosition(xform) - _transform.GetWorldPosition(target)).Length();
        var engaged = distance <= EngageRange && _examine.InRangeUnOccluded(uid, target, EngageRange);
        SetChasing(ent, !engaged);
        if (mob.Chasing)
            _npc.SetBlackboard(uid, NPCBlackboard.FollowTarget, new EntityCoordinates(target, Vector2.Zero), htn);

        // In reach, or shooting at the target from where it stands, counts as getting somewhere.
        if (engaged && (distance <= 2.5f || HasComp<GunComponent>(uid)) || distance < mob.BestDistance - ProgressStep)
        {
            mob.BestDistance = distance;
            mob.StuckAt = now + StuckTime;
            return;
        }

        if (now >= mob.StuckAt)
            Redrop(ent, target, map);
    }

    /// <summary>Takes a mob that cannot get to its target away and drops it again near them.</summary>
    private void Redrop(Entity<ExpeditionWaveMobComponent, HTNComponent, TransformComponent> ent, EntityUid target, EntityUid map)
    {
        ent.Comp1.StuckAt = _timing.CurTime + StuckTime;
        ent.Comp1.BestDistance = float.MaxValue;

        if (!TrySpawnPod(map, target, new List<EntProtoId> { ent.Comp1.Proto }))
            return;

        QueueDel(ent);
    }

    /// <summary>
    /// Out of sight of the target the mob walks to it on the chase task; in sight it fights with its own AI.
    /// </summary>
    private void SetChasing(Entity<ExpeditionWaveMobComponent, HTNComponent, TransformComponent> ent, bool chasing)
    {
        var (uid, mob, htn, _) = ent;
        if (mob.Chasing == chasing)
            return;

        mob.Chasing = chasing;
        if (chasing)
        {
            mob.OwnRoot ??= htn.RootTask;
            htn.RootTask = new HTNCompoundTask { Task = ChaseCompound };
            if (mob.Target is { } target)
                _npc.SetBlackboard(uid, NPCBlackboard.FollowTarget, new EntityCoordinates(target, Vector2.Zero), htn);
            _npc.SetBlackboard(uid, "FollowRange", 2f, htn);
            _npc.SetBlackboard(uid, "FollowCloseRange", 1f, htn);
        }
        else if (mob.OwnRoot != null)
        {
            htn.RootTask = mob.OwnRoot;
        }

        // Drop the current plan so the new root takes over at once.
        _htn.SetHTNEnabled((uid, htn), false);
        _htn.SetHTNEnabled((uid, htn), true);
    }

    private bool IsValidTarget(EntityUid? target, EntityUid map)
    {
        return target is { } uid
            && !TerminatingOrDeleted(uid)
            && HasComp<ActorComponent>(uid)
            && _mobState.IsAlive(uid)
            && Transform(uid).MapUid == map;
    }

    private EntityUid? NearestPlayer(EntityUid map, Vector2 from)
    {
        CollectPlayers(map);
        EntityUid? best = null;
        var bestDistance = float.MaxValue;
        foreach (var (uid, pos) in _players)
        {
            var distance = Vector2.DistanceSquared(pos, from);
            if (distance < bestDistance)
            {
                best = uid;
                bestDistance = distance;
            }
        }

        return best;
    }

    #endregion

    private void CollectPlayers(EntityUid map)
    {
        _players.Clear();
        var query = EntityQueryEnumerator<ActorComponent, MobStateComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out _, out _, out var xform))
        {
            if (xform.MapUid == map && _mobState.IsAlive(uid))
                _players.Add((uid, _transform.GetWorldPosition(xform)));
        }
    }

    private TimeSpan RandomTime(TimeSpan min, TimeSpan max)
    {
        return TimeSpan.FromSeconds(_random.NextDouble(min.TotalSeconds, max.TotalSeconds));
    }
}
