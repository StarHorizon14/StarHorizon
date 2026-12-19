namespace Content.Shared._WG.Modsuits.Support;

/// <summary>
/// StarHorizon: batteries live only on the server in this fork, while the ported MODsuit code is shared.
/// Shared code reaches a battery through this bridge by entity; the server implements it with BatterySystem,
/// and the client reports no battery, so its predicted paths fall back to the suit's networked charge.
/// </summary>
public abstract class SharedModBatteryBridgeSystem : EntitySystem
{
    /// <summary>Whether the entity itself carries a battery.</summary>
    public abstract bool HasBattery(EntityUid uid);

    public abstract float GetCharge(EntityUid uid);

    public abstract float GetMaxCharge(EntityUid uid);

    /// <summary>Spends the amount if the battery holds it all, otherwise spends nothing.</summary>
    public abstract bool TryUseCharge(EntityUid uid, float amount);

    /// <summary>Adds (or with a negative value removes) charge, clamped to the battery's capacity.</summary>
    public abstract void ChangeCharge(EntityUid uid, float delta);

    public abstract void SetMaxCharge(EntityUid uid, float max);
}
