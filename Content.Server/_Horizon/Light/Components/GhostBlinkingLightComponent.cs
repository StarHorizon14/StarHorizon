namespace Content.Server._Horizon.Light.Components;

/// <summary>
/// Horizon: added to a light that is blinking because of a ghost "boo".
/// Replaces the old TimerComponent-based delay; only blinking lights carry it,
/// so the update loop doesn't have to look at every light.
/// </summary>
[RegisterComponent, UnsavedComponent]
public sealed partial class GhostBlinkingLightComponent : Component
{
    /// <summary>
    /// When the light stops blinking.
    /// </summary>
    [ViewVariables]
    public TimeSpan EndTime;
}
