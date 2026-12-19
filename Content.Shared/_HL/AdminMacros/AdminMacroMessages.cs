// Ported from HardLight (AGPL-3.0).
using Robust.Shared.Serialization;

namespace Content.Shared._HL.AdminMacros;

[Serializable, NetSerializable]
public sealed class RequestSharedAdminMacrosMessage : EntityEventArgs
{
}

[Serializable, NetSerializable]
public sealed class UpsertSharedAdminMacroMessage(string name, string command) : EntityEventArgs
{
    public string Name { get; } = name;
    public string Command { get; } = command;
}

[Serializable, NetSerializable]
public sealed class DeleteSharedAdminMacroMessage(string name) : EntityEventArgs
{
    public string Name { get; } = name;
}

[Serializable, NetSerializable]
public sealed class SharedAdminMacroState(string name, string command, string updatedBy)
{
    public string Name { get; } = name;
    public string Command { get; } = command;
    public string UpdatedBy { get; } = updatedBy;
}

[Serializable, NetSerializable]
public sealed class SharedAdminMacrosStateMessage(SharedAdminMacroState[] macros) : EntityEventArgs
{
    public SharedAdminMacroState[] Macros { get; } = macros;
}
