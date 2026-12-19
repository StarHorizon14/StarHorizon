using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server._Horizon.ExpeditionWaves;

/// <summary>
/// On an expedition map: drops waves of the mission's faction near the players in drop pods.
/// Added when a shuttle lands on the expedition.
/// </summary>
[RegisterComponent, AutoGenerateComponentPause]
public sealed partial class ExpeditionWavesComponent : Component
{
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextWave;

    [DataField]
    public int Wave;

    [DataField]
    public TimeSpan FirstWaveMin = TimeSpan.FromMinutes(3);

    [DataField]
    public TimeSpan FirstWaveMax = TimeSpan.FromMinutes(5);

    [DataField]
    public TimeSpan IntervalMin = TimeSpan.FromMinutes(5);

    [DataField]
    public TimeSpan IntervalMax = TimeSpan.FromMinutes(8);

    /// <summary>Share of the difficulty's mob budget one wave spends.</summary>
    [DataField]
    public float BudgetFraction = 0.3f;

    /// <summary>No pod lands closer than this to a landed shuttle, in metres.</summary>
    [DataField]
    public float ShuttleSafeRadius = 50f;

    [DataField]
    public int MobsPerPod = 3;

    /// <summary>How far from the player a pod lands, in metres.</summary>
    [DataField]
    public float DropMinRange = 6f;

    [DataField]
    public float DropMaxRange = 14f;

    [DataField]
    public EntProtoId Pod = "HorizonExpeditionWavePod";
}
