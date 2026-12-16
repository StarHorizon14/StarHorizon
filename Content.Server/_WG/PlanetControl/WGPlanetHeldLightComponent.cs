namespace Content.Server._WG.PlanetControl;

/// <summary>StarHorizon: a planet whose day cycle an admin stopped on a colour; holds the planet's own colour.</summary>
[RegisterComponent]
public sealed partial class WGPlanetHeldLightComponent : Component
{
    [DataField]
    public Color Original;
}
