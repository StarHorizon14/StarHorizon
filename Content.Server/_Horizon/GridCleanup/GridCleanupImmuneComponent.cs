namespace Content.Server._Horizon.GridCleanup;

/// <summary>
/// WOLFGATE(Vehicles): a grid with this component is never cleaned up by <see cref="GridCleanupSystem"/>,
/// whatever its size. Vehicle interiors carry it.
/// </summary>
[RegisterComponent]
public sealed partial class GridCleanupImmuneComponent : Component;
