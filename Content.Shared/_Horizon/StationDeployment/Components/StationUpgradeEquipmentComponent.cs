namespace Content.Shared._Horizon.StationDeployment.Components;

/// <summary>
/// Marks station upgrade equipment bought via the station control console and installed with the
/// placement camera. Also reserves its tiles: no other upgrade can be placed over it.
/// </summary>
[RegisterComponent]
public sealed partial class StationUpgradeEquipmentComponent : Component;
