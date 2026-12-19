using Robust.Shared.GameStates;

namespace Content.Shared._Horizon.ExpeditionWaves;

/// <summary>
/// On an expedition map while a wave is on: from its pods' drop until its last mob is dead or gone.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class ExpeditionWaveActiveComponent : Component;
