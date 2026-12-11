using Content.Shared._WG.Drydock;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._WG.Drydock;

// WG-PORT(ShipModules): the module slots of a ship are not ported, so the console shows no module row or drawer.
public sealed partial class WGDrydockConsoleWindow
{
    /// <summary>Raised with the slot when a module slot's remove key is pressed.</summary>
    public event Action<int>? OnModuleRemovePressed;

    private readonly BoxContainer _moduleSection = new() { Orientation = BoxContainer.LayoutOrientation.Vertical };
    private readonly Control _moduleDrawer = new();

    private void BuildModules()
    {
    }

    private void UpdateModules(WGDrydockConsoleState state, bool blocked)
    {
    }
}
