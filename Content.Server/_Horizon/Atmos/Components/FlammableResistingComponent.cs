namespace Content.Server._Horizon.Atmos.Components;

/// <summary>
/// Horizon: added to a burning entity while it is resisting the fire (stop, drop and roll).
/// Replaces the old TimerComponent-based delay; only entities that are actually resisting carry it,
/// so the update loop doesn't have to look at every flammable entity.
/// </summary>
[RegisterComponent, UnsavedComponent]
public sealed partial class FlammableResistingComponent : Component
{
    /// <summary>
    /// When resisting ends and a fire stack is removed.
    /// </summary>
    [ViewVariables]
    public TimeSpan EndTime;
}
