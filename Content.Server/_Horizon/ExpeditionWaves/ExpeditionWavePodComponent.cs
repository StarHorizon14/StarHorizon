using Content.Shared._Horizon.ExpeditionWaves;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server._Horizon.ExpeditionWaves;

/// <summary>
/// A drop pod carrying wave mobs: shows where it will land, falls, lands and lets them out.
/// </summary>
[RegisterComponent, AutoGenerateComponentPause]
public sealed partial class ExpeditionWavePodComponent : Component
{
    [DataField]
    public List<EntProtoId> Cargo = new();

    /// <summary>The player the cargo goes after.</summary>
    [DataField]
    public EntityUid? Target;

    [DataField]
    public ExpeditionWavePodStage Stage = ExpeditionWavePodStage.Marked;

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextStage;

    /// <summary>How long the landing mark shows before the pod falls.</summary>
    [DataField]
    public TimeSpan MarkTime = TimeSpan.FromSeconds(3);

    /// <summary>Length of the fall animation.</summary>
    [DataField]
    public TimeSpan FallTime = TimeSpan.FromSeconds(1.81);

    /// <summary>How long the pod stays shut after landing.</summary>
    [DataField]
    public TimeSpan OpenDelay = TimeSpan.FromSeconds(1.5);

    /// <summary>How long the empty pod lies around.</summary>
    [DataField]
    public TimeSpan EmptyLifetime = TimeSpan.FromMinutes(2);

    [DataField]
    public EntProtoId FallEffect = "HorizonExpeditionWavePodFall";

    [DataField]
    public SoundSpecifier? LandSound = new SoundCollectionSpecifier("Explosion", AudioParams.Default.WithVolume(-4f));
}
