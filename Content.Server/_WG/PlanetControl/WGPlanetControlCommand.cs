using System.Globalization;
using System.Linq;
using Content.Server.Administration;
using Content.Server.Atmos.Components;
using Content.Server.Atmos.EntitySystems;
using Content.Server.Weather;
using Content.Shared.Atmos;
using Content.Shared.Administration;
using Content.Shared.Gravity;
using Content.Shared.Parallax.Biomes;
using Content.Shared.Weather;
using Robust.Shared.Console;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._WG.PlanetControl;

/// <summary>
/// StarHorizon: the admin's hand on a planet's sky: weather, light, air temperature and gravity of a map that has a biome.
/// The planet control window runs this command. After Wolfgate's planet control, which needs its own planet systems.
/// </summary>
[AdminCommand(AdminFlags.Admin)]
public sealed partial class WGPlanetControlCommand : LocalizedEntityCommands
{
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private WeatherSystem _weather = default!;
    [Dependency] private AtmosphereSystem _atmosphere = default!;

    public const float MinTemperature = 1f;
    public const float MaxTemperature = 2000f;

    public override string Command => "wg_planetcontrol";

    public override void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length == 0 || args[0] == "list")
        {
            List(shell);
            return;
        }

        var id = 0;
        EntityUid? map = null;
        if (args.Length >= 2 && int.TryParse(args[1], out id))
            map = _maps.GetMapOrInvalid(new MapId(id));
        if (map is not { } planet || !EntityManager.HasComponent<BiomeComponent>(planet))
        {
            shell.WriteError(Loc.GetString("cmd-wg_planetcontrol-no-planet"));
            return;
        }

        switch (args[0])
        {
            case "weather":
                SetWeather(shell, new MapId(id), args);
                return;
            case "light":
                if (args.Length != 3 || !Color.TryParse(args[2], out var color))
                    break;
                _maps.SetAmbientLight(new MapId(id), color);
                shell.WriteLine(Loc.GetString("cmd-wg_planetcontrol-light", ("color", color.ToHex())));
                return;
            case "temperature":
                if (args.Length != 3 || !float.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var kelvin))
                    break;
                SetTemperature(shell, planet, Math.Clamp(kelvin, MinTemperature, MaxTemperature));
                return;
            case "gravity":
                if (args.Length != 3 || args[2] is not ("on" or "off"))
                    break;
                SetGravity(shell, planet, args[2] == "on");
                return;
        }

        shell.WriteError(Help);
    }

    private void List(IConsoleShell shell)
    {
        var query = EntityManager.AllEntityQueryEnumerator<BiomeComponent, MapComponent>();
        var any = false;
        while (query.MoveNext(out var uid, out _, out var map))
        {
            any = true;
            shell.WriteLine($"{(int) map.MapId}: {EntityManager.GetComponent<MetaDataComponent>(uid).EntityName}");
        }

        if (!any)
            shell.WriteLine(Loc.GetString("cmd-wg_planetcontrol-none"));
    }

    private void SetWeather(IConsoleShell shell, MapId id, string[] args)
    {
        if (args.Length is < 3 or > 4)
        {
            shell.WriteError(Help);
            return;
        }

        if (args[2] == "clear")
        {
            _weather.SetWeather(id, null, null);
            shell.WriteLine(Loc.GetString("cmd-wg_planetcontrol-weather-clear"));
            return;
        }

        var seconds = 600f;
        if (!_prototypes.TryIndex<WeatherPrototype>(args[2], out var weather)
            || args.Length == 4 && !float.TryParse(args[3], NumberStyles.Float, CultureInfo.InvariantCulture, out seconds))
        {
            shell.WriteError(Loc.GetString("cmd-wg_planetcontrol-weather-unknown", ("id", args[2])));
            return;
        }

        seconds = Math.Clamp(seconds, 1f, 86400f);
        _weather.SetWeather(id, weather, _timing.CurTime + TimeSpan.FromSeconds(seconds));
        shell.WriteLine(Loc.GetString("cmd-wg_planetcontrol-weather", ("id", weather.ID), ("seconds", (int) seconds)));
    }

    private void SetTemperature(IConsoleShell shell, EntityUid map, float kelvin)
    {
        if (!EntityManager.TryGetComponent(map, out MapAtmosphereComponent? atmosphere) || atmosphere.Space)
        {
            shell.WriteError(Loc.GetString("cmd-wg_planetcontrol-no-air"));
            return;
        }

        var current = atmosphere.Mixture;
        // A map's mixture is immutable and clones to itself, so the copy is made by hand.
        var mixture = new GasMixture { Volume = current.Volume };
        mixture.CopyFrom(current);
        mixture.Temperature = kelvin;
        _atmosphere.SetMapGasMixture(map, mixture, atmosphere);
        shell.WriteLine(Loc.GetString("cmd-wg_planetcontrol-temperature", ("kelvin", kelvin.ToString("F1", CultureInfo.InvariantCulture))));
    }

    private void SetGravity(IConsoleShell shell, EntityUid map, bool on)
    {
        var gravity = EntityManager.EnsureComponent<GravityComponent>(map);
        // The map's pull is its own, not a generator's, so no refresh may switch it back.
        gravity.Inherent = true;
        if (gravity.Enabled != on)
        {
            gravity.Enabled = on;
            var ev = new GravityChangedEvent(map, on);
            EntityManager.EventBus.RaiseLocalEvent(map, ref ev, true);
        }

        EntityManager.Dirty(map, gravity);
        shell.WriteLine(Loc.GetString(on ? "cmd-wg_planetcontrol-gravity-on" : "cmd-wg_planetcontrol-gravity-off"));
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        switch (args.Length)
        {
            case 1:
                return CompletionResult.FromOptions(new[] { "list", "weather", "light", "temperature", "gravity" });
            case 2:
                var maps = new List<CompletionOption>();
                var query = EntityManager.AllEntityQueryEnumerator<BiomeComponent, MapComponent>();
                while (query.MoveNext(out var uid, out _, out var map))
                    maps.Add(new CompletionOption(((int) map.MapId).ToString(), EntityManager.GetComponent<MetaDataComponent>(uid).EntityName));
                return CompletionResult.FromHintOptions(maps, Loc.GetString("cmd-wg_planetcontrol-hint-map"));
            case 3 when args[0] == "weather":
                return CompletionResult.FromOptions(_prototypes.EnumeratePrototypes<WeatherPrototype>().Select(p => p.ID).Append("clear"));
            case 3 when args[0] == "gravity":
                return CompletionResult.FromOptions(new[] { "on", "off" });
            default:
                return CompletionResult.Empty;
        }
    }
}
