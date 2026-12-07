using Content.Shared._WG.Modsuits.Support;

namespace Content.Client._WG.Modsuits;

/// <summary>
/// StarHorizon: the client has no batteries in this fork. It reports none, so MODsuit prediction uses the suit's
/// networked charge and leaves every real charge change to the server.
/// </summary>
public sealed class ModBatteryBridgeSystem : SharedModBatteryBridgeSystem
{
    public override bool HasBattery(EntityUid uid) => false;
    public override float GetCharge(EntityUid uid) => 0f;
    public override float GetMaxCharge(EntityUid uid) => 0f;
    public override bool TryUseCharge(EntityUid uid, float amount) => false;
    public override void ChangeCharge(EntityUid uid, float delta) { }
    public override void SetMaxCharge(EntityUid uid, float max) { }
}
