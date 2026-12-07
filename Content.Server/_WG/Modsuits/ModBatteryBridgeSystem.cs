using Content.Server.Power.Components;
using Content.Server.Power.EntitySystems;
using Content.Shared._WG.Modsuits.Support;

namespace Content.Server._WG.Modsuits;

/// <summary>StarHorizon: server side of the MODsuit battery bridge, backed by the fork's server-only batteries.</summary>
public sealed class ModBatteryBridgeSystem : SharedModBatteryBridgeSystem
{
    [Dependency] private BatterySystem _battery = default!;

    public override bool HasBattery(EntityUid uid) => HasComp<BatteryComponent>(uid);

    public override float GetCharge(EntityUid uid) =>
        TryComp<BatteryComponent>(uid, out var battery) ? battery.CurrentCharge : 0f;

    public override float GetMaxCharge(EntityUid uid) =>
        TryComp<BatteryComponent>(uid, out var battery) ? battery.MaxCharge : 0f;

    public override bool TryUseCharge(EntityUid uid, float amount) => _battery.TryUseCharge(uid, amount);

    public override void ChangeCharge(EntityUid uid, float delta) => _battery.ChangeCharge(uid, delta);

    public override void SetMaxCharge(EntityUid uid, float max) => _battery.SetMaxCharge(uid, max);
}
