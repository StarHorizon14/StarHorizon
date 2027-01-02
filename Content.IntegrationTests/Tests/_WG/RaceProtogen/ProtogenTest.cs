#nullable enable
using System;
using System.Linq;
using System.Numerics;
using Content.IntegrationTests.Pair;
using Content.Server._WG.PlayerAsk;
using Content.Server._WG.RaceProtogen.Pair;
using Content.Server._WG.RaceProtogen.Ramstick;
using Content.Server._WG.RaceProtogen.Visor;
using Content.Server._WG.RaceProtogen.Watch;
using Content.Server.Chat.Systems;
using Content.Server.Emp;
using Content.Server.Mind;
using Content.Shared._Horizon.Language;
using Content.Shared._WG.DownedFriend;
using Content.Shared._WG.Numob;
using Content.Shared._WG.RaceProtogen.Visor;
using Content.Shared._WG.Wolfmed.Consciousness;
using Content.Shared.Bed.Sleep;
using Content.Shared.Chemistry.Components;
using Content.Shared.Damage;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Humanoid.Markings;
using Content.Shared.Interaction;
using Content.Shared.Nutrition;
using Content.Shared.StatusEffectNew;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._WG.RaceProtogen;

/// <summary>What only a Protogen can do: its visor, the Night Watch, a paired friend and ramsticks.</summary>
[TestFixture]
public sealed class ProtogenTest
{
    private const string Ask = "WGPairAsk";
    private const string Calm = "WGVisorCalm";

    /// <summary>A test pair with a floor to put bodies on.</summary>
    private sealed class Scene(TestPair pair, TestMapData map) : IAsyncDisposable
    {
        public readonly TestPair Pair = pair;

        public IEntityManager Ents => Pair.Server.EntMan;
        public IPrototypeManager Protos => Pair.Server.ProtoMan;

        public T Sys<T>() where T : IEntitySystem => Ents.System<T>();
        public T Comp<T>(EntityUid uid) where T : IComponent => Ents.GetComponent<T>(uid);
        public Entity<T> Ent<T>(EntityUid uid) where T : IComponent => (uid, Comp<T>(uid));
        public Task Run(Action act) => Pair.Server.WaitAssertion(act);
        public Task Seconds(float seconds) => Pair.RunSeconds(seconds);

        public EntityUid Spawn(string prototype, float x = 0f, float y = 0f) =>
            Ents.SpawnAttachedTo(prototype, map.GridCoords.Offset(new Vector2(0.5f + x, 0.5f + y)));

        public async ValueTask DisposeAsync()
        {
            await Pair.CleanReturnAsync();
            await Pair.DisposeAsync();
        }
    }

    private static async Task<Scene> Start()
    {
        var pair = await PoolManager.GetServerClient(new PoolSettings { Dirty = true });
        return new Scene(pair, await pair.CreateTestMap());
    }

    /// <summary>Every visor in the list is one a Protogen can wear, with a screen to colour, and it holds a mood.</summary>
    [Test]
    public async Task VisorTest()
    {
        await using var s = await Start();
        await s.Run(() =>
        {
            var visor = s.Ent<WGProtogenVisorComponent>(s.Spawn("MobProtogen"));
            Assert.That(visor.Comp.Art, Is.Not.Empty);
            foreach (var (id, art) in visor.Comp.Art)
            {
                var marking = s.Protos.Index(id);
                Assert.That(marking.MarkingCategory, Is.EqualTo(MarkingCategories.Snout));
                Assert.That(marking.Sprites.OfType<SpriteSpecifier.Rsi>().Select(sprite => sprite.RsiState), Does.Contain(art.State), id.Id);
            }

            var visors = s.Sys<WGProtogenVisorSystem>();
            Assert.That(visors.TryHold(visor, Calm), Is.True);
            Assert.That(visor.Comp.Shown?.Id, Is.EqualTo(Calm));
            Assert.That(visors.TryHold(visor, "WGVisorBlank"), Is.False, "two moods in a row.");
        });
    }

