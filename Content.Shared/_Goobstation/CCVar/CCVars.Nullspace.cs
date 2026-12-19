using Robust.Shared.Configuration;

namespace Content.Shared._Goobstation.CCVar; // GOOB-PORT: where this repo declares GoobCVars

public sealed partial class GoobCVars
{
    public static readonly CVarDef<float> NullspaceSensitivity =
        CVarDef.Create("nullspace.sensitivity", 0.0007f, CVar.CLIENTONLY | CVar.ARCHIVE);
}
