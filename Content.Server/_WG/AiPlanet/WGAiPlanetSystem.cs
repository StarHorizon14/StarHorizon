using System.Numerics;
using Content.Server._Horizon.Planet;
using Content.Server._WG.NpcCrew.Components;
using Content.Server._WG.NpcCrew.Systems;
using Content.Shared._WG.AiPlanet;
using Content.Server.Administration.Logs;
using Content.Server.Parallax;
using Content.Server.Station.Systems;
using Content.Shared._Horizon.Planet;
using Content.Shared.Database;
using Content.Shared.Mind;
using Content.Shared.NPC.Components;
using Content.Shared.NPC.Systems;
using Content.Shared.Parallax.Biomes;
using Content.Shared.Roles;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Server._WG.AiPlanet;

/// <summary>StarHorizon: creates a planet with NPC camps on it.</summary>
public sealed partial class WGAiPlanetSystem : EntitySystem
{
    [Dependency] private IAdminLogManager _adminLog = default!;
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private BiomeSystem _biome = default!;
    [Dependency] private NpcFactionSystem _factions = default!;
    [Dependency] private PlanetSystem _planets = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private SharedMindSystem _mind = default!;
    [Dependency] private StationSpawningSystem _spawning = default!;
    [Dependency] private WGCrewSystem _crew = default!;

    /// <summary>The camps set round the landing spot, each with where it lies from there.</summary>
    private static readonly (ProtoId<WGAiCampPrototype> Camp, Vector2 Offset)[] Layout =
    {
        ("WGAiCampOutpost", new Vector2(45f, 10f)),
        ("WGAiCampPirates", new Vector2(-30f, 55f)),
        ("WGAiCampMotorised", new Vector2(-50f, -45f)),
    };

    /// <summary>Tiles of cleared ground round a camp's centre.</summary>
    private const float CampRadius = 9f;

    private const float LandingRadius = 6f;

    private int _camps;

    /// <summary>Creates a new planet of the given kind, sets the camps on it and puts the player down in a new body.</summary>
    public bool TryCreate(ICommonSession player, ProtoId<PlanetPrototype> kind, out MapId mapId)
    {
        mapId = MapId.Nullspace;
        if (!_prototypes.HasIndex(kind))
            return false;

        // The round's own planet of this kind must stay the one the game knows by that name.
        var had = _planets.LoadedPlanets.TryGetValue(kind, out var original);
        var map = _planets.SpawnPlanet(kind);
        if (had)
            _planets.LoadedPlanets[kind] = original;
        else
            _planets.LoadedPlanets.Remove(kind);

        mapId = Comp<MapComponent>(map).MapId;

        foreach (var (camp, offset) in Layout)
        {
            if (_prototypes.TryIndex(camp, out var prototype))
                SpawnCamp(map, offset, prototype);
        }

        ClearGround(map, Vector2.Zero, LandingRadius);
        var body = Spawn("MobHuman", new EntityCoordinates(map, new Vector2(0.5f, 0.5f)));
        _spawning.EquipStartingGear(body, "PassengerGear");
        _mind.ControlMob(player.UserId, body);

        _adminLog.Add(LogType.AdminCommands, LogImpact.Medium, $"{player:player} created an AI planet ({kind}) on map {mapId}");
        return true;
    }

    private void SpawnCamp(EntityUid map, Vector2 centre, WGAiCampPrototype camp)
    {
        var tiles = ClearGround(map, centre, CampRadius);

        if (camp.Centre is { } fire)
            Spawn(fire, At(map, centre));

        // A broken ring of cover, with gaps to walk and shoot through.
        for (var i = 0; i < camp.CoverCount && camp.Cover.Count > 0; i++)
        {
            var angle = new Angle(Math.Tau * i / camp.CoverCount);
            Spawn(_random.Pick(camp.Cover), At(map, centre + angle.ToVec() * 6f));
        }

        var group = $"{camp.ID}-{++_camps}";
        var guards = _random.Next(camp.MinGuards, camp.MaxGuards + 1);
        for (var i = 0; i < guards; i++)
        {
            var angle = new Angle(Math.Tau * (i + 0.5f) / guards);
            SpawnGuard(camp, At(map, centre + angle.ToVec() * 3.5f), group);
        }

        if (camp.Vehicle is { } vehicle && tiles > 0)
            Spawn(vehicle, At(map, centre + new Vector2(CampRadius + 3f, 0f)));
    }

    private static EntityCoordinates At(EntityUid map, Vector2 position)
    {
        return new EntityCoordinates(map, MathF.Floor(position.X) + 0.5f, MathF.Floor(position.Y) + 0.5f);
    }

    /// <summary>Lays the planet's own ground in a circle and keeps its rocks and plants off it. Returns the tiles.</summary>
    private int ClearGround(EntityUid map, Vector2 centre, float radius)
    {
        var grid = Comp<MapGridComponent>(map);
        var biome = Comp<BiomeComponent>(map);
        var reach = radius + 4f;
        var bounds = new Box2(centre - new Vector2(reach), centre + new Vector2(reach));
        _biome.ReserveTiles(map, bounds, new List<(Vector2i, Tile)>(), biome, grid);

        var cleared = new List<EntityUid>();
        var count = 0;
        foreach (var tile in _maps.GetLocalTilesIntersecting(map, grid, bounds, false))
        {
            count++;
            var anchored = _maps.GetAnchoredEntitiesEnumerator(map, grid, tile.GridIndices);
            while (anchored.MoveNext(out var uid))
            {
                cleared.Add(uid.Value);
            }
        }

        foreach (var uid in cleared)
        {
            Del(uid);
        }

        return count;
    }

    /// <summary>One guard from the camp's profile, posted where it stands, on the camp's side.</summary>
    private void SpawnGuard(WGAiCampPrototype camp, EntityCoordinates post, string group)
    {
        if (!_prototypes.TryIndex(camp.Profile, out var profile))
            return;

        ProtoId<StartingGearPrototype>? loadout = null;
        if (profile.Loadouts.TryGetValue(camp.Role, out var pool) && pool.Count > 0)
            loadout = _random.Pick(pool);
        var body = loadout != null && profile.Bodies.Count > 0 ? _random.Pick(profile.Bodies) : (EntProtoId?) null;

        string? name = null;
        if (profile.FirstNames is { } firstId && profile.LastNames is { } lastId
            && _prototypes.TryIndex(firstId, out var first) && _prototypes.TryIndex(lastId, out var last))
            name = $"{_random.Pick(first.Values)} {_random.Pick(last.Values)}";

        if (_crew.SpawnCrewman(camp.Role, post, group, loadout, body, name, camp.Profile) is not { } guard)
            return;

        EntityManager.AddComponents(guard, profile.Components);
        if (TryComp<WGCrewComponent>(guard, out var crewman))
        {
            crewman.Skill = camp.Skill;
            _crew.Apply((guard, crewman));
        }

        EnsureComp<NpcFactionMemberComponent>(guard);
        _factions.ClearFactions(guard, false);
        _factions.AddFaction(guard, camp.Faction);
    }
}
