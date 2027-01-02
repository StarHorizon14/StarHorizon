#nullable enable
using System.Linq;
using System.Numerics;
using Content.IntegrationTests.Pair;
using Content.Server._Mono.Shuttles.Components;
using Content.Server._NF.Bank;
using Content.Server._WG.Allergies;
using Content.Server._WG.WolfChem.Neuroware;
using Content.Server.Body.Systems;
using Content.Server.Physics.Controllers;
using Content.Shared._Mono.Traits.Physical;
using Content.Shared._WG.Allergies;
using Content.Shared._WG.Mime;
using Content.Shared._WG.Traits;
using Content.Shared.Chemistry.Components;
using Content.Shared.Damage;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Speech;
using Content.Shared.Strip.Components;
using Content.Shared.Traits;
using Robust.Shared.GameObjects;
using Robust.Shared.Localization;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._WG.Traits;

/// <summary>The traits taken from Wolfgate do what their descriptions say.</summary>
[TestFixture]
public sealed class PortedTraitsTest
{
    /// <summary>Puts a trait on a body the way a spawn does.</summary>
    private static void Give(TestPair pair, EntityUid mob, string id)
    {
        var entMan = pair.Server.EntMan;
        var trait = pair.Server.ProtoMan.Index<TraitPrototype>(id);
        foreach (var effect in trait.Effects)
        {
            effect.DoEffect(mob, entMan);
        }

        if (trait.Components != null)
            entMan.AddComponents(mob, trait.Components, false);
    }

    private static string Say(IEntityManager entMan, EntityUid mob, string message)
    {
        var ev = new AccentGetEvent(mob, message);
        entMan.EventBus.RaiseLocalEvent(mob, ev);
        return ev.Message;
    }

    /// <summary>What is left of ten blunt and ten slash damage once the body has changed it.</summary>
    private static (float Blunt, float Slash) Hurt(IEntityManager entMan, EntityUid mob)
    {
        var ev = new DamageModifyEvent(new DamageSpecifier { DamageDict = new() { ["Blunt"] = 10, ["Slash"] = 10 } });
        entMan.EventBus.RaiseLocalEvent(mob, ev);
        return (ev.Damage.DamageDict["Blunt"].Float(), ev.Damage.DamageDict["Slash"].Float());
    }

    /// <summary>Each simple trait changes the one thing it names.</summary>
    [Test]
    public async Task TraitEffectsTest()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;

