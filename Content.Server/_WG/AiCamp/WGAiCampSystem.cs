using System.Linq;
using System.Numerics;
using Content.Server._WG.Dormancy;
using Content.Server._WG.NpcCrew.Components;
using Content.Server._WG.NpcCrew.Systems;
using Content.Shared._WG.AiCamp;
using Content.Server.Administration.Logs;
using Content.Server.Parallax;
using Content.Server.Shuttles.Systems;
using Content.Server.Station.Systems;
using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared.Database;
using Content.Shared.Maps;
using Content.Shared.NPC.Components;
using Content.Shared.NPC.Systems;
using Content.Shared.Parallax.Biomes;
using Content.Shared.Physics;
using Content.Shared.Roles;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Server._WG.AiCamp;

/// <summary>StarHorizon: sets an NPC camp down where an admin stands.</summary>
public sealed partial class WGAiCampSystem : EntitySystem
{
    [Dependency] private IAdminLogManager _adminLog = default!;
    [Dependency] private IPrototypeManager _prototypes = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private BiomeSystem _biome = default!;
    [Dependency] private MapLoaderSystem _loader = default!;
    [Dependency] private NpcFactionSystem _factions = default!;
    [Dependency] private SharedMapSystem _maps = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private ShuttleSystem _shuttle = default!;
    [Dependency] private TurfSystem _turf = default!;
    [Dependency] private WGCrewSystem _crew = default!;
    [Dependency] private WGSiteStashSystem _stash = default!;

    /// <summary>Tiles of ground laid round a camp's centre on a planet.</summary>
    private const float CampRadius = 9f;

    /// <summary>How far from its place a guard or piece of cover may be set when that tile is taken.</summary>
    private const int SearchRadius = 3;

    private int _camps;

    /// <summary>
    /// Sets the camp round the player, on the ground or deck under them. On a planet the trees and rocks the world grew
    /// there are cleared and a ship is set down beside the camp; nothing anybody built is removed. False when there is
    /// no floor under the player.
    /// </summary>
    public bool TrySpawnCamp(ICommonSession player, ProtoId<WGAiCampPrototype> id, out int guards)
        => TrySpawnCamp(player, id, new WGAiCampOptions(), out guards);

    /// <summary>StarHorizon: as above, with the admin's choices (a ship or not, how many guards, tents or not).</summary>
    public bool TrySpawnCamp(ICommonSession player, ProtoId<WGAiCampPrototype> id, WGAiCampOptions options, out int guards)
    {
        guards = 0;
        if (player.AttachedEntity is not { } actor || !_prototypes.TryIndex(id, out var camp))
            return false;

        var here = _transform.GetMapCoordinates(actor);
        if (!_maps.TryFindGridAt(here, out var gridUid, out var grid))
            return false;

        var centre = _maps.WorldToLocal(gridUid, grid, here.Position);
        var planet = TryComp<BiomeComponent>(gridUid, out var biome);
        if (planet)
        {
            // Ground nobody has walked near yet is not laid, a ghost loads none.
            var reach = new Vector2(CampRadius + 4f);
            _biome.ReserveTiles(gridUid, new Box2(centre - reach, centre + reach), new List<(Vector2i, Tile)>(), biome!, grid);
        }

        if (!_maps.TryGetTileRef(gridUid, grid, TileOf(centre), out var floor) || floor.Tile.IsEmpty)
            return false;

        var group = $"{camp.ID}-{++_camps}";
        if (planet)
        {
            ClearNature((gridUid, grid), biome!, new Box2(centre - new Vector2(CampRadius), centre + new Vector2(CampRadius)));
            if (options.Ship && TryLandShip(camp, (gridUid, grid), biome!, here.MapId, centre) is { } ship) // StarHorizon: options.Ship
            {
                guards += ManShip(camp, ship, group);
                _stash.RegisterHull(ship); // WOLFGATE(Dormancy): the ship sleeps while nobody is near
            }
        }

        var taken = new HashSet<Vector2i>();
        if (camp.Centre is { } fire && !_turf.IsTileBlocked(floor, CollisionGroup.Impassable))
        {
            Spawn(fire, At(gridUid, TileOf(centre)));
            taken.Add(TileOf(centre));
        }

        // A broken ring of cover, with gaps to walk and shoot through.
        for (var i = 0; i < camp.CoverCount && camp.Cover.Count > 0; i++)
        {
            var angle = new Angle(Math.Tau * i / camp.CoverCount);
            if (TryFreeTile((gridUid, grid), centre + angle.ToVec() * 6f, taken, out var tile))
                Spawn(_random.Pick(camp.Cover), At(gridUid, tile));
        }

        foreach (var prop in camp.Props)
        {
            if (!options.Tents) // StarHorizon
                break;

            var count = _random.Next(prop.Min, prop.Max + 1);
            var turn = _random.NextDouble() * Math.Tau;
            for (var i = 0; i < count && prop.Ids.Count > 0; i++)
            {
                var angle = new Angle(turn + Math.Tau * i / count);
                if (TryFreeTile((gridUid, grid), centre + angle.ToVec() * prop.Distance, taken, out var tile, prop.Clearance))
                    Spawn(_random.Pick(prop.Ids), At(gridUid, tile));
            }
        }

        var wanted = options.Guards is { } asked ? Math.Clamp(asked, 0, WGAiCampOptions.MaxGuards) // StarHorizon
            : _random.Next(camp.MinGuards, camp.MaxGuards + 1);
        for (var i = 0; i < wanted; i++)
        {
            var angle = new Angle(Math.Tau * (i + 0.5f) / wanted);
            if (!TryFreeTile((gridUid, grid), centre + angle.ToVec() * 3.5f, taken, out var tile))
                continue;
            SpawnGuard(camp, At(gridUid, tile), group);
            guards++;
        }

        // A vehicle needs open ground: none is set on a deck.
        if (planet && camp.Vehicle is { } vehicle
            && TryFreeTile((gridUid, grid), centre + new Vector2(CampRadius + 3f, 0f), taken, out var parked))
            Spawn(vehicle, At(gridUid, parked));

        _adminLog.Add(LogType.AdminCommands, LogImpact.Medium,
            $"{player:player} spawned the AI camp {camp.ID} at {here.Position} on map {here.MapId} (ship {options.Ship}, guards {options.Guards?.ToString() ?? "default"}, tents {options.Tents})");
        return true;
    }

