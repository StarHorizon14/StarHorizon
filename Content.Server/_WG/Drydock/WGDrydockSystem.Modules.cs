using Content.Shared._WG.Drydock;

namespace Content.Server._WG.Drydock;

// WG-PORT(ShipModules): the module slots of a ship are not ported, so a drydock fits no ship modules. Wolfgate's
// WGDrydockSystem.Modules.cs fitted them as refit-kind crane jobs; these stand-ins keep the other drydock paths whole.
public sealed partial class WGDrydockSystem
{
    private void InitializeModules()
    {
    }

    private string? BuildModuleWork(EntityUid ship, WGDrydockConsoleComponent comp, int slot, string moduleId,
        out List<WGDrydockWorkItem> items)
    {
        items = new List<WGDrydockWorkItem>();
        return Loc.GetString("drydock-console-nothing-to-repair");
    }

    /// <summary>Fits a finished module job's module, if the item is one: never, without ship modules.</summary>
    private bool TryApplyModule(WGDrydockWorkItem item) => false;

    private bool ModuleRefused(WGDrydockWorkItem item) => false;

    /// <summary>The service record's name for a work order: the refit id or a repair.</summary>
    private string ServiceName(string? upgrade) => upgrade ?? Loc.GetString("wg-ship-service-repair");

    private void AddModuleState(EntityUid console, WGDrydockConsoleState state, EntityUid? ship, WGDrydockConsoleComponent comp,
        WGDrydockMaterialPaymentComponent? pay)
    {
    }

    private void OnRemoveModule(EntityUid uid, WGDrydockConsoleComponent comp, WGDrydockRemoveModuleMessage args)
    {
    }
}
