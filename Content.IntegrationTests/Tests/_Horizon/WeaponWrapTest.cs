using System.Linq;
using Content.Client.Weapons.Ranged.Components;
using Content.Server._Horizon.WeaponWrap;
using Content.Shared._Horizon.WeaponWrap;
using Robust.Client.GameObjects;
using Robust.Shared.GameObjects;
using Content.Shared.Wieldable.Components;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Обёртки для оружия: нанесение/снятие, синхронизация на клиент и шейдер на основном слое спрайта.
/// </summary>
[TestFixture]
public sealed class WeaponWrapTest
{
    private const string Gun = "NFWeaponRifleAssaultSm";
    private const string WrappedGun = "NFWeaponRifleAssaultSmWrapped";

    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: WeaponWrapTestKiller
  components:
  - type: Hands
    hands:
      hand_right:
        location: Right
    sortedHands:
    - hand_right
  - type: ComplexInteraction
  - type: Sprite

- type: entity
  id: WeaponWrapTestVictim
  components:
  - type: MobState
";

    [Test]
    public async Task WrapAppliesShaderOnClient()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var client = pair.Client;
        var map = await pair.CreateTestMap();

        var sWrap = server.System<WeaponWrapSystem>();
        var protos = server.ResolveDependency<IPrototypeManager>().EnumeratePrototypes<WeaponWrapPrototype>()
            .Select(p => p.ID)
            .ToList();
        Assert.That(protos, Is.Not.Empty);

        EntityUid sGun = default;
        await server.WaitPost(() => sGun = server.EntMan.SpawnEntity(Gun, map.GridCoords));
        await pair.RunTicksSync(5);

        foreach (var wrap in protos)
        {
            await server.WaitPost(() => sWrap.SetWrap(sGun, wrap));
            await pair.RunTicksSync(5);

            await client.WaitAssertion(() =>
            {
                var cGun = pair.ToClientUid(sGun);
                var comp = client.EntMan.GetComponent<WeaponWrapComponent>(cGun);
                Assert.That(comp.Wrap?.Id, Is.EqualTo(wrap));

                var sprite = client.EntMan.GetComponent<SpriteComponent>(cGun);
                var spriteSys = client.System<SpriteSystem>();
                Assert.That(spriteSys.LayerMapTryGet((cGun, sprite), GunVisualLayers.Base, out var index, false));
                Assert.That(spriteSys.TryGetLayer((cGun, sprite), index, out var layer, false));
                // Слой Base либо рисуется из скина обёртки, либо перекрашен шейдером.
                var skinned = client.System<Content.Client._Horizon.WeaponWrap.WeaponWrapSystem>()
                    .TryGetSkin(cGun, client.ResolveDependency<IPrototypeManager>().Index<WeaponWrapPrototype>(wrap), out var skin, out _)
                    && layer!.ActualRsi == skin;
                Assert.That(skinned || layer!.Shader != null, $"Обёртка {wrap} не изменила слой Base");
            });
        }

