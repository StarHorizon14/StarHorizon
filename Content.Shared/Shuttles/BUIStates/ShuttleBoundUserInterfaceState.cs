using Content.Shared._Mono.FireControl; // Lua
using Content.Shared.Shuttles.UI.MapObjects;
using Robust.Shared.Serialization;

namespace Content.Shared.Shuttles.BUIStates;

[Serializable, NetSerializable]
public sealed class ShuttleBoundUserInterfaceState : BoundUserInterfaceState
{
    // WOLFGATE(Cockpit) START: include confirmed autopilot activity in the initial helm state.
    /// <summary>Null means this console has no available autopilot.</summary>
    public bool? CockpitAutopilotActive;
    // WOLFGATE END
    public NavInterfaceState NavState;
    public ShuttleMapInterfaceState MapState;
    public DockingInterfaceState DockState;
    public bool Broken; // Horizon tweak
    public bool FireControlConnected; // Lua
    public FireControllableEntry[]? FireControllables; // Lua
    // WOLFGATE(TractorBeam) START: expose active tractor sources to the captured ship's helm
    /// <summary>Names of the distinct ships currently applying an active tractor beam to this shuttle.</summary>
    public string[] TractorSources = Array.Empty<string>();
    // WOLFGATE END
    public Content.Shared._WG.BoardingAction.WGBoardingHelmState? Boarding; // WOLFGATE(BoardingAction): hacks and disruption, for the helm banner.

    public ShuttleBoundUserInterfaceState(NavInterfaceState navState, ShuttleMapInterfaceState mapState, DockingInterfaceState dockState, bool broken, bool fireControlConnected = false, FireControllableEntry[]? fireControllables = null)   // Horizon - broken bool
    {
        NavState = navState;
        MapState = mapState;
        DockState = dockState;
        Broken = broken;    // Horizon
        FireControlConnected = fireControlConnected; // Lua
        FireControllables = fireControllables; // Lua
    }
}
