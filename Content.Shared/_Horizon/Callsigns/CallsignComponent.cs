using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.Callsigns;

/// <summary>
/// A character's callsign, which they can choose to show instead of their name when examined.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(CallsignSystem))]
public sealed partial class CallsignComponent : Component
{
    [DataField, AutoNetworkedField]
    public string Callsign = string.Empty;

    /// <summary>Whether examining shows the callsign rather than the name.</summary>
    [DataField, AutoNetworkedField]
    public bool Shown;
}
