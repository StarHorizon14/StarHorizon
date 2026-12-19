#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.IntegrationTests.Pair;
using Content.Server._WG.ShipSquatters;
using Content.Server.Atmos.Components;
using Content.Server.NPC.HTN;
using Content.Server.Shuttles.Components;
using Content.Shared._NF.Shipyard.Components;
using Content.Shared._WG.ShipSquatters;
using Content.Shared.Atmos;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Parallax.Biomes;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.ShipSquatters;

/// <summary>StarHorizon: a squatter moves into an unguarded player ship on a map with a biome, and only when the server allows it.</summary>
[TestFixture]
[TestOf(typeof(WGShipSquatterSystem))]
public sealed class ShipSquatterTest
{
    private const int Size = 7;

    private static async Task<EntityUid> Ship(TestPair pair, TestMapData map)
    {
        var server = pair.Server;
        var entMan = server.EntMan;
        EntityUid grid = default;
        await server.WaitPost(() =>
        {
            var maps = server.System<SharedMapSystem>();
            var created = maps.CreateGridEntity(map.MapId);
            grid = created.Owner;
            var plating = new Tile(server.ResolveDependency<ITileDefinitionManager>()["Plating"].TileId);
            var tiles = new List<(Vector2i, Tile)>();
            for (var x = 0; x < Size; x++)
            for (var y = 0; y < Size; y++)
                tiles.Add((new Vector2i(x, y), plating));
            maps.SetTiles(grid, created.Comp, tiles);
            server.System<SharedTransformSystem>().SetLocalPosition(grid, new Vector2(200, 200));

            for (var x = 0; x < Size; x++)
            for (var y = 0; y < Size; y++)
            {
                if (x == 0 || y == 0 || x == Size - 1 || y == Size - 1)
                    entMan.SpawnEntity("WallSolid", new EntityCoordinates(grid, x + 0.5f, y + 0.5f));
            }

            entMan.EnsureComponent<GridAtmosphereComponent>(grid);
            entMan.EnsureComponent<ShuttleDeedComponent>(grid);
            entMan.EnsureComponent<ShuttleComponent>(grid);
        });

        await server.WaitRunTicks(5);
        await server.WaitPost(() =>
        {
            var air = new GasMixture(2500) { Temperature = Atmospherics.T20C };
            air.SetMoles(Gas.Oxygen, 21.824779f);
            air.SetMoles(Gas.Nitrogen, 82.10312f);
            foreach (var tile in entMan.GetComponent<GridAtmosphereComponent>(grid).Tiles.Values)
            {
#pragma warning disable RA0002 // A fixture room full of air, without simulating how it got there.
                tile.Air = air.Clone();
#pragma warning restore RA0002
            }
        });
        await server.WaitRunTicks(2);
        return grid;
    }

    [Test]
    public async Task OnlyOnABiomeMapAndOnlyWhenTurnedOn()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var ship = await Ship(pair, map);
        var system = server.System<WGShipSquatterSystem>();
        Assert.That(server.CfgMan.GetCVar(WGShipSquatterCVars.Enabled), Is.False, "Off until an admin turns it on.");

        await server.WaitAssertion(() =>
        {
            Assert.That(system.IsEligible(ship), Is.False, "A ship in space takes nobody.");
            server.EntMan.EnsureComponent<BiomeComponent>(map.MapUid);
            Assert.That(system.IsEligible(ship), Is.True, "A ship on a planet may.");

            Assert.That(system.TryMoveIn(ship, out var squatter), Is.True);
            Assert.That(server.EntMan.GetComponent<TransformComponent>(squatter).GridUid, Is.EqualTo(ship));
            Assert.That(system.IsEligible(ship), Is.False, "One a ship.");
        });

        await server.WaitRunTicks(60);
        await server.WaitAssertion(() =>
        {
            var squatter = server.EntMan.AllEntities<WGShipSquatterComponent>().Single();
            Assert.That(squatter.Comp.Mood, Is.EqualTo(WGSquatterMood.Sitting));
            var attacker = server.EntMan.SpawnEntity("MobHuman", new EntityCoordinates(ship, 2.5f, 2.5f));
            var blunt = server.ResolveDependency<IPrototypeManager>().Index<DamageTypePrototype>("Blunt");
            server.System<DamageableSystem>().TryChangeDamage(squatter.Owner, new DamageSpecifier(blunt, 5), origin: attacker);
            Assert.That(squatter.Comp.Mood, Is.EqualTo(WGSquatterMood.Angry), "A blow turns him.");
            Assert.That(server.EntMan.GetComponent<HTNComponent>(squatter).Enabled, Is.True, "His own brain takes over.");
        });

        await pair.CleanReturnAsync();
    }
}