    /// <summary>A sleeper is pinged once for a runner or its name, and never for someone far off, itself, or through a sedative.</summary>
    [Test]
    public async Task NightWatchTest()
    {
        await using var s = await Start();
        Entity<WGNightWatchComponent> sleeper = default, caller = default;
        EntityUid near = default;

        await s.Run(() =>
        {
            sleeper = s.Ent<WGNightWatchComponent>(s.Spawn("MobProtogen"));
            caller = s.Ent<WGNightWatchComponent>(s.Spawn("MobProtogen", 6f));
            near = s.Spawn("MobHuman", 2f);
            var far = s.Spawn("MobHuman", 4f);
            s.Sys<MetaDataSystem>().SetEntityName(sleeper, "Null Pointer");
            s.Sys<MetaDataSystem>().SetEntityName(caller, "Kilo Byte");

            var watch = s.Sys<WGNightWatchSystem>();
            Assert.That(watch.TrySet(sleeper, true) && watch.TrySet(caller, true), Is.True);
            Step(near);
            Assert.That(sleeper.Comp.NextPing, Is.EqualTo(TimeSpan.Zero), "pinged awake.");

            Assert.That(s.Sys<SleepingSystem>().TrySleeping(sleeper.Owner), Is.True);
            Assert.That(watch.IsListening(sleeper), Is.True);
            Assert.That(watch.TrySet(sleeper, false), Is.False, "changed the watch asleep.");
            Step(far);
            Step(sleeper);
            Assert.That(sleeper.Comp.NextPing, Is.EqualTo(TimeSpan.Zero), "pinged for someone far off or itself.");

            Step(near);
            Assert.That(sleeper.Comp.NextPing, Is.GreaterThan(TimeSpan.Zero), "no ping for a runner two tiles away.");
        });

        var next = sleeper.Comp.NextPing;
        await s.Seconds(1);
        await s.Run(() =>
        {
            Step(near);
            Assert.That(sleeper.Comp.NextPing, Is.EqualTo(next), "two pings in a row.");

            Assert.That(s.Sys<SleepingSystem>().TrySleeping(caller.Owner), Is.True);
            Speak("Has anyone seen kilometres of cable?");
            Assert.That(caller.Comp.NextPing, Is.EqualTo(TimeSpan.Zero), "pinged for part of a word.");
            Speak("Wake up, kilo!");
            Assert.That(caller.Comp.NextPing, Is.GreaterThan(TimeSpan.Zero), "slept through its name.");

            var drugged = s.Ent<WGNightWatchComponent>(s.Spawn("MobProtogen", 0f, 2f));
            Assert.That(s.Sys<WGNightWatchSystem>().TrySet(drugged, true), Is.True);
            s.Sys<StatusEffectsSystem>().TryAddStatusEffectDuration(drugged, SleepingSystem.StatusEffectForcedSleeping, TimeSpan.FromSeconds(30));
            Assert.That(s.Ents.HasComponent<SleepingComponent>(drugged), Is.True);
            Assert.That(s.Sys<WGNightWatchSystem>().IsListening(drugged), Is.False, "listened through a sedative.");
        });

        void Step(EntityUid uid)
        {
            var step = new MobFootstepEvent(uid);
            s.Ents.EventBus.RaiseEvent(EventSource.Local, ref step);
        }

        void Speak(string message)
        {
            var ev = new EntitySpokeEvent(near, message, s.Protos.Index<LanguagePrototype>("GalacticCommon"), null, null);
            s.Ents.EventBus.RaiseLocalEvent(near, ev, true);
        }
    }

