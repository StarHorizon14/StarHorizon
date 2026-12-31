using System.Linq;
using Content.Shared._WG.Modsuits.Components;
using Content.Shared._WG.Modsuits.Systems;
using Content.Shared._Mono.PersonalShield;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.Inventory;
using Content.Shared.Item.ItemToggle;
using Content.Shared.Research.Prototypes;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.EnergyShield;

/// <summary>Checks the faction modsuits, and that the Aegis shield stops shots and beams but only comes up on a sealed suit.</summary>
[TestFixture]
public sealed class FactionModsuitTest
{
    private static readonly string[] Suits =
    [
        "ClothingModsuitMercenaryPowerCell", "ClothingModsuitRoguePowerCell", "ClothingModsuitVoltaPowerCell",
        "ClothingModsuitUSSPVaryagPowerCell", "ClothingModsuitUSSPZastavnikPowerCell", "WGAsfClothingModsuitAegisPowerCell",
    ];

    /// <summary>StarHorizon: the faction suits come with all their parts, can be worn sealed, and research unlocks those it did in Wolfgate.</summary>
    [Test]
    [TestCaseSource(nameof(Suits))]
    public async Task FactionSuitSeals(string proto)
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.EntMan;
        var modSuit = entities.System<ModSuitSystem>();

        EntityUid human = default;
        EntityUid suit = default;
        await server.WaitAssertion(() =>
        {
            entities.System<SharedMapSystem>().CreateMap(out var mapId);
            var coords = new MapCoordinates(0, 0, mapId);
            human = entities.SpawnEntity("MobHuman", coords);
            suit = entities.SpawnEntity(proto, coords);
            Assert.That(entities.System<InventorySystem>().TryEquip(human, suit, "back", silent: true, force: true), Is.True);

            // Rogue and Volta were never researched in Wolfgate either.
            var researched = server.ProtoMan.EnumeratePrototypes<TechnologyPrototype>()
                .SelectMany(tech => tech.RecipeUnlocks)
                .Any(id => server.ProtoMan.Index(id).Result?.Id is { } result && (result == proto || result == proto.Replace("PowerCell", "")));
            Assert.That(researched, Is.EqualTo(!proto.Contains("Rogue") && !proto.Contains("Volta")), "Whether research unlocks the suit.");
        });
        await server.WaitRunTicks(1);
        await server.WaitAssertion(() =>
        {
            var comp = entities.GetComponent<ModSuitComponent>(suit);
            Assert.That(comp.PartEntities, Has.Count.EqualTo(4));
            modSuit.ToggleAllParts((suit, comp), human);
        });
        await server.WaitRunTicks(150);
        await server.WaitAssertion(() =>
            Assert.That(modSuit.TryToggleActivation((suit, entities.GetComponent<ModSuitComponent>(suit)), human)));
        await server.WaitRunTicks(360);
        await server.WaitAssertion(() =>
            Assert.That(entities.GetComponent<ModSuitComponent>(suit).State, Is.EqualTo(ModSuitState.Active)));

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task AegisShieldNeedsASealedSuit()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entities = server.EntMan;
        var maps = entities.System<SharedMapSystem>();
        var inventory = entities.System<InventorySystem>();
        var toggle = entities.System<ItemToggleSystem>();
        var modSuit = entities.System<ModSuitSystem>();

        EntityUid human = default;
        EntityUid suit = default;
        await server.WaitAssertion(() =>
        {
            maps.CreateMap(out var mapId);
            var coords = new MapCoordinates(0, 0, mapId);
            human = entities.SpawnEntity("MobHuman", coords);
            suit = entities.SpawnEntity("WGAsfClothingModsuitAegisPowerCell", coords);

            Assert.That(inventory.TryEquip(human, suit, "back", silent: true, force: true), Is.True);
        });

        await server.WaitRunTicks(1);

        await server.WaitAssertion(() =>
        {
            var comp = entities.GetComponent<ModSuitComponent>(suit);
            Assert.That(comp.PartEntities, Has.Count.EqualTo(4));
            Assert.That(toggle.TryActivate(suit, human, predicted: false), Is.False, "The shield must stay down on an unsealed suit.");
            modSuit.ToggleAllParts((suit, comp), human);
        });

        await server.WaitRunTicks(150);

        await server.WaitAssertion(() =>
        {
            var comp = entities.GetComponent<ModSuitComponent>(suit);
            Assert.That(modSuit.TryToggleActivation((suit, comp), human));
        });

        await server.WaitRunTicks(360);

        await server.WaitAssertion(() =>
        {
            var comp = entities.GetComponent<ModSuitComponent>(suit);
            Assert.That(comp.State, Is.EqualTo(ModSuitState.Active));
            Assert.That(entities.GetComponent<PersonalShieldComponent>(suit).Shield.RequiredSlot, Is.EqualTo(SlotFlags.BACK));
            Assert.That(toggle.TryActivate(suit, human, predicted: false), Is.True, "The shield should switch on once the suit is sealed.");
        });

        await server.WaitRunTicks(150);

        await server.WaitAssertion(() =>
        {
            Assert.That(entities.GetComponent<PersonalShieldComponent>(suit).IsUp, Is.True, "The Aegis shield should be up after spinning up.");

            // StarHorizon: it takes a beam, which has no entity to tell it by, and lets a blow through.
            var damageable = entities.System<DamageableSystem>();
            var shield = entities.GetComponent<PersonalShieldComponent>(suit);
            var heat = new DamageSpecifier(server.ProtoMan.Index<DamageTypePrototype>("Heat"), 5);
            var charge = shield.Runtime.Charge;
            Assert.That(charge, Is.GreaterThan(10f), "The field has begun to fill.");
            damageable.TryChangeDamage(human, heat, true, originFlag: DamageableSystem.DamageOriginFlag.Hitscan);
            Assert.That(shield.Runtime.Charge, Is.LessThan(charge), "A beam is paid for from the field's charge.");
            charge = shield.Runtime.Charge;
            damageable.TryChangeDamage(human, heat, true);
            Assert.That(shield.Runtime.Charge, Is.EqualTo(charge), "Anything but a shot, a beam or a throw passes.");

            var comp = entities.GetComponent<ModSuitComponent>(suit);
            Assert.That(modSuit.TryToggleActivation((suit, comp), human));
        });

        await server.WaitRunTicks(360);

        await server.WaitAssertion(() =>
        {
            var comp = entities.GetComponent<ModSuitComponent>(suit);
            Assert.That(comp.State, Is.EqualTo(ModSuitState.Inactive));
            Assert.That(entities.HasComponent<PersonalShieldComponent>(suit), Is.False,
                "Unsealing the suit should drop the shield.");
        });

        await pair.CleanReturnAsync();
    }
}
