using Robust.Shared.GameStates;

namespace Content.Shared.Silicons.StationAi;

/// <summary>
/// Indicates this entity is currently held inside of a station AI core.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class StationAiHeldComponent : Component
{
    // Corvax-Next-AiRemoteControl-Start
    /// <summary>The borg or other body the AI is remote controlling, if any.</summary>
    [DataField]
    public EntityUid? CurrentConnectedEntity;
    // Corvax-Next-AiRemoteControl-End
}