        await server.WaitAssertion(() =>
        {
            var mob = entMan.SpawnAttachedTo("MobHuman", map.GridCoords);

            Give(pair, mob, "Thieving");
            var strip = new BeforeStripEvent(TimeSpan.FromSeconds(4));
            entMan.EventBus.RaiseLocalEvent(mob, ref strip);
            Assert.That(strip.Time.TotalSeconds, Is.EqualTo(2).Within(0.01));
            Assert.That(strip.Stealth, Is.False, "the trait must not hide the theft.");

            Give(pair, mob, "Helmsmanship");
            var flying = new GetShuttleInputsEvent(0.1f, map.Grid, new ShuttleInput(Vector2.UnitY, 0f, 0f), true);
            entMan.EventBus.RaiseLocalEvent(mob, ref flying);
            Assert.That(flying.AngularMul, Is.EqualTo(1.1f).Within(0.001f));
            Assert.That(flying.AccelMul, Is.EqualTo(1.1f).Within(0.001f));

            var neuroware = entMan.System<WGNeurowareSystem>();
            Assert.That(neuroware.RunsPrograms(mob), Is.False);
            Give(pair, mob, "WGNeuralJack");
            Assert.That(neuroware.RunsPrograms(mob), Is.True);

            var before = Hurt(entMan, mob);
            Give(pair, mob, "WGFragility");
            var after = Hurt(entMan, mob);
            Assert.That(after.Blunt, Is.EqualTo(before.Blunt * 1.25f).Within(0.05f));
            Assert.That(after.Slash, Is.EqualTo(before.Slash).Within(0.05f));

            Give(pair, mob, "Ironman");
            Assert.That(entMan.System<BankSystem>().TryGetBalance(mob, out var balance), Is.True);
            Assert.That(balance, Is.Zero);

            var speaker = entMan.SpawnAttachedTo("MobHuman", map.GridCoords);
            Give(pair, speaker, "StiltedSpeech");
            Assert.That(Say(entMan, speaker, "hold дверь"), Is.EqualTo("Hold Дверь"));
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>Two allergens add up, a severe allergy shuts the airway, and the two medicines answer it.</summary>
    [Test]
    public async Task AllergyTest()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;

        await server.WaitAssertion(() =>
        {
            var allergies = entMan.System<WGAllergySystem>();
            var blood = entMan.System<BloodstreamSystem>();

            var mob = entMan.SpawnAttachedTo("MobHuman", map.GridCoords);
            Give(pair, mob, "WGAllergyDairy");
            Give(pair, mob, "WGAllergyBicaridine");
            Give(pair, mob, "WGAllergySevere");
            var comp = entMan.GetComponent<WGAllergyComponent>(mob);
            Assert.That(comp.Allergens, Has.Count.EqualTo(6), "a second allergen trait replaced the first.");

            allergies.Tick((mob, comp), 120f);
            Assert.That(comp.Stage, Is.EqualTo(WGAllergyStage.None), "a reaction with nothing in the blood.");

            Assert.That(blood.TryAddToChemicals(mob, new Solution("Bicaridine", 5)), Is.True);
            allergies.Tick((mob, comp), 60f);
            Assert.That(comp.Stage, Is.EqualTo(WGAllergyStage.Airway));
            Assert.That(allergies.AirwayShut(comp), Is.True);

            var breath = new InhaleLocationEvent();
            entMan.EventBus.RaiseLocalEvent(mob, ref breath);
            Assert.That(breath.Gas?.TotalMoles, Is.EqualTo(0f), "a shut airway drew breath.");

            blood.TryAddToChemicals(mob, new Solution("Epinephrine", 5));
            allergies.Tick((mob, comp), 1f);
            Assert.That(allergies.AirwayShut(comp), Is.False, "epinephrine did not open the airway.");

            blood.TryAddToChemicals(mob, new Solution("Diphenhydramine", 5));
            allergies.Tick((mob, comp), 15f);
            Assert.That(comp.Stage, Is.EqualTo(WGAllergyStage.None), "an antihistamine did not end the reaction.");
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>The mime's box keeps its place on the action: it comes to the hand and goes back.</summary>
    [Test]
    public async Task MimeBoxTest()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;

        await server.WaitAssertion(() =>
        {
            var mime = entMan.SpawnAttachedTo("MobHuman", map.GridCoords);
            Give(pair, mime, "Mime");

            var granted = entMan.GetComponent<MimeAbilitiesComponent>(mime).Granted;
            Assert.That(granted, Has.Count.EqualTo(2));
            var action = granted.Single(uid => entMan.GetComponent<MimeSummonActionComponent>(uid).ItemId == "WGMimeInvisibleBox");
            var box = entMan.GetComponent<MimeSummonActionComponent>(action).Item;
            Assert.That(box, Is.Not.Null);

            var hands = entMan.System<SharedHandsSystem>();
            entMan.EventBus.RaiseLocalEvent(action, new MimeSummonActionEvent { Performer = mime });
            Assert.That(hands.IsHolding(mime, box), Is.True, "the box did not come to the hand.");
            entMan.EventBus.RaiseLocalEvent(action, new MimeSummonActionEvent { Performer = mime });
            Assert.That(hands.IsHolding(mime, box), Is.False, "the box did not go away.");
            Assert.That(entMan.Deleted(box), Is.False);
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>Every group of traits that shut each other out has a line that says so.</summary>
    [Test]
    public async Task GroupStringsTest()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;

        await server.WaitAssertion(() =>
        {
            var loc = server.ResolveDependency<ILocalizationManager>();
            foreach (var group in server.ProtoMan.EnumeratePrototypes<TraitPrototype>().Select(trait => trait.Group).OfType<string>().Distinct())
            {
                Assert.That(loc.HasString($"humanoid-profile-editor-quirks-cannot-add-group-{group}"), Is.True, group);
            }
        });

        await pair.CleanReturnAsync();
    }
}
