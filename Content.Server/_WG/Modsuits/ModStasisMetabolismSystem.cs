using Content.Shared._WG.Modsuits.Modules;
using Content.Shared.Body.Events;
using Content.Shared.Body.Systems;

namespace Content.Server._WG.Modsuits;

/// <summary>
/// Slows a body's metabolism while it sits in a MOD stasis bag, using the metabolizer's own multiplier event.
/// StarHorizon: rewritten for the Get/Apply metabolic multiplier events the stasis bed uses here.
/// </summary>
public sealed partial class ModStasisMetabolismSystem : EntitySystem
{
    [Dependency] private SharedMetabolizerSystem _metabolizer = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ModInStasisComponent, ComponentStartup>(OnStasisStartup);
        SubscribeLocalEvent<ModInStasisComponent, ComponentShutdown>(OnStasisShutdown);
        SubscribeLocalEvent<ModInStasisComponent, GetMetabolicMultiplierEvent>(OnGetMultiplier);
    }

    private void OnStasisStartup(Entity<ModInStasisComponent> ent, ref ComponentStartup args)
    {
        _metabolizer.UpdateMetabolicMultiplier(ent);
    }

    private void OnStasisShutdown(Entity<ModInStasisComponent> ent, ref ComponentShutdown args)
    {
        if (!TerminatingOrDeleted(ent))
            _metabolizer.UpdateMetabolicMultiplier(ent);
    }

    private void OnGetMultiplier(Entity<ModInStasisComponent> ent, ref GetMetabolicMultiplierEvent args)
    {
        // Still attached while shutting down; stop counting it then.
        if (ent.Comp.LifeStage >= ComponentLifeStage.Stopping)
            return;

        args.Multiplier *= ent.Comp.Multiplier;
    }
}
