using System.Diagnostics.CodeAnalysis;
using Content.Shared.Actions;
using Content.Shared.Actions.Components;

namespace Content.Shared._WG.Modsuits.Support;

/// <summary>
/// StarHorizon: this fork's actions API dropped TryGetActionData for GetAction. Keeps the ported MODsuit call shape.
/// </summary>
public static class ModActionsCompat
{
    public static bool TryGetActionData(this SharedActionsSystem actions, EntityUid? uid,
        [NotNullWhen(true)] out ActionComponent? action, bool logError = true)
    {
        action = null;
        if (uid is not { } id || actions.GetAction(id, logError) is not { } ent)
            return false;

        action = ent.Comp;
        return true;
    }
}
