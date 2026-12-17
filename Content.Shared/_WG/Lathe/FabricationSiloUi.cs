using Robust.Shared.Serialization;

namespace Content.Shared._WG.Lathe;

/// <summary>
/// Ejects one stored part or stack.
/// </summary>
[Serializable, NetSerializable]
public sealed class EjectFabricationSiloPartMessage(NetEntity part) : BoundUserInterfaceMessage
{
    /// <summary>
    /// The stored part to eject.
    /// </summary>
    public readonly NetEntity Part = part;
}
