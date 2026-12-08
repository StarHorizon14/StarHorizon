#if !WG_PORT_SHIPCOMMANDPRESETS
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Content.Server.Database;

public sealed record WGStoredShipPreset(string Name, DateTime Saved);

/// <summary>
/// WG-PORT(ShipCommandPresets): Wolfgate stores ship console presets in a database table of its own, which
/// StarHorizon does not have. Until the table is ported, presets are kept in memory instead: they last until the
/// server restarts. The table version is ServerDbManager.ShipCommand.cs, behind WG_PORT_SHIPCOMMANDPRESETS.
/// </summary>
public static class WGShipCommandPresetStore
{
    private static readonly Dictionary<(Guid User, string Vessel), Dictionary<string, (string Data, DateTime Saved)>> Presets = new();

    private static Dictionary<string, (string Data, DateTime Saved)>? List(Guid userId, string vessel, bool create)
    {
        lock (Presets)
        {
            if (Presets.TryGetValue((userId, vessel), out var list) || !create)
                return list;

            return Presets[(userId, vessel)] = new();
        }
    }

    public static Task<string?> GetShipCommandPresetAsync(this IServerDbManager db, Guid userId, string vessel, string name,
        CancellationToken cancel = default)
    {
        lock (Presets)
        {
            return Task.FromResult(List(userId, vessel, false)?.TryGetValue(name, out var preset) == true ? preset.Data : null);
        }
    }

    public static Task<List<WGStoredShipPreset>> GetShipCommandPresetsAsync(this IServerDbManager db, Guid userId, string vessel,
        CancellationToken cancel = default)
    {
        lock (Presets)
        {
            var list = List(userId, vessel, false);
            return Task.FromResult(list == null
                ? new List<WGStoredShipPreset>()
                : list.Select(p => new WGStoredShipPreset(p.Key, p.Value.Saved)).OrderBy(p => p.Name).ToList());
        }
    }

    public static Task SaveShipCommandPresetAsync(this IServerDbManager db, Guid userId, string vessel, string name, string data,
        CancellationToken cancel = default)
    {
        lock (Presets)
        {
            List(userId, vessel, true)![name] = (data, DateTime.UtcNow);
        }

        return Task.CompletedTask;
    }

    public static Task<bool> DeleteShipCommandPresetAsync(this IServerDbManager db, Guid userId, string vessel, string name,
        CancellationToken cancel = default)
    {
        lock (Presets)
        {
            return Task.FromResult(List(userId, vessel, false)?.Remove(name) == true);
        }
    }
}
#endif
