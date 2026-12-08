using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;

namespace Content.Client._WG.ShipAccess;

/// <summary>
/// StarHorizon: Wolfgate refits the access tab in its cockpit instrument style (WG-PORT(CombatConsole)). StarHorizon
/// has no instrument theme, so the tab keeps the station's own look and these hooks do nothing.
/// </summary>
public sealed partial class ShipAccessScreen
{
    private void WgRefitInstruments()
    {
    }

    private static void WgStyleAccess(Control control)
    {
    }

    private static Control WgAccessPersonRow(BoxContainer row) => row;
}
