using Robust.Shared.Configuration;

namespace Content.Shared._Shitmed.CCVar;

/// <summary>
/// Settings of the Shitmed surgery.
/// </summary>
[CVarDefs]
public sealed class ShitmedCVars
{
    /// <summary>
    /// Whether a person may operate on themselves.
    /// </summary>
    public static readonly CVarDef<bool> CanOperateOnSelf =
        CVarDef.Create("surgery.can_operate_on_self", true, CVar.SERVERONLY);
}