    /// <summary>A pairing needs a yes, tells rough steps, points only at a friend who is down, and ends when either wants.</summary>
    [Test]
    public async Task PairedFriendTest()
    {
        await using var s = await Start();
        Entity<WGPairedFriendComponent> pair = default;
        EntityUid friend = default, other = default;

        await s.Run(() =>
        {
            pair = s.Ent<WGPairedFriendComponent>(s.Spawn("MobProtogen"));
            friend = s.Spawn("MobHuman", 0.6f);
            other = s.Spawn("MobHuman", 0f, 0.6f);
        });

        EntityUid[] bodies = { pair, friend, other };
        var sessions = await s.Pair.Server.AddDummySessions(bodies.Length);
        await s.Run(() =>
        {
            var minds = s.Sys<MindSystem>();
            for (var i = 0; i < bodies.Length; i++)
            {
                var mind = minds.CreateMind(sessions[i].UserId);
                minds.TransferTo(mind, bodies[i], mind: mind.Comp);
            }
        });
        await s.Pair.RunTicksSync(5);

        await s.Run(() =>
        {
            var pairs = s.Sys<WGPairedFriendSystem>();
            Assert.That(pairs.TryAsk(pair, friend), Is.True);
            Assert.That(pairs.IsPaired(pair), Is.False, "paired without a yes.");
            Assert.That(s.Sys<WGPlayerAskSystem>().TryAccept(friend, Ask), Is.True);
            Assert.That(pairs.IsPaired(pair), Is.True);
            Assert.That(pair.Comp.State, Is.EqualTo(WGFriendState.Well));
            Assert.That(pairs.TryAsk(pair, other), Is.False, "asked a second friend.");
            Assert.That(s.Comp<WGDownedFriendSenseComponent>(pair).Friends, Is.Empty, "knows the way to a friend who is well.");
            s.Sys<SharedWolfmedConsciousnessSystem>().SetExternalPressure(friend, "test", 0.75f);
        });

        await s.Seconds(2);
        await s.Run(() =>
        {
            Assert.That(pair.Comp.State, Is.EqualTo(WGFriendState.Down));
            Assert.That(s.Comp<WGDownedFriendSenseComponent>(pair).Felt, Is.EqualTo(friend), "no way to a friend who is down.");
            Assert.That(pair.Comp.ShockUntil, Is.GreaterThan(TimeSpan.Zero), "no shock.");

            s.Sys<EmpSystem>().EmpPulse(s.Comp<TransformComponent>(friend).Coordinates, 0.2f, 100f, 1f);
            Assert.That(pair.Comp.State, Is.EqualTo(WGFriendState.Lost), "an EMP didn't break the link.");
            Assert.That(s.Comp<WGDownedFriendSenseComponent>(pair).Friends, Is.Empty);

            var pairs = s.Sys<WGPairedFriendSystem>();
            pairs.End(pair);
            Assert.That(pair.Comp.Pairing, Is.Null);
            Assert.That(s.Ents.HasComponent<WGPairedToComponent>(friend), Is.False);
            Assert.That(pairs.TryAsk(pair, other), Is.False, "no wait before another friend.");
        });
    }

    /// <summary>A ramstick is for Protogens, shows its trick, gives hiccups after too many, and hurts anyone else's teeth.</summary>
    [Test]
    public async Task RamstickTest()
    {
        await using var s = await Start();
        Entity<WGRamstickEaterComponent> eater = default;

        await s.Run(() =>
        {
            eater = s.Ent<WGRamstickEaterComponent>(s.Spawn("MobProtogen"));
            var human = s.Spawn("MobHuman", 1f);
            var stick = s.Spawn("WGRamstickShimmer", 1f);
            var sticks = s.Sys<WGRamstickSystem>();
            Assert.That(sticks.CanDigest(eater.Owner, stick), Is.True);
            Assert.That(sticks.CanDigest(eater.Owner, s.Spawn("FoodBreadPlain")), Is.True, "a Protogen lives on ramsticks alone.");
            Assert.That(sticks.CanDigest(human, stick), Is.False);

            Assert.That(s.Sys<SharedHandsSystem>().TryPickupAnyHand(human, stick), Is.True);
            s.Sys<SharedInteractionSystem>().UseInHandInteraction(human, stick);
            Assert.That(s.Comp<DamageableComponent>(human).TotalDamage.Float(), Is.GreaterThan(0f), "no sore teeth.");
            Assert.That(s.Ents.EntityExists(stick), Is.True);

            Eat();
            Eat();
            Assert.That(eater.Comp.HiccupsUntil, Is.EqualTo(TimeSpan.Zero), "hiccups after two.");
            Eat();
            Assert.That(eater.Comp.HiccupsUntil, Is.GreaterThan(TimeSpan.Zero), "no hiccups after three.");
        });

        await s.Seconds(1.5f);
        await s.Run(() => Assert.That(s.Comp<WGProtogenVisorComponent>(eater).Effect, Is.EqualTo(WGVisorEffect.Shimmer)));

        void Eat()
        {
            var bite = new IngestingEvent(s.Spawn("WGRamstickShimmer"), new Solution(), false);
            s.Ents.EventBus.RaiseLocalEvent(eater, ref bite);
        }
    }
}
