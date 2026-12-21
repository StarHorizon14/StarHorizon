#nullable enable
using System.Numerics;
using Content.Server._WG.NpcCrew.Systems;
using Content.Server.Materials;
using Content.Server.Power.Generator;
using Content.Shared._WG.NpcCrew;
using Content.Shared.Power.Generator;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.NpcCrew;

public sealed partial class WGCrewTest
{
    /// <summary>
    /// A ship's uranium generator, run dry and switched off, is refuelled from whichever uranium lies aboard (sheets, or
    /// fuel-grade rods the generator accepts) and switched on again.
    /// </summary>
    [TestCase("SheetUranium", true)]
    [TestCase("SheetUranium", false)]
    [TestCase("FuelUraniumUnstable", true)]
    [TestCase("FuelUraniumPure", true)]
    public async Task EngineerFuelsUraniumGenerators(string fuelProto, bool drain)
    {
        var deck = await CreateDeck(new Vector2(6, 0), 9, gravity: true);
        EntityUid engineer = default, generator = default;
        await Server.WaitPost(() =>
        {
            generator = SEntMan.SpawnAtPosition("PortableGeneratorSuperPacmanShuttle", new EntityCoordinates(deck, new Vector2(6.5f, 6.5f)));
            var gens = Server.System<GeneratorSystem>();
            var mats = Server.System<MaterialStorageSystem>();
            if (drain)
            {
                mats.TryChangeMaterialAmount(generator, "FuelGradeUnstableUranium", -mats.GetMaterialAmount(generator, "FuelGradeUnstableUranium"));
                gens.SetFuelGeneratorOn(generator, false);
            }
            else
                gens.SetFuelGeneratorOn(generator, false);
            SEntMan.SpawnAtPosition(fuelProto, new EntityCoordinates(deck, new Vector2(2.5f, 6.5f)));
            engineer = Server.System<WGCrewSystem>().SpawnCrewman(WGCrewRoles.Engineer,
                new EntityCoordinates(deck, new Vector2(4.5f, 2.5f)), "power")!.Value;
        });

        for (var i = 0; i < 60; i++)
        {
            await RunTicks(30);
            var done = false;
            await Server.WaitPost(() =>
            {
                var gens = Server.System<GeneratorSystem>();
                var on = SEntMan.GetComponent<FuelGeneratorComponent>(generator).On;
                var fuel = gens.GetFuel(generator);
                done = on && fuel > 0f;
            });
            if (done)
                return;
        }
        Assert.Fail("engineer never fuelled/started it. " + Describe(engineer));
    }
}
