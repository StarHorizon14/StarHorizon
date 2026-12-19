using Content.Server.Explosion.EntitySystems;
using Content.Server.Popups;
using Content.Server.Power.Components;
using Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;
using Content.Shared.Audio;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Popups;
using Robust.Server.GameObjects;
using Robust.Shared.Containers;

namespace Content.Server._Horizon._Fractions.AnCo.ArdonReactor;

public sealed class AnCoArdonReactorSystem : EntitySystem
{
    [Dependency] private readonly ExplosionSystem _explosion = default!;
    [Dependency] private readonly ItemSlotsSystem _itemSlots = default!;
    [Dependency] private readonly PopupSystem _popup = default!;
    [Dependency] private readonly SharedAppearanceSystem _appearance = default!;
    [Dependency] private readonly SharedAmbientSoundSystem _ambient = default!;
    [Dependency] private readonly SharedPointLightSystem _light = default!;
    [Dependency] private readonly SharedSolutionContainerSystem _solutions = default!;
    [Dependency] private readonly UserInterfaceSystem _ui = default!;

    private static readonly Color LightIdle = Color.FromHex("#620505");
    private static readonly Color LightRunning = Color.FromHex("#f05a5a");
    private static readonly Color LightDanger = Color.FromHex("#ff3b3b");

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AnCoArdonReactorComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<AnCoArdonReactorComponent, EntInsertedIntoContainerMessage>(OnInserted);
        SubscribeLocalEvent<AnCoArdonReactorComponent, EntRemovedFromContainerMessage>(OnRemoved);
        SubscribeLocalEvent<AnCoArdonReactorComponent, BoundUIOpenedEvent>(OnUiOpened);

