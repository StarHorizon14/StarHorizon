using Content.Server.Salvage.Expeditions;
using Content.Server.Shuttles.Events;
using Content.Shared._Horizon.ExpeditionMusic;

namespace Content.Server._Horizon.ExpeditionMusic;

/// <summary>
/// Помечает шаттл, который прыгнул в БСС на экспедицию или с неё (<see cref="ExpeditionFlightComponent"/>),
/// до выхода из прыжка.
/// </summary>
public sealed class ExpeditionFlightSystem : EntitySystem
{
    public override void Initialize()
    {
        SubscribeLocalEvent<FTLStartedEvent>(OnFTLStarted);
        SubscribeLocalEvent<FTLCompletedEvent>(OnFTLCompleted);
    }

    private void OnFTLStarted(ref FTLStartedEvent args)
    {
        var target = args.TargetCoordinates.EntityId;
        if (HasComp<SalvageExpeditionComponent>(target)
            || TryComp(target, out TransformComponent? xform) && HasComp<SalvageExpeditionComponent>(xform.MapUid))
        {
            SetFlight(args.Entity, false);
        }
        else if (HasComp<SalvageExpeditionComponent>(args.FromMapUid))
        {
            SetFlight(args.Entity, true);
        }
    }

    private void SetFlight(EntityUid shuttle, bool leaving)
    {
        var flight = EnsureComp<ExpeditionFlightComponent>(shuttle);
        flight.Leaving = leaving;
        Dirty(shuttle, flight);
    }

    private void OnFTLCompleted(ref FTLCompletedEvent args)
    {
        RemCompDeferred<ExpeditionFlightComponent>(args.Entity);
    }
}
