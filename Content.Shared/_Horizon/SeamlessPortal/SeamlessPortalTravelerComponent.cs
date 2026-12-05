using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.SeamlessPortal;

/// <summary>
/// Added to entities close to a seamless portal, remembers on which side of it they are
/// so crossing the line can be detected (and predicted) reliably.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SeamlessPortalTravelerComponent : Component
{
    [DataField, AutoNetworkedField]
    public EntityUid? Portal;

    /// <summary>
    /// The side of <see cref="Portal"/> the entity was on last tick, 1 or -1.
    /// </summary>
    [DataField, AutoNetworkedField]
    public sbyte Side;

    /// <summary>
    /// If set, crossing <see cref="Portal"/> does nothing until the entity leaves its area.
    /// Used for pulled entities which got moved through together with their puller
    /// while still being on the "wrong" side of the exit.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool Suppressed;
}