    private static Vector2i TileOf(Vector2 position)
    {
        return new Vector2i((int) MathF.Floor(position.X), (int) MathF.Floor(position.Y));
    }

    private static EntityCoordinates At(EntityUid grid, Vector2i tile)
    {
        return new EntityCoordinates(grid, tile.X + 0.5f, tile.Y + 0.5f);
    }

    /// <summary>The free floor tile nearest the position that nothing of this camp has yet taken.</summary>
    private bool TryFreeTile(Entity<MapGridComponent> grid, Vector2 position, HashSet<Vector2i> taken, out Vector2i tile, int clearance = 0)
    {
        var wanted = TileOf(position);
        for (var radius = 0; radius <= SearchRadius; radius++)
        {
            for (var x = -radius; x <= radius; x++)
            {
                for (var y = -radius; y <= radius; y++)
                {
                    if (Math.Max(Math.Abs(x), Math.Abs(y)) != radius)
                        continue;

                    tile = wanted + new Vector2i(x, y);
                    if (!Free(grid, tile, taken, clearance))
                        continue;

                    for (var dx = -clearance; dx <= clearance; dx++)
                    {
                        for (var dy = -clearance; dy <= clearance; dy++)
                        {
                            taken.Add(tile + new Vector2i(dx, dy));
                        }
                    }

                    return true;
                }
            }
        }

        tile = default;
        return false;
    }

    private bool Free(Entity<MapGridComponent> grid, Vector2i tile, HashSet<Vector2i> taken, int clearance)
    {
        for (var x = -clearance; x <= clearance; x++)
        {
            for (var y = -clearance; y <= clearance; y++)
            {
                var at = tile + new Vector2i(x, y);
                if (taken.Contains(at)
                    || !_maps.TryGetTileRef(grid, grid, at, out var floor) || floor.Tile.IsEmpty || _turf.IsSpace(floor)
                    || _turf.IsTileBlocked(floor, CollisionGroup.MobMask))
                    return false;
            }
        }

        return true;
    }

    /// <summary>What the planet itself grew on these tiles: rocks, trees and the like.</summary>
    private static HashSet<EntityUid> Nature(BiomeComponent biome)
    {
        return biome.LoadedEntities.Values.SelectMany(chunk => chunk.Keys).ToHashSet();
    }

    private void ClearNature(Entity<MapGridComponent> ground, BiomeComponent biome, Box2 bounds)
    {
        var nature = Nature(biome);
        foreach (var uid in Anchored(ground, bounds))
        {
            if (nature.Contains(uid))
                Del(uid);
        }
    }

    private List<EntityUid> Anchored(Entity<MapGridComponent> ground, Box2 bounds)
    {
        var anchored = new List<EntityUid>();
        for (var x = (int) MathF.Floor(bounds.Left); x <= (int) MathF.Floor(bounds.Right); x++)
        {
            for (var y = (int) MathF.Floor(bounds.Bottom); y <= (int) MathF.Floor(bounds.Top); y++)
            {
                var enumerator = _maps.GetAnchoredEntitiesEnumerator(ground, ground, new Vector2i(x, y));
                while (enumerator.MoveNext(out var uid))
                {
                    anchored.Add(uid.Value);
                }
            }
        }

        return anchored;
    }

