using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.SeamlessPortal;

/// <summary>
/// A seamless portal opening: a line segment along the entity's local X axis, centered on the entity.
/// Anything crossing it continues from the same place of the <see cref="Linked"/> opening,
/// keeping its velocity, and the other side can be seen and lit through it.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SeamlessPortalComponent : Component
{
    /// <summary>
    /// The opening on the other side.
    /// </summary>
    [DataField, AutoNetworkedField]
    public EntityUid? Linked;

    /// <summary>
    /// Half of the opening length, in tiles.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float HalfWidth = 1f;

    /// <summary>
    /// Name of this opening (server only, used for linking).
    /// </summary>
    [DataField]
    public string? PortalId;

    /// <summary>
    /// Name of the opening to link to (server only).
    /// </summary>
    [DataField]
    public string? LinkId;
}
