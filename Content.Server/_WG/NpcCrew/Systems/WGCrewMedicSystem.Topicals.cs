#if !WG_PORT_WOLFMED
using System.Linq;
using Content.Server.NPC.Components;
using Content.Server.Shuttles.Systems;
using Content.Server.Stack;
using Content.Server.Chat.Systems;
using Content.Server._WG.NpcCrew.Components;
using Content.Shared.Body.Components;
using Content.Shared.Chat;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.DoAfter;
using Content.Shared.FixedPoint;
using Content.Shared.Humanoid;
using Content.Shared.IdentityManagement;
using Content.Shared.Interaction;
using Content.Shared.Medical;
using Content.Shared.Medical.Healing;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Content.Shared.Stacks;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server._WG.NpcCrew.Systems;

/// <summary>
/// WG-PORT(Wolfmed): StarHorizon's crew medics. Wolfgate's (the WGCrewMedicSystem*.cs files behind WG_PORT_WOLFMED) are
/// built on Wolfmed; these treat with topical healing items only, through StarHorizon's own healing: gauze on a bleed,
/// a blood pack for lost blood, a bruise pack or suture on brute damage, regenerative mesh on burns. No surgery,
/// injectors, defibrillation, dragging to beds or cloning, so the dead and damage no topical mends are left be.
/// Paramedics and surgeons work alike. Supplies never run out. Crew out of a fight patch themselves up the same way.
/// </summary>
public sealed partial class WGCrewMedicSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private ChatSystem _chat = default!;
    [Dependency] private DockingSystem _docking = default!;
    [Dependency] private MobStateSystem _mobState = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedDoAfterSystem _doAfter = default!;
    [Dependency] private SharedInteractionSystem _interaction = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedSolutionContainerSystem _solution = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private StackSystem _stack = default!;
    [Dependency] private HealingSystem _healing = default!;
    [Dependency] private WGCrewSystem _crew = default!;
    [Dependency] private WGCrewWorkSystem _work = default!;

    /// <summary>How close a medic stands to treat a patient.</summary>
    public const float Reach = 1.5f;

    /// <summary>Damage in one group below which it isn't worth an item.</summary>
    private const float MinDamage = 5f;

    /// <summary>Brute damage from which he sutures rather than patches.</summary>
    private const float SutureDamage = 30f;

    /// <summary>The share of blood below which he gives a blood pack.</summary>
    private const float LowBlood = 0.9f;

    private static readonly TimeSpan LineGap = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan SelfCareGap = TimeSpan.FromSeconds(8);

    /// <summary>How long a medic may go without getting nearer his patient before he gives them up.</summary>
    private static readonly TimeSpan StuckTime = TimeSpan.FromSeconds(30);

    /// <summary>How long a medic leaves be a patient he gave up on.</summary>
    private static readonly TimeSpan PassOver = TimeSpan.FromSeconds(60);

    /// <summary>Patients taken, and by whom, so two medics don't run for the same one.</summary>
    private readonly Dictionary<EntityUid, EntityUid> _claims = new();

    /// <summary>One of each item the crew treat themselves with, kept off the map.</summary>
    private readonly Dictionary<EntProtoId, EntityUid> _selfSupplies = new();

    /// <summary>Which items the crew reach for on themselves: the medics' defaults.</summary>
    private readonly WGCrewMedicComponent _selfKit = new();

    private readonly Dictionary<EntityUid, DoAfterId> _selfTreating = new();
    private readonly Dictionary<EntityUid, TimeSpan> _nextSelfCare = new();
    private float _accumulator;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGCrewMedicComponent, MobStateChangedEvent>(OnMedicState);
        SubscribeLocalEvent<WGCrewMedicComponent, ComponentShutdown>(OnMedicShutdown);
    }

    private void OnMedicState(Entity<WGCrewMedicComponent> medic, ref MobStateChangedEvent args)
    {
        if (args.NewMobState != MobState.Alive)
            Release(medic);
    }

    private void OnMedicShutdown(Entity<WGCrewMedicComponent> medic, ref ComponentShutdown args)
    {
        Release(medic);
        foreach (var supply in medic.Comp.Supplies.Values)
            QueueDel(supply);
        medic.Comp.Supplies.Clear();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        _accumulator += frameTime;
        if (_accumulator < 1f)
            return;

        _accumulator = 0f;
        var now = _timing.CurTime;
        UpdateSelfCare(now);

        var medics = EntityQueryEnumerator<WGCrewMedicComponent, WGCrewComponent>();
        while (medics.MoveNext(out var uid, out var medic, out var crew))
        {
            if (!_mobState.IsAlive(uid))
                continue;

            Settle(medic);
            if (medic.Patient is { } patient)
            {
                if (!StillCaring((uid, medic), patient))
                    Release((uid, medic));
                else if (Stuck((uid, medic), patient, now))
                {
                    medic.Passed[patient] = now + PassOver;
                    Release((uid, medic));
                }
            }

            if (medic.Patient == null && FindPatient((uid, medic), crew) is { } next)
                Assign((uid, medic), next);
        }
    }

    /// <summary>Gives a medic a patient, taking them from any other medic.</summary>
    public void Assign(Entity<WGCrewMedicComponent> medic, EntityUid patient)
    {
        if (_claims.TryGetValue(patient, out var other) && other != medic.Owner && TryComp<WGCrewMedicComponent>(other, out var otherMedic))
            Release((other, otherMedic));

        Release(medic);
        medic.Comp.Patient = patient;
        _claims[patient] = medic;
    }

    /// <summary>Lets the patient go, dropping any treatment under way.</summary>
    public void Release(Entity<WGCrewMedicComponent> medic)
    {
        if (medic.Comp.Treatment is { } treatment)
        {
            medic.Comp.Treatment = null;
            if (!TerminatingOrDeleted(medic.Owner) && _doAfter.IsRunning(treatment))
                _doAfter.Cancel(treatment);
        }

        if (medic.Comp.Patient is { } patient && _claims.TryGetValue(patient, out var owner) && owner == medic.Owner)
            _claims.Remove(patient);

        medic.Comp.Patient = null;
        medic.Comp.Busy = false;
        medic.Comp.Action = WGCrewMedicAction.None;
        medic.Comp.Goal = null;
    }

    /// <summary>Where the medic walks next: to the patient.</summary>
    public bool Destination(EntityUid mob, out EntityCoordinates coordinates)
    {
        coordinates = default;
        if (!TryComp<WGCrewMedicComponent>(mob, out var medic) || medic.Patient is not { } patient || TerminatingOrDeleted(patient))
            return false;

        coordinates = _work.Waypoint(mob, Transform(patient).Coordinates, Reach);
        return true;
    }

    /// <summary>
    /// One look at the patient from where the medic stands, starting the next treatment. True when he has nothing to
    /// do there or must walk first; false while a treatment is under way.
    /// </summary>
    public bool Perform(EntityUid mob)
    {
        if (!TryComp<WGCrewMedicComponent>(mob, out var medic) || medic.Patient is not { } patient)
            return true;

        var ent = (mob, medic);
        Settle(medic);
        if (medic.Busy)
            return false;

        if (!StillCaring(ent, patient))
        {
            Release(ent);
            return true;
        }

        if (!_interaction.InRangeUnobstructed(mob, patient, Reach))
            return true;

        var action = NextAction(ent, patient);
        if (action == WGCrewMedicAction.None || Item(medic, action) is not { } item
            || Supply(medic.Supplies, item) is not { } supply)
        {
            Release(ent);
            return true;
        }

        if (!StartTreatment(mob, patient, supply, out var id))
            return true;

        medic.Treatment = id;
        medic.Busy = true;
        medic.Action = action;
        Say(ent, "wg-crew-medic-arrive");
        return false;
    }

    /// <summary>Notes a treatment that has ended since the last look.</summary>
    private void Settle(WGCrewMedicComponent medic)
    {
        if (medic.Treatment is not { } treatment || _doAfter.IsRunning(treatment))
            return;

        if (_doAfter.GetStatus(treatment) == DoAfterStatus.Finished)
            medic.Last = medic.Action;

        medic.Treatment = null;
        medic.Busy = false;
    }

    /// <summary>
    /// The crewman treats his worst wound with one item, bleeding first. True while he is at it; false if nothing
    /// needs it.
    /// </summary>
    public bool TreatSelf(EntityUid uid, DamageableComponent? damageable = null)
    {
        if (_selfTreating.TryGetValue(uid, out var running) && _doAfter.IsRunning(running))
            return true;

        if (!Resolve(uid, ref damageable, false))
            return false;

        var action = NextAction(_selfKit, uid, damageable);
        if (action == WGCrewMedicAction.None || Item(_selfKit, action) is not { } item
            || Supply(_selfSupplies, item) is not { } supply
            || !StartTreatment(uid, uid, supply, out var id))
            return false;

        _selfTreating[uid] = id;
        return true;
    }

    /// <summary>Whether a crewman is down: in crit or dead.</summary>
    public bool IsDown(EntityUid patient) => _mobState.IsIncapacitated(patient);

    /// <summary>Whether a medic has this crewman on his hands.</summary>
    public bool UnderCare(EntityUid patient) => _claims.ContainsKey(patient);

    /// <summary>What the medic would do for the patient now.</summary>
    public WGCrewMedicAction NextAction(Entity<WGCrewMedicComponent> medic, EntityUid patient)
    {
        return TryComp<DamageableComponent>(patient, out var damageable)
            ? NextAction(medic.Comp, patient, damageable)
            : WGCrewMedicAction.None;
    }

    private WGCrewMedicAction NextAction(WGCrewMedicComponent medic, EntityUid patient, DamageableComponent damageable)
    {
        if (_mobState.IsDead(patient))
            return WGCrewMedicAction.None;

        if (TryComp<BloodstreamComponent>(patient, out var blood))
        {
            if (blood.BleedAmount > 0 && Usable(medic.Gauze, damageable))
                return WGCrewMedicAction.Dress;

            if (_solution.ResolveSolution(patient, blood.BloodSolutionName, ref blood.BloodSolution, out var solution)
                && solution.Volume.Float() < solution.MaxVolume.Float() * LowBlood && Usable(medic.Bloodpack, damageable))
                return WGCrewMedicAction.Blood;
        }

        var brute = GroupDamage(damageable, "Brute");
        var burn = GroupDamage(damageable, "Burn");
        if (brute >= MinDamage && brute >= burn && Usable(medic.Brutepack, damageable))
            return brute >= SutureDamage ? WGCrewMedicAction.Suture : WGCrewMedicAction.Brute;
        if (burn >= MinDamage && Usable(medic.Ointment, damageable))
            return WGCrewMedicAction.Burn;
        if (brute >= MinDamage && Usable(medic.Brutepack, damageable))
            return brute >= SutureDamage ? WGCrewMedicAction.Suture : WGCrewMedicAction.Brute;

        return WGCrewMedicAction.None;
    }

    private static EntProtoId? Item(WGCrewMedicComponent medic, WGCrewMedicAction action)
    {
        return action switch
        {
            WGCrewMedicAction.Dress => medic.Gauze,
            WGCrewMedicAction.Blood => medic.Bloodpack,
            WGCrewMedicAction.Brute => medic.Brutepack,
            WGCrewMedicAction.Suture => medic.Suture,
            WGCrewMedicAction.Burn => medic.Ointment,
            _ => (EntProtoId?) null,
        };
    }

    /// <summary>Whether the item works on this kind of body (topicals are for flesh, not machines).</summary>
    private bool Usable(EntProtoId item, DamageableComponent damageable)
    {
        return _proto.TryIndex(item, out var proto)
               && proto.TryGetComponent<HealingComponent>(out var healing, EntityManager.ComponentFactory)
               && (healing.DamageContainers is null || damageable.DamageContainerID is not { } container
                   || healing.DamageContainers.Contains(container));
    }

    private float GroupDamage(DamageableComponent damageable, string group)
    {
        if (!_proto.TryIndex<DamageGroupPrototype>(group, out var proto))
            return 0f;

        var total = FixedPoint2.Zero;
        foreach (var type in proto.DamageTypes)
        {
            total += damageable.Damage.DamageDict.GetValueOrDefault(type);
        }

        return total.Float();
    }

    /// <summary>The supply of an item, made if there is none, its stack kept full.</summary>
    private EntityUid? Supply(Dictionary<EntProtoId, EntityUid> supplies, EntProtoId item)
    {
        if (!supplies.TryGetValue(item, out var supply) || TerminatingOrDeleted(supply) || EntityManager.IsQueuedForDeletion(supply))
            supplies[item] = supply = Spawn(item, MapCoordinates.Nullspace);

        if (TryComp<StackComponent>(supply, out var stack))
            _stack.SetCount(supply, _stack.GetMaxCount(stack), stack);

        return supply;
    }

    /// <summary>Starts StarHorizon's own healing do-after with an item from the supplies.</summary>
    private bool StartTreatment(EntityUid user, EntityUid target, EntityUid supply, out DoAfterId id)
    {
        id = default;
        if (!TryComp<HealingComponent>(supply, out var healing))
            return false;

        var self = user == target;
        var delay = self ? healing.Delay * _healing.GetScaledHealingPenalty(user, healing.SelfHealPenaltyMultiplier) : healing.Delay;
        var args = new DoAfterArgs(EntityManager, user, delay, new HealingDoAfterEvent(), target, target: target, used: supply)
        {
            // The supply is held off the map, not in a hand.
            NeedHand = false,
            BreakOnMove = true,
            BreakOnWeightlessMove = false,
        };

        if (!_doAfter.TryStartDoAfter(args, out var started))
            return false;

        id = started.Value;
        _audio.PlayPvs(healing.HealingBeginSound, user);
        if (!self)
        {
            _popup.PopupEntity(Loc.GetString("medical-item-popup-target", ("user", Identity.Entity(user, EntityManager)), ("item", supply)),
                target, target, PopupType.Medium);
        }

        return true;
    }

    /// <summary>Crew NPCs who are hurt, out of a fight, and not in a medic's hands treat themselves.</summary>
    private void UpdateSelfCare(TimeSpan now)
    {
        var crew = EntityQueryEnumerator<WGCrewComponent, DamageableComponent>();
        while (crew.MoveNext(out var uid, out _, out var damageable))
        {
            if (damageable.TotalDamage <= FixedPoint2.Zero || !_mobState.IsAlive(uid) || UnderCare(uid)
                || HasComp<ActorComponent>(uid) || HasComp<NPCRangedCombatComponent>(uid)
                || HasComp<NPCMeleeCombatComponent>(uid)
                || _nextSelfCare.TryGetValue(uid, out var next) && now < next)
                continue;

            _nextSelfCare[uid] = now + SelfCareGap;
            TreatSelf(uid, damageable);
        }

        foreach (var uid in _nextSelfCare.Keys.Where(uid => TerminatingOrDeleted(uid)).ToArray())
        {
            _nextSelfCare.Remove(uid);
            _selfTreating.Remove(uid);
        }
    }

    /// <summary>Whether a medic should still be with this patient: someone to help, aboard, and nobody refuses it.</summary>
    private bool StillCaring(Entity<WGCrewMedicComponent> medic, EntityUid patient)
    {
        if (TerminatingOrDeleted(patient) || !_mobState.IsAlive(medic))
            return false;

        if (!TryComp<WGCrewComponent>(medic, out var crew) || _crew.HomeGrid(medic, crew) is not { } home
            || Transform(patient).GridUid is not { } grid || !CareGrids(home).Contains(grid) || !MayTreat(medic, patient, home))
            return false;

        return medic.Comp.Busy || NextAction(medic, patient) != WGCrewMedicAction.None;
    }

    /// <summary>The grids a medic works: his home grid and the ships docked to it.</summary>
    private HashSet<EntityUid> CareGrids(EntityUid home)
    {
        var grids = new HashSet<EntityUid> { home };
        foreach (var dock in _docking.GetDocks(home))
        {
            if (dock.Comp.DockedWith is { } other && Transform(other).GridUid is { } grid)
                grids.Add(grid);
        }

        return grids;
    }

    /// <summary>The patient most in need: the unconscious, then the bleeding, then whoever is nearest.</summary>
    private EntityUid? FindPatient(Entity<WGCrewMedicComponent> medic, WGCrewComponent crew)
    {
        if (_crew.HomeGrid(medic, crew) is not { } home)
            return null;

        var grids = CareGrids(home);
        var from = _transform.GetMapCoordinates(medic);
        EntityUid? best = null;
        var bestScore = (int.MaxValue, float.MaxValue);
        var bodies = EntityQueryEnumerator<HumanoidAppearanceComponent, DamageableComponent, TransformComponent>();
        while (bodies.MoveNext(out var patient, out _, out var damageable, out var xform))
        {
            if (patient == medic.Owner || damageable.TotalDamage <= FixedPoint2.Zero && !Bleeding(patient)
                || xform.GridUid is not { } grid || !grids.Contains(grid) || _claims.ContainsKey(patient)
                || medic.Comp.Passed.TryGetValue(patient, out var until) && _timing.CurTime < until
                || !MayTreat(medic, patient, home) || NextAction(medic.Comp, patient, damageable) == WGCrewMedicAction.None)
                continue;

            var priority = _mobState.IsCritical(patient) ? 0 : Bleeding(patient) ? 1 : 2;
            var score = (priority, (_transform.GetMapCoordinates(patient, xform).Position - from.Position).Length());
            if (score.CompareTo(bestScore) >= 0)
                continue;

            best = patient;
            bestScore = score;
        }

        return best;
    }

    private bool Bleeding(EntityUid patient)
    {
        return CompOrNull<BloodstreamComponent>(patient)?.BleedAmount > 0;
    }

    /// <summary>Not those who attacked him lately, nor those the ship refuses.</summary>
    private bool MayTreat(Entity<WGCrewMedicComponent> medic, EntityUid patient, EntityUid home)
    {
        if (TryComp<NPCRetaliationComponent>(medic, out var retaliation))
        {
            var memories = retaliation.AttackMemories;
            if (memories.TryGetValue(patient, out var until) && _timing.CurTime < until)
                return false;
        }

        var ev = new WGCrewMayTreatEvent(medic, patient);
        RaiseLocalEvent(home, ref ev);
        return !ev.Refused;
    }

    /// <summary>Whether the medic has gone <see cref="StuckTime"/> without getting nearer his patient.</summary>
    private bool Stuck(Entity<WGCrewMedicComponent> medic, EntityUid patient, TimeSpan now)
    {
        var comp = medic.Comp;
        var from = _transform.GetMapCoordinates(medic);
        var to = _transform.GetMapCoordinates(patient);
        var distance = from.MapId == to.MapId ? (to.Position - from.Position).Length() : float.MaxValue;
        if (comp.Busy || patient != comp.Goal || distance <= comp.GoalDistance - 0.5f
            || _interaction.InRangeUnobstructed(medic.Owner, patient, Reach))
        {
            comp.Goal = patient;
            comp.GoalDistance = distance;
            comp.GoalProgress = now;
            return false;
        }

        return now - comp.GoalProgress >= StuckTime;
    }

    private void Say(Entity<WGCrewMedicComponent> medic, string key)
    {
        var now = _timing.CurTime;
        if (now < medic.Comp.NextLine)
            return;

        medic.Comp.NextLine = now + LineGap;
        _chat.TrySendInGameICMessage(medic, Loc.GetString($"{key}-{_random.Next(1, 4)}"), InGameICChatType.Speak, ChatTransmitRange.Normal);
    }
}
#endif
