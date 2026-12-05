namespace Content.Shared._Horizon.SeamlessPortal;

/// <summary>
/// One end of a seamless portal opening. Two markers with the same <see cref="Id"/>
/// (one <see cref="SeamlessPortalMarkerEnd.Start"/>, one <see cref="SeamlessPortalMarkerEnd.End"/>)
/// form an opening; the opening is linked to the one whose <see cref="Id"/> equals <see cref="Link"/>.
/// </summary>
/// <remarks>
/// Mark both openings in the same direction (start -> end), otherwise players get rotated
/// when they walk through and the camera turns with them.
/// </remarks>
[RegisterComponent]
public sealed partial class SeamlessPortalMarkerComponent : Component
{
    /// <summary>
    /// Name of the opening this marker belongs to.
    /// </summary>
    [DataField(required: true)]
    public string Id = string.Empty;

    /// <summary>
    /// Name of the opening on the other side.
    /// </summary>
    [DataField(required: true)]
    public string Link = string.Empty;

    [DataField]
    public SeamlessPortalMarkerEnd End = SeamlessPortalMarkerEnd.Start;

    /// <summary>
    /// The opening spawned from this marker, if any.
    /// </summary>
    [ViewVariables]
    public EntityUid? Portal;
}

public enum SeamlessPortalMarkerEnd : byte
{
    Start,
    End,
}
