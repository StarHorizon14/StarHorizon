using Content.Shared.Movement.Systems;

namespace Content.Shared._WG.Synthetics;

/// <summary>
/// The chassis's speed modifiers: overclocked servos, an open bay and low power. Shared so the client predicts the
/// same speed. The panel, the bay and the low-power system set the state and refresh; this is the one place any of
/// it is applied.
/// </summary>
public sealed class WGChassisPanelSpeedSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGChassisComponent, RefreshMovementSpeedModifiersEvent>(OnRefreshSpeed);
    }

    private void OnRefreshSpeed(Entity<WGChassisComponent> ent, ref RefreshMovementSpeedModifiersEvent args)
    {
        if (ent.Comp.Overclocked)
            args.ModifySpeed(ent.Comp.OverclockSpeed, ent.Comp.OverclockSpeed);

        if (ent.Comp.BayOpen)
            args.ModifySpeed(ent.Comp.BayOpenSpeed, ent.Comp.BayOpenSpeed);

        if (TryComp(ent, out WGLowPowerComponent? lowPower))
        {
            // StarHorizon: an empty cell multiplies the speed by zero here, so SharedSiliconChargeSystem steps aside
            // while the chassis is on low power and this is the whole slowdown.
            args.ModifySpeed(lowPower.Speed, lowPower.Speed);
        }
    }
}