    /// <summary>
    /// Sets one of the camp's ships down beside it, on whichever side has room: no other ship there and nothing built.
    /// </summary>
    private Entity<MapGridComponent>? TryLandShip(WGAiCampPrototype camp, Entity<MapGridComponent> ground, BiomeComponent biome,
        MapId mapId, Vector2 centre)
    {
        if (camp.Ships.Count == 0 || !_prototypes.TryIndex(_random.Pick(camp.Ships), out VesselPrototype? vessel))
            return null;

        // Loaded elsewhere first, to know how much room it needs.
        var staging = _maps.CreateMap(out var stagingId);
        try
        {
            if (!_loader.TryLoadGrid(stagingId, vessel.ShuttlePath, out var loaded))
                return null;

            var ship = loaded.Value;
            var hull = ship.Comp.LocalAABB;
            var reach = hull.Size.Length() / 2f;
            var sides = new List<Vector2> { new(0f, 1f), new(0f, -1f), new(-1f, 0f), new(1f, 0f) };
            // The vehicle stands east of the camp.
            if (camp.Vehicle != null)
                sides.RemoveAt(3);
            _random.Shuffle(sides);

            // StarHorizon: failing the sides, the corners, then all of it again further out. Planets here grow dungeons,
            // which can take every side of a camp.
            var corners = new List<Vector2> { new(-1f, 1f), new(-1f, -1f), new(1f, 1f), new(1f, -1f) };
            if (camp.Vehicle != null)
                corners.RemoveRange(2, 2);
            _random.Shuffle(corners);
            sides.AddRange(corners);
            var spots = sides.Select(side => side * (CampRadius + reach + 1f))
                .Concat(sides.Select(side => side * (2f * CampRadius + 3f * reach)));

            foreach (var offset in spots)
            {
                var spot = centre + offset;
                var bounds = new Box2(spot - new Vector2(reach + 1f), spot + new Vector2(reach + 1f));

                var others = new List<Entity<MapGridComponent>>();
                _maps.FindGridsIntersecting(mapId, bounds, ref others);
                if (others.Any(other => other.Owner != ground.Owner))
                    continue;

                _biome.ReserveTiles(ground, bounds, new List<(Vector2i, Tile)>(), biome, ground);
                var nature = Nature(biome);
                if (Anchored(ground, bounds).Any(uid => !nature.Contains(uid)))
                    continue;

                ClearNature(ground, biome, bounds);
                _transform.SetCoordinates(ship.Owner, new EntityCoordinates(ground, spot - hull.Center));
                _shuttle.Disable(ship.Owner);
                return ship;
            }

            return null;
        }
        finally
        {
            // Takes the ship with it when no side had room.
            QueueDel(staging);
        }
    }

    /// <summary>Guards and loot on the deck. Returns the number of guards set there.</summary>
    private int ManShip(WGAiCampPrototype camp, Entity<MapGridComponent> ship, string group)
    {
        var deck = _maps.GetAllTiles(ship, ship)
            .Where(tile => !_turf.IsSpace(tile) && !_turf.IsTileBlocked(tile, CollisionGroup.MobMask))
            .Select(tile => tile.GridIndices)
            .ToList();
        _random.Shuffle(deck);

        var guards = Math.Min(_random.Next(camp.MinDeckGuards, camp.MaxDeckGuards + 1), deck.Count);
        for (var i = 0; i < guards; i++)
        {
            SpawnGuard(camp, At(ship, deck[i]), group);
        }

        var loot = camp.Loot.Count == 0 ? 0 : _random.Next(camp.MinLoot, camp.MaxLoot + 1);
        for (var i = guards; i < Math.Min(guards + loot, deck.Count); i++)
        {
            Spawn(_random.Pick(camp.Loot), At(ship, deck[i]));
        }

        return guards;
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

/// <summary>StarHorizon: what the admin chose for one camp (wg_aicamp guards=N ship=0|1 tents=0|1).</summary>
public sealed class WGAiCampOptions
{
    public const int MaxGuards = WGAiCampPrototype.MaxAdminGuards;

    /// <summary>Set a ship down beside a camp on a planet, if the camp has ships.</summary>
    public bool Ship = true;

    /// <summary>Guards round the fire; null takes the camp's own range. Deck guards on the ship are apart.</summary>
    public int? Guards;

    /// <summary>The camp's props: tents, lamps and the like.</summary>
    public bool Tents = true;
}
