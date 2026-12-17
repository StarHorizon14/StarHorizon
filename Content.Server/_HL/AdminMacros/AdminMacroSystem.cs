// Ported from HardLight (AGPL-3.0).
using System.IO;
using System.Linq;
using Content.Server.Administration.Managers;
using Content.Shared._HL.AdminMacros;
using Content.Shared.Administration;
using Robust.Server.Player;
using Robust.Shared.ContentPack;
using Robust.Shared.Player;
using Robust.Shared.Utility;

namespace Content.Server._HL.AdminMacros;

/// <summary>
/// Admin-wide console macro library, stored in the server's user data.
/// </summary>
public sealed partial class AdminMacroSystem : EntitySystem
{
    [Dependency] private IAdminManager _admin = default!;
    [Dependency] private IPlayerManager _players = default!;
    [Dependency] private IResourceManager _resources = default!;

    private static readonly ResPath MacrosPath = new("/shared_admin_macros.txt");

    private readonly Dictionary<string, SharedAdminMacroState> _macros = new(StringComparer.OrdinalIgnoreCase);

    public override void Initialize()
    {
        base.Initialize();

        SubscribeNetworkEvent<RequestSharedAdminMacrosMessage>(OnRequest);
        SubscribeNetworkEvent<UpsertSharedAdminMacroMessage>(OnUpsert);
        SubscribeNetworkEvent<DeleteSharedAdminMacroMessage>(OnDelete);

        Load();
    }

    private bool CanManage(ICommonSession session)
    {
        return _admin.HasAdminFlag(session, AdminFlags.Admin);
    }

    private void OnRequest(RequestSharedAdminMacrosMessage message, EntitySessionEventArgs args)
    {
        if (CanManage(args.SenderSession))
            SendState(args.SenderSession);
    }

    private void OnUpsert(UpsertSharedAdminMacroMessage message, EntitySessionEventArgs args)
    {
        if (!CanManage(args.SenderSession))
            return;

        var name = message.Name.Trim();
        var command = message.Command.Trim();
        if (name.Length == 0 || command.Length == 0)
            return;

        _macros[name] = new SharedAdminMacroState(name, command, args.SenderSession.Name);
        Persist();
        BroadcastState();
    }

    private void OnDelete(DeleteSharedAdminMacroMessage message, EntitySessionEventArgs args)
    {
        if (!CanManage(args.SenderSession) || !_macros.Remove(message.Name.Trim()))
            return;

        Persist();
        BroadcastState();
    }

    private SharedAdminMacroState[] OrderedMacros()
    {
        return _macros.Values.OrderBy(macro => macro.Name, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private void SendState(ICommonSession session)
    {
        RaiseNetworkEvent(new SharedAdminMacrosStateMessage(OrderedMacros()), session);
    }

    private void BroadcastState()
    {
        foreach (var session in _players.Sessions)
        {
            if (CanManage(session))
                SendState(session);
        }
    }

    private void Load()
    {
        _macros.Clear();

        try
        {
            if (!_resources.UserData.Exists(MacrosPath))
                return;

            using var reader = _resources.UserData.OpenText(MacrosPath);
            while (reader.ReadLine() is { } line)
            {
                var fields = line.Split('\t');
                if (fields.Length != 3)
                    continue;

                var name = AdminMacroFormat.Unescape(fields[0]).Trim();
                var command = AdminMacroFormat.Unescape(fields[1]).Trim();
                if (name.Length == 0 || command.Length == 0)
                    continue;

                _macros[name] = new SharedAdminMacroState(name, command, AdminMacroFormat.Unescape(fields[2]).Trim());
            }
        }
        catch (IOException e)
        {
            Log.Warning($"Failed to read shared admin macros: {e.Message}");
        }
    }

    private void Persist()
    {
        try
        {
            using var writer = _resources.UserData.OpenWriteText(MacrosPath);
            foreach (var macro in OrderedMacros())
            {
                writer.WriteLine(string.Join('\t',
                    AdminMacroFormat.Escape(macro.Name),
                    AdminMacroFormat.Escape(macro.Command),
                    AdminMacroFormat.Escape(macro.UpdatedBy)));
            }
        }
        catch (IOException e)
        {
            Log.Warning($"Failed to save shared admin macros: {e.Message}");
        }
    }
}
