// Ported from HardLight (AGPL-3.0).
using Content.Shared._HL.AdminMacros;

namespace Content.Client._HL.AdminMacros;

public sealed partial class AdminMacroSystem : EntitySystem
{
    public event Action<SharedAdminMacroState[]>? MacrosUpdated;

    public SharedAdminMacroState[] Macros { get; private set; } = Array.Empty<SharedAdminMacroState>();

    public override void Initialize()
    {
        base.Initialize();

        SubscribeNetworkEvent<SharedAdminMacrosStateMessage>(OnState);
    }

    private void OnState(SharedAdminMacrosStateMessage message)
    {
        Macros = message.Macros;
        MacrosUpdated?.Invoke(Macros);
    }

    public void Request()
    {
        RaiseNetworkEvent(new RequestSharedAdminMacrosMessage());
    }

    public void Upsert(string name, string command)
    {
        RaiseNetworkEvent(new UpsertSharedAdminMacroMessage(name, command));
    }

    public void Delete(string name)
    {
        RaiseNetworkEvent(new DeleteSharedAdminMacroMessage(name));
    }
}
