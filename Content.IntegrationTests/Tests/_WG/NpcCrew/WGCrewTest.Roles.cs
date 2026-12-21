#nullable enable
using System.Linq;
using System.Numerics;
using Content.Server._WG.NpcCrew.Components;
using Content.Server._WG.NpcCrew.Systems;
using Content.Server.Damage.Systems;
using Content.Server.NPC.Components;
using Content.Server.Power.Generator;
using Content.Shared.Power.Generator;
using Content.Shared._WG.NpcCrew;
using Content.Shared.Damage;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Mobs.Systems;
using Content.Shared.Weapons.Ranged.Components;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.NpcCrew;

/// <summary>
/// StarHorizon: every crew role spawns as it is described and fights when it should, and the engineer, whose job no other
/// test does, fuels a generator. The other jobs are covered by these: the gunner's console (GunnerSitsAtConsole), the
/// pilot's helm and the captain's post (StationCrewReturnAndLimitRetaliation), the radio (RadioOperatorReportsDocking),
/// cleaning (WGCrewLifeTest), food and drink (ChefCooksMissingDishFromStores, WGCrewBartenderTest), treatment
/// (WGCrewMedicTest, WGCrewSurgeonTest) and vehicles (WGVehicleCrewTest, WGVehicleCrewDrivingTest).
/// </summary>
public sealed partial class WGCrewTest
{
    private static readonly string[] CoveredRoles =
    {
        "WGCrewBartender", "WGCrewCaptain", "WGCrewChef", "WGCrewDeckhand", "WGCrewEngineer", "WGCrewGunner",
        "WGCrewJanitor", "WGCrewMarine", "WGCrewParamedic", "WGCrewPilot", "WGCrewRadioOperator", "WGCrewSurgeon",
        "WGVehicleDriver", "WGVehicleGunner", "WGVehicleTrooper",
    };

    /// <summary>A role added later has to be added to the tests below too.</summary>
    [Test]
    public async Task EveryCrewRoleIsCovered()
    {
        await Server.WaitAssertion(() =>
        {
            var roles = ProtoMan.EnumeratePrototypes<WGCrewRolePrototype>()
                .Select(role => role.ID)
                .Where(id => !id.StartsWith("WGTest"));
            Assert.That(roles, Is.EquivalentTo(CoveredRoles));
        });
    }

    /// <summary>
    /// The role's body is alive with the role's duty and parts and keeps to its post. Against a stranger a fighting role
    /// takes arms at once; the rest leave him be until he strikes, then defend themselves.
    /// </summary>
    [TestCaseSource(nameof(CoveredRoles))]
    public async Task RoleSpawnsAndFights(string id)
    {
        var deck = await CreateDeck(new Vector2(6, 0), 11, gravity: true);
        var post = new EntityCoordinates(deck, new Vector2(5.5f, 3.5f));
        EntityUid member = default, stranger = default;
        WGCrewRolePrototype role = default!;
        await Server.WaitPost(() =>
        {
            role = ProtoMan.Index<WGCrewRolePrototype>(id);
            member = Server.System<WGCrewSystem>().SpawnCrewman(id, post, "roles")!.Value;
        });
        await RunTicks(150);

        await Server.WaitAssertion(() =>
        {
            Assert.That(Server.System<MobStateSystem>().IsAlive(member), Is.True);
            var crew = SEntMan.GetComponent<WGCrewComponent>(member);
            Assert.That(crew.Role?.Id, Is.EqualTo(id));
            Assert.That(crew.Duty, Is.EqualTo(role.Duty));
            Assert.That(crew.Engagement, Is.EqualTo(role.Engagement));
            foreach (var name in role.Components.Keys)
            {
                var type = SEntMan.ComponentFactory.GetRegistration(name).Type;
                Assert.That(SEntMan.HasComponent(member, type), Is.True, $"{id} is missing {name}");
            }

            Assert.That(Server.System<SharedTransformSystem>()
                .InRange(SEntMan.GetComponent<TransformComponent>(member).Coordinates, post, 2.5f), Is.True,
                $"{id} left its post. {Describe(member)}");
        });

        await Server.WaitPost(() =>
        {
            stranger = SEntMan.SpawnAtPosition(Hostile, new EntityCoordinates(deck, new Vector2(5.5f, 7.5f)));
            Server.System<GodmodeSystem>().EnableGodmode(stranger);
        });

        bool Fighting() => SEntMan.HasComponent<NPCRangedCombatComponent>(member)
                           || SEntMan.HasComponent<NPCMeleeCombatComponent>(member);

        if (role.Engagement != WGCrewEngagement.OnSight)
        {
            await RunTicks(100);
            await Server.WaitAssertion(() =>
            {
                Assert.That(Fighting(), Is.False, $"{id} attacked somebody who had done nothing. {Describe(member)}");
                var damage = new DamageSpecifier { DamageDict = { ["Blunt"] = 10 } };
                Server.System<DamageableSystem>().TryChangeDamage(member, damage, ignoreResistances: true, origin: stranger);
            });
        }

        await WaitUntil(Fighting, 600, () => $"{id} did not fight. {Describe(member)}");
        await Server.WaitAssertion(() =>
        {
            Assert.That(Server.System<WGCrewWeaponSystem>().CanEngage(member, stranger), Is.True);
        });
    }

    /// <summary>
    /// An engineer feeds a dry generator from the fuel aboard, whether it was left lying or stowed when the ship was
    /// stocked, and switches it on.
    /// </summary>
    [TestCase(false)]
    [TestCase(true)]
    public async Task EngineerFuelsAndStartsTheGenerator(bool stocked)
    {
        var deck = await CreateDeck(new Vector2(6, 0), 9, gravity: true);
        EntityUid engineer = default, generator = default;
        await Server.WaitPost(() =>
        {
            generator = SEntMan.SpawnAtPosition("PortableGeneratorPacman", new EntityCoordinates(deck, new Vector2(6.5f, 6.5f)));
            Server.System<SharedTransformSystem>().AnchorEntity(generator);
            if (stocked)
                Assert.That(Server.System<WGCrewWorkSystem>().StockFuel(deck), Is.True, "No fuel was stowed for the generator.");
            else
                SEntMan.SpawnAtPosition("SheetPlasma10", new EntityCoordinates(deck, new Vector2(2.5f, 6.5f)));
            engineer = Server.System<WGCrewSystem>().SpawnCrewman(WGCrewRoles.Engineer,
                new EntityCoordinates(deck, new Vector2(4.5f, 2.5f)), "power")!.Value;
        });

        await WaitUntil(() => SEntMan.GetComponent<FuelGeneratorComponent>(generator).On
                              && Server.System<GeneratorSystem>().GetFuel(generator) > 0f,
            1800, () => $"The engineer left the generator dry or off. {Describe(engineer)}");
    }
}
