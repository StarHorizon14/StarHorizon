using Content.Server.NPC.HTN;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server._Horizon.ExpeditionWaves;

/// <summary>
/// A mob dropped by an expedition wave: never sleeps, always goes after a player and, when it cannot get to them,
/// is dropped again near them.
/// </summary>
[RegisterComponent, AutoGenerateComponentPause]
public sealed partial class ExpeditionWaveMobComponent : Component
{
    /// <summary>The prototype it was spawned from, to drop it again.</summary>
    [DataField]
    public EntProtoId Proto;

    [DataField]
    public EntityUid? Target;

    /// <summary>Whether it is walking to the target on its chase task rather than running its own AI.</summary>
    [DataField]
    public bool Chasing;

    /// <summary>The mob's own HTN root, given back when it can fight.</summary>
    [ViewVariables]
    public HTNCompoundTask? OwnRoot;

    /// <summary>The closest it got to the target since it last made progress.</summary>
    [DataField]
    public float BestDistance = float.MaxValue;

    /// <summary>When it is dropped again if it does not get closer.</summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan StuckAt;

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextCheck;
}