        // Снятие обёртки возвращает исходный вид.
        await server.WaitPost(() => sWrap.SetWrap(sGun, null));
        await pair.RunTicksSync(5);
        await client.WaitAssertion(() =>
        {
            var cGun = pair.ToClientUid(sGun);
            var sprite = client.EntMan.GetComponent<SpriteComponent>(cGun);
            var spriteSys = client.System<SpriteSystem>();
            Assert.That(spriteSys.LayerMapTryGet((cGun, sprite), GunVisualLayers.Base, out var index, false));
            Assert.That(spriteSys.TryGetLayer((cGun, sprite), index, out var layer, false));
            Assert.That(layer!.Shader, Is.Null);
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// Особая обёртка «Космос»: добавляет пистолету двуручный хват (для музыки) и перекрашивает его шейдером,
    /// снятие убирает хват.
    /// </summary>
    [Test]
    public async Task SpecialWrapAddsWieldable()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var client = pair.Client;
        var map = await pair.CreateTestMap();
        var sWrap = server.System<WeaponWrapSystem>();

        EntityUid sGun = default;
        await server.WaitPost(() => sGun = server.EntMan.SpawnEntity("NFWeaponPistolMk58", map.GridCoords));
        await pair.RunTicksSync(5);
        await server.WaitAssertion(() => Assert.That(server.EntMan.HasComponent<WieldableComponent>(sGun), Is.False));

        await server.WaitPost(() => sWrap.SetWrap(sGun, "CosmicRays"));
        await pair.RunTicksSync(5);
        await server.WaitAssertion(() => Assert.That(server.EntMan.HasComponent<WieldableComponent>(sGun)));
        await client.WaitAssertion(() =>
        {
            var cGun = pair.ToClientUid(sGun);
            var sprite = client.EntMan.GetComponent<SpriteComponent>(cGun);
            var spriteSys = client.System<SpriteSystem>();
            Assert.That(spriteSys.LayerMapTryGet((cGun, sprite), GunVisualLayers.Base, out var index, false));
            Assert.That(spriteSys.TryGetLayer((cGun, sprite), index, out var layer, false));
            Assert.That(layer!.Shader, Is.Not.Null);
        });

        await server.WaitPost(() => sWrap.SetWrap(sGun, null));
        await pair.RunTicksSync(5);
        await server.WaitAssertion(() => Assert.That(server.EntMan.HasComponent<WieldableComponent>(sGun), Is.False));

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task HologramAddsWieldable()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var sWrap = server.System<WeaponWrapSystem>();

        await server.WaitAssertion(() =>
        {
            var gun = server.EntMan.SpawnEntity("NFWeaponPistolMk58", map.GridCoords);
            sWrap.SetWrap(gun, "HoloGun");
            Assert.That(server.EntMan.HasComponent<WieldableComponent>(gun), "голо-прицелу нужен двуручный хват");
            sWrap.SetWrap(gun, null);
            Assert.That(server.EntMan.HasComponent<WieldableComponent>(gun), Is.False);
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// Трофей засчитывает убийства оружию в руке убийцы и на 5-м переходит на ступень «ветеран».
    /// </summary>
    [Test]
    public async Task TrophyCountsKills()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var sWrap = server.System<WeaponWrapSystem>();
        var hands = server.System<SharedHandsSystem>();
        var mobState = server.System<MobStateSystem>();

        await server.WaitAssertion(() =>
        {
            var killer = server.EntMan.SpawnEntity("WeaponWrapTestKiller", map.GridCoords);
            var gun = server.EntMan.SpawnEntity("NFWeaponPistolMk58", map.GridCoords);
            sWrap.SetWrap(gun, "Trophy");
            Assert.That(hands.TryPickupAnyHand(killer, gun));

            for (var i = 0; i < 5; i++)
            {
                var victim = server.EntMan.SpawnEntity("WeaponWrapTestVictim", map.GridCoords);
                mobState.ChangeMobState(victim, MobState.Dead, origin: killer);
            }

            var comp = server.EntMan.GetComponent<WeaponWrapComponent>(gun);
            Assert.That(comp.Kills, Is.EqualTo(5));
            Assert.That(comp.Wrap?.Id, Is.EqualTo("TrophyVeteran"));

            // Не трофей — счётчик сбрасывается.
            sWrap.SetWrap(gun, "CosmicRays");
            Assert.That(comp.Kills, Is.EqualTo(0));
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// В руках оружие рисуется тем же шейдером обёртки, а после снятия обёртки — без него.
    /// </summary>
    [Test]
    public async Task WrapShaderInHands()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var client = pair.Client;
        var map = await pair.CreateTestMap();
        var sWrap = server.System<WeaponWrapSystem>();
        var hands = server.System<SharedHandsSystem>();

        EntityUid sHolder = default;
        EntityUid sGun = default;
        await server.WaitPost(() =>
        {
            sHolder = server.EntMan.SpawnEntity("WeaponWrapTestKiller", map.GridCoords);
            sGun = server.EntMan.SpawnEntity("NFWeaponPistolMk58", map.GridCoords);
            sWrap.SetWrap(sGun, "Trophy");
            Assert.That(hands.TryPickupAnyHand(sHolder, sGun));
        });
        await pair.RunTicksSync(10);

        bool? InhandShaded()
        {
            var cHolder = pair.ToClientUid(sHolder);
            var sprite = client.EntMan.GetComponent<SpriteComponent>(cHolder);
            foreach (var layer in sprite.AllLayers.OfType<SpriteComponent.Layer>())
            {
                if (layer.RSI?.Path.ToString().Contains("mk58.rsi") == true && layer.State.Name?.StartsWith("inhand") == true)
                    return layer.Shader != null;
            }

            return null;
        }

        await client.WaitAssertion(() =>
        {
            var sp = client.EntMan.GetComponent<SpriteComponent>(pair.ToClientUid(sHolder));
            var dump = string.Join("; ", sp.AllLayers.OfType<SpriteComponent.Layer>().Select(l => $"{l.RSI?.Path} {l.State.Name} {l.Shader != null}"));
            Assert.That(InhandShaded(), Is.True, "слой в руке без шейдера обёртки: " + dump);
        });

        await server.WaitPost(() => sWrap.SetWrap(sGun, null));
        await pair.RunTicksSync(10);
        await client.WaitAssertion(() => Assert.That(InhandShaded(), Is.False, "шейдер остался после снятия обёртки"));

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task RandomWrapIsPermanent()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var map = await pair.CreateTestMap();

        await server.WaitAssertion(() =>
        {
            var gun = server.EntMan.SpawnEntity(WrappedGun, map.GridCoords);
            var comp = server.EntMan.GetComponent<WeaponWrapComponent>(gun);
            Assert.That(comp.Wrap, Is.Not.Null);
            Assert.That(comp.Removable, Is.False);
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task WrapRollsReferenceValidWraps()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var protoMan = server.ResolveDependency<IPrototypeManager>();

        await server.WaitAssertion(() =>
        {
            foreach (var (proto, comp) in pair.GetPrototypesWithComponent<WeaponWrapItemComponent>())
            {
                Assert.That(protoMan.HasIndex(comp.Wrap), $"{proto.ID} ссылается на несуществующую обёртку {comp.Wrap}");
            }
        });

        await pair.CleanReturnAsync();
    }
}
