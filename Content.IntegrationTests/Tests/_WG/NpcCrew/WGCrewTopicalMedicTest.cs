// WG-PORT(Wolfmed): the topical-only medic is gone, the crew medic of Wolfgate works again.
#if WG_PORT_TOPICALS
#nullable enable
using System;
using Content.IntegrationTests.Pair;
using Content.Server.NPC.HTN;
using Content.Server.NPC.Systems;
using Content.Server._WG.NpcCrew.Components;
using Content.Server._WG.NpcCrew.Systems;
using Content.Server.Atmos.Components;
using Content.Server.Body.Components;
using Content.Server.Body.Systems;
using Content.Shared.Body.Components;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.FixedPoint;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.NpcCrew;

/// <summary>
/// WG-PORT(Wolfmed): StarHorizon's crew medics, who treat with topical healing items only. The medic's HTN is put to
/// sleep and his steps are driven by hand, medic and patient standing on adjacent tiles.
/// </summary>
[TestFixture]
[TestOf(typeof(WGCrewMedicSystem))]
public sealed class WGCrewTopicalMedicTest
{
    private sealed record Scene(TestPair Pair, Entity<WGCrewMedicComponent> Medic, EntityUid Patient);

    private static async Task<Scene> Setup(string role = "WGCrewParamedic")
    {
        var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.EntMan;
        var map = await pair.CreateTestMap();
        Scene scene = default!;
        await server.WaitPost(() =>
        {
            entMan.System<SharedMapSystem>().SetTile(map.Grid.Owner, map.Grid.Comp, new Vector2i(1, 0), map.Tile.Tile);
            var medic = entMan.System<WGCrewSystem>().SpawnCrewman(role, map.GridCoords, "medictest")!.Value;
            entMan.System<NPCSystem>().SleepNPC(medic, entMan.GetComponent<HTNComponent>(medic));
            var patient = entMan.SpawnEntity("MobHuman", map.GridCoords.Offset(new System.Numerics.Vector2(1, 0)));
            // The test tiles have no air, and pressure damage would outrun the medic.
            foreach (var body in new[] { medic, patient })
            {
                entMan.RemoveComponent<BarotraumaComponent>(body);
                entMan.RemoveComponent<RespiratorComponent>(body);
            }

            scene = new Scene(pair, (medic, entMan.GetComponent<WGCrewMedicComponent>(medic)), patient);
        });
        return scene;
    }

    private static DamageSpecifier Damage(string type, int amount) => new()
    {
        DamageDict = { [new ProtoId<DamageTypePrototype>(type)] = FixedPoint2.New(amount) },
    };

    /// <summary>Damage with no bleed, which would be dressed before it.</summary>
    private static void Hurt(IEntityManager entMan, EntityUid uid, string type, int amount)
    {
        entMan.System<DamageableSystem>().TryChangeDamage(uid, Damage(type, amount), true);
        entMan.System<BloodstreamSystem>().TryModifyBleedAmount(uid, -100f);
    }

    private static float Total(IEntityManager entMan, EntityUid uid)
    {
        return entMan.GetComponent<DamageableComponent>(uid).TotalDamage.Float();
    }

    /// <summary>Lets the medic work until <paramref name="done"/> holds or time runs out.</summary>
    private static async Task Work(Scene scene, Func<bool> done, int seconds = 60)
    {
        var server = scene.Pair.Server;
        var medics = server.EntMan.System<WGCrewMedicSystem>();
        for (var i = 0; i < seconds; i++)
        {
            var finished = false;
            await server.WaitPost(() =>
            {
                finished = done();
                if (!finished)
                    medics.Perform(scene.Medic);
            });
            if (finished)
                return;
            await scene.Pair.RunTicksSync(30);
        }
    }

