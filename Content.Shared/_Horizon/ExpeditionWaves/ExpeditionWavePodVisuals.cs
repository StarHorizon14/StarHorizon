using Robust.Shared.Serialization;

namespace Content.Shared._Horizon.ExpeditionWaves;

[Serializable, NetSerializable]
public enum ExpeditionWavePodVisuals : byte
{
    Stage,
}

/// <summary>
/// What a wave pod shows: the landing mark, nothing while its fall animation plays, then the pod shut and open.
/// </summary>
[Serializable, NetSerializable]
public enum ExpeditionWavePodStage : byte
{
    Marked,
    Falling,
    Landed,
    Open,
}
