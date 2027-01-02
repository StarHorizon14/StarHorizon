using Robust.Shared.GameStates;

namespace Content.Shared._WG.Traits;

/// <summary>
/// The Thieving trait: takes things off others faster. Unlike thieving gloves it is never silent, so the victim is still warned.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class WGDeftHandsComponent : Component
{
    /// <summary>What the strip time is multiplied by.</summary>
    [DataField]
    public float StripTimeMultiplier = 0.5f;
}