    [TestCase("WGCrewParamedic", "Blunt", WGCrewMedicAction.Brute)]
    [TestCase("WGCrewSurgeon", "Blunt", WGCrewMedicAction.Brute)]
    [TestCase("WGCrewParamedic", "Heat", WGCrewMedicAction.Burn)]
    public async Task HurtCrewmateIsFoundAndTreated(string role, string type, WGCrewMedicAction expected)
    {
        var scene = await Setup(role);
        var entMan = scene.Pair.Server.EntMan;
        var medics = entMan.System<WGCrewMedicSystem>();
        await scene.Pair.Server.WaitPost(() => Hurt(entMan, scene.Patient, type, 20));

        // He picks the patient himself on his next look round.
        await scene.Pair.RunTicksSync(90);
        await scene.Pair.Server.WaitAssertion(() =>
        {
            Assert.That(scene.Medic.Comp.Patient, Is.EqualTo(scene.Patient));
            Assert.That(medics.NextAction(scene.Medic, scene.Patient), Is.EqualTo(expected));
        });

        await Work(scene, () => Total(entMan, scene.Patient) < 5f);
        await scene.Pair.Server.WaitAssertion(() =>
            Assert.That(Total(entMan, scene.Patient), Is.LessThan(5f), "The topical healed them."));

        await scene.Pair.RunTicksSync(90);
        await scene.Pair.Server.WaitAssertion(() =>
            Assert.That(scene.Medic.Comp.Patient, Is.Null, "Nothing left to do, so he lets them go."));

        await scene.Pair.CleanReturnAsync();
    }

    [Test]
    public async Task BleedingIsDressedFirst()
    {
        var scene = await Setup();
        var entMan = scene.Pair.Server.EntMan;
        var medics = entMan.System<WGCrewMedicSystem>();
        await scene.Pair.Server.WaitPost(() =>
        {
            entMan.System<DamageableSystem>().TryChangeDamage(scene.Patient, Damage("Heat", 20), true);
            entMan.System<BloodstreamSystem>().TryModifyBleedAmount(scene.Patient, 8f);
            Assert.That(medics.NextAction(scene.Medic, scene.Patient), Is.EqualTo(WGCrewMedicAction.Dress));
            medics.Assign(scene.Medic, scene.Patient);
        });

        await Work(scene, () => entMan.GetComponent<BloodstreamComponent>(scene.Patient).BleedAmount <= 0);
        await scene.Pair.Server.WaitAssertion(() =>
            Assert.That(entMan.GetComponent<BloodstreamComponent>(scene.Patient).BleedAmount, Is.LessThanOrEqualTo(0f)));

        await scene.Pair.CleanReturnAsync();
    }

    [Test]
    public async Task TheDeadAndThePoisonedAreLeftBe()
    {
        var scene = await Setup();
        var entMan = scene.Pair.Server.EntMan;
        var medics = entMan.System<WGCrewMedicSystem>();
        await scene.Pair.Server.WaitPost(() =>
            entMan.System<DamageableSystem>().TryChangeDamage(scene.Patient, Damage("Poison", 30), true));

        await scene.Pair.RunTicksSync(90);
        await scene.Pair.Server.WaitAssertion(() =>
        {
            Assert.That(scene.Medic.Comp.Patient, Is.Null, "No topical helps poison.");
            entMan.System<DamageableSystem>().TryChangeDamage(scene.Patient, Damage("Blunt", 30), true);
            entMan.System<MobStateSystem>().ChangeMobState(scene.Patient, MobState.Dead);
            Assert.That(medics.NextAction(scene.Medic, scene.Patient), Is.EqualTo(WGCrewMedicAction.None),
                "Topicals don't raise the dead.");
        });

        await scene.Pair.CleanReturnAsync();
    }

    [Test]
    public async Task CrewmanPatchesHimself()
    {
        var scene = await Setup();
        var entMan = scene.Pair.Server.EntMan;
        var medics = entMan.System<WGCrewMedicSystem>();
        var before = 0f;
        await scene.Pair.Server.WaitPost(() =>
        {
            Hurt(entMan, scene.Medic, "Blunt", 20);
            before = Total(entMan, scene.Medic);
            Assert.That(medics.TreatSelf(scene.Medic), Is.True);
        });

        // The self-heal penalty stretches the three second delay, so wait in seconds of game time.
        await scene.Pair.RunSeconds(15);
        await scene.Pair.Server.WaitAssertion(() =>
            Assert.That(Total(entMan, scene.Medic), Is.LessThan(before)));

        await scene.Pair.CleanReturnAsync();
    }
}
#endif