        SubscribeLocalEvent<AnCoArdonReactorComponent, AnCoReactorSetSliderMessage>(OnSetSlider);
        SubscribeLocalEvent<AnCoArdonReactorComponent, AnCoReactorStartMessage>(OnStart);
        SubscribeLocalEvent<AnCoArdonReactorComponent, AnCoReactorEmergencyShutdownMessage>(OnEmergency);
        SubscribeLocalEvent<AnCoArdonReactorComponent, AnCoReactorToggleAutoMessage>(OnToggleAuto);
    }

    private void OnStartup(Entity<AnCoArdonReactorComponent> ent, ref ComponentStartup args)
    {
        for (var i = 0; i < AnCoArdonReactorComponent.RodCount; i++)
        {
            ent.Comp.Rods[i].Present = _itemSlots.GetItemOrNull(ent, AnCoArdonReactorComponent.RodSlots[i]) != null;
        }

        SetPower(ent, 0f, 0f);
        UpdateLight(ent);
    }

    private void OnInserted(Entity<AnCoArdonReactorComponent> ent, ref EntInsertedIntoContainerMessage args)
    {
        var index = RodIndex(args.Container.ID);
        if (index >= 0)
        {
            var rod = ent.Comp.Rods[index];
            rod.Present = true;
            rod.Active = false;
            rod.Activity = 0f;
            rod.Temperature = ent.Comp.Settings.AmbientTemperature;
        }

        UpdateUi(ent);
    }

    private void OnRemoved(Entity<AnCoArdonReactorComponent> ent, ref EntRemovedFromContainerMessage args)
    {
        var index = RodIndex(args.Container.ID);
        if (index >= 0)
        {
            var rod = ent.Comp.Rods[index];
            rod.Present = false;
            rod.Active = false;
            rod.Activity = 0f;
        }

        UpdateUi(ent);
    }

    private void OnUiOpened(Entity<AnCoArdonReactorComponent> ent, ref BoundUIOpenedEvent args)
    {
        UpdateUi(ent);
    }

    private void OnSetSlider(Entity<AnCoArdonReactorComponent> ent, ref AnCoReactorSetSliderMessage args)
    {
        if (ent.Comp.AutoMode || args.Rod < 0 || args.Rod >= AnCoArdonReactorComponent.RodCount)
            return;

        var value = float.IsFinite(args.Value) ? Math.Clamp(args.Value, 0f, 1f) : 0f;
        var rod = ent.Comp.Rods[args.Rod];
        switch (args.Slider)
        {
            case AnCoReactorSlider.Coolant:
                rod.Coolant = value;
                break;
            case AnCoReactorSlider.Decay:
                rod.Decay = value;
                break;
            case AnCoReactorSlider.Openness:
                rod.Openness = value;
                break;
        }

        UpdateUi(ent);
    }

    private void OnStart(Entity<AnCoArdonReactorComponent> ent, ref AnCoReactorStartMessage args)
    {
        if (ent.Comp.State != AnCoReactorState.Off)
            return;

        if (AnCoArdonReactorModel.PresentCount(ent.Comp.Rods) == 0)
        {
            _popup.PopupEntity(Loc.GetString("anco-ardon-reactor-popup-no-rods"), ent, args.Actor, PopupType.MediumCaution);
            return;
        }

        if (GetCoolant(ent, out _) <= 0f)
        {
            _popup.PopupEntity(Loc.GetString("anco-ardon-reactor-popup-no-coolant"), ent, args.Actor, PopupType.MediumCaution);
            return;
        }

        ent.Comp.State = AnCoReactorState.Igniting;
        ent.Comp.IgnitionProgress = 0f;
        SetPower(ent, 0f, ent.Comp.Settings.IgnitionPower);
        SetRodLocks(ent, true);
        UpdateLight(ent);
        UpdateUi(ent);
    }

    private void OnEmergency(Entity<AnCoArdonReactorComponent> ent, ref AnCoReactorEmergencyShutdownMessage args)
    {
        ent.Comp.AutoMode = false;
        AnCoArdonReactorModel.EmergencyShutdown(ent.Comp.Rods);

        // Розжиг прерывается сразу, работающие стержни затухнут сами.
        if (ent.Comp.State == AnCoReactorState.Igniting)
            ShutDown(ent);

        _popup.PopupEntity(Loc.GetString("anco-ardon-reactor-popup-emergency"), ent, PopupType.LargeCaution);
        UpdateUi(ent);
    }

    private void OnToggleAuto(Entity<AnCoArdonReactorComponent> ent, ref AnCoReactorToggleAutoMessage args)
    {
        ent.Comp.AutoMode = !ent.Comp.AutoMode;
        UpdateUi(ent);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<AnCoArdonReactorComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            comp.UpdateAccumulator += frameTime;
            if (comp.UpdateAccumulator < comp.UpdateInterval)
                continue;

            var dt = comp.UpdateAccumulator;
            comp.UpdateAccumulator = 0f;
            Tick((uid, comp), dt);
        }
    }

    private void Tick(Entity<AnCoArdonReactorComponent> ent, float dt)
    {
        var comp = ent.Comp;
        var s = comp.Settings;
        var coolant = GetCoolant(ent, out var solution);
        var hasCoolant = coolant > 0f;

        switch (comp.State)
        {
            case AnCoReactorState.Igniting:
                TickIgnition(ent, hasCoolant, dt);
                break;
            case AnCoReactorState.Running:
            case AnCoReactorState.Overheat:
                if (comp.AutoMode && TryComp<PowerSupplierComponent>(ent, out var supplier))
                {
                    var desired = AnCoArdonReactorModel.AutoDesiredPower(supplier.CurrentSupply, supplier.MaxSupply);
                    AnCoArdonReactorModel.Auto(comp.Rods, s, hasCoolant, desired);
                }

                break;
        }

        var used = 0f;
        foreach (var rod in comp.Rods)
        {
            used += AnCoArdonReactorModel.StepRod(rod, s, hasCoolant, dt);
        }

        if (used > 0f && solution != null)
            _solutions.RemoveReagent(solution.Value, comp.CoolantReagent, used);

        if (comp.State is AnCoReactorState.Running or AnCoReactorState.Overheat)
        {
            if (AnCoArdonReactorModel.ActiveCount(comp.Rods) == 0)
            {
                _popup.PopupEntity(Loc.GetString("anco-ardon-reactor-popup-quenched"), ent, PopupType.MediumCaution);
                ShutDown(ent);
            }
            else
            {
                SetPower(ent, AnCoArdonReactorModel.Output(comp.Rods, s), 0f);
            }
        }

        if (TickTemperature(ent, dt))
            return;

        UpdateLight(ent);
        UpdateUi(ent);
    }

    private void TickIgnition(Entity<AnCoArdonReactorComponent> ent, bool hasCoolant, float dt)
    {
        var comp = ent.Comp;
        var s = comp.Settings;

        var fraction = 0f;
        if (TryComp<PowerConsumerComponent>(ent, out var consumer) && s.IgnitionPower > 0f)
            fraction = Math.Clamp(consumer.ReceivedPower / s.IgnitionPower, 0f, 1f);

        comp.IgnitionProgress += fraction * dt / MathF.Max(0.1f, s.IgnitionTime);
        if (comp.IgnitionProgress < 1f)
            return;

        comp.IgnitionProgress = 1f;
        if (AnCoArdonReactorModel.Ignite(comp.Rods, s, hasCoolant) == 0)
        {
            _popup.PopupEntity(Loc.GetString("anco-ardon-reactor-popup-ignition-failed"), ent, PopupType.MediumCaution);
            ShutDown(ent);
            return;
        }

        comp.State = AnCoReactorState.Running;
        SetPower(ent, AnCoArdonReactorModel.Output(comp.Rods, s), 0f);
        _popup.PopupEntity(Loc.GetString("anco-ardon-reactor-popup-started"), ent);
    }

    /// <summary>Перегрев и взрыв. Возвращает true, если реактор взорвался.</summary>
    private bool TickTemperature(Entity<AnCoArdonReactorComponent> ent, float dt)
    {
        var comp = ent.Comp;
        var s = comp.Settings;
        var temperature = AnCoArdonReactorModel.Temperature(comp.Rods, s);

        if (temperature >= s.CriticalTemperature)
        {
            if (comp.CriticalTime == 0f)
                _popup.PopupEntity(Loc.GetString("anco-ardon-reactor-popup-critical"), ent, PopupType.LargeCaution);

            comp.CriticalTime += dt;
            if (comp.State == AnCoReactorState.Running)
                comp.State = AnCoReactorState.Overheat;

            if (comp.CriticalTime >= s.MeltdownTime)
            {
                _explosion.TriggerExplosive(ent);
                return true;
            }
        }
        else
        {
            comp.CriticalTime = 0f;
            if (comp.State == AnCoReactorState.Overheat)
                comp.State = AnCoReactorState.Running;
        }

        return false;
    }

    private void ShutDown(Entity<AnCoArdonReactorComponent> ent)
    {
        var comp = ent.Comp;
        comp.State = AnCoReactorState.Off;
        comp.IgnitionProgress = 0f;
        foreach (var rod in comp.Rods)
        {
            rod.Active = false;
            rod.Activity = 0f;
        }

        SetPower(ent, 0f, 0f);
        SetRodLocks(ent, false);
        UpdateLight(ent);
        UpdateUi(ent);
    }

    private void SetPower(EntityUid uid, float supply, float draw)
    {
        if (TryComp<PowerSupplierComponent>(uid, out var supplier))
            supplier.MaxSupply = supply;

        if (TryComp<PowerConsumerComponent>(uid, out var consumer))
            consumer.DrawRate = draw;
    }

    private void SetRodLocks(EntityUid uid, bool locked)
    {
        foreach (var slot in AnCoArdonReactorComponent.RodSlots)
        {
            _itemSlots.SetLock(uid, slot, locked);
        }
    }

    /// <summary>Остаток хладагента в контейнере (ед).</summary>
    private float GetCoolant(Entity<AnCoArdonReactorComponent> ent, out Entity<Content.Shared.Chemistry.Components.SolutionComponent>? solution)
    {
        return GetCoolant(ent, out solution, out _);
    }

    private float GetCoolant(Entity<AnCoArdonReactorComponent> ent,
        out Entity<Content.Shared.Chemistry.Components.SolutionComponent>? solution,
        out float max)
    {
        solution = null;
        max = 0f;

        if (_itemSlots.GetItemOrNull(ent, AnCoArdonReactorComponent.CoolantSlot) is not { } container)
            return 0f;

        if (!_solutions.TryGetSolution(container, ent.Comp.CoolantSolution, out solution, out var sol))
            return 0f;

        max = sol.MaxVolume.Float();
        return sol.GetTotalPrototypeQuantity(ent.Comp.CoolantReagent).Float();
    }

    private void UpdateLight(Entity<AnCoArdonReactorComponent> ent)
    {
        var (color, energy) = ent.Comp.State switch
        {
            AnCoReactorState.Overheat => (LightDanger, 4f),
            AnCoReactorState.Running => (LightRunning, 1.5f + 2f * AnCoArdonReactorModel.ActiveCount(ent.Comp.Rods) / AnCoArdonReactorComponent.RodCount),
            AnCoReactorState.Igniting => (LightRunning, 1f),
            _ => (LightIdle, 0.8f),
        };

        _light.SetColor(ent, color);
        _light.SetEnergy(ent, energy);
        _appearance.SetData(ent, AnCoReactorVisuals.Working, ent.Comp.State != AnCoReactorState.Off);
        _ambient.SetAmbience(ent, ent.Comp.State != AnCoReactorState.Off);
    }

    private void UpdateUi(Entity<AnCoArdonReactorComponent> ent)
    {
        if (!_ui.IsUiOpen(ent.Owner, AnCoArdonReactorUiKey.Key))
            return;

        var comp = ent.Comp;
        var s = comp.Settings;
        var coolant = GetCoolant(ent, out _, out var coolantMax);
        var hasContainer = _itemSlots.GetItemOrNull(ent, AnCoArdonReactorComponent.CoolantSlot) != null;

        var output = 0f;
        var load = 0f;
        if (TryComp<PowerSupplierComponent>(ent, out var supplier))
        {
            output = supplier.MaxSupply;
            load = supplier.CurrentSupply;
        }

        var rods = new AnCoReactorRod[AnCoArdonReactorComponent.RodCount];
        for (var i = 0; i < rods.Length; i++)
        {
            rods[i] = comp.Rods[i].Clone();
        }

        var state = new AnCoArdonReactorBoundUserInterfaceState(
            rods,
            comp.State,
            comp.AutoMode,
            comp.IgnitionProgress,
            AnCoArdonReactorModel.Temperature(comp.Rods, s),
            s.WarningTemperature,
            s.CriticalTemperature,
            comp.CriticalTime > 0f ? MathF.Max(0f, s.MeltdownTime - comp.CriticalTime) : -1f,
            hasContainer,
            coolant,
            coolantMax,
            output,
            load);

        _ui.SetUiState(ent.Owner, AnCoArdonReactorUiKey.Key, state);
    }

    private static int RodIndex(string containerId)
    {
        return Array.IndexOf(AnCoArdonReactorComponent.RodSlots, containerId);
    }
}
