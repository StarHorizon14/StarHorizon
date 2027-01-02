#nullable enable
using Content.Client.Silicons.Borgs;
using Content.Shared.Silicons.Borgs;
using Content.Shared.Silicons.Borgs.Components;
using Robust.Client.GameObjects;
using Robust.Shared.GameObjects;
using Robust.Shared.Localization;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Horizon.Silicon;

/// <summary>
/// Applies every skin of every borg type on the client and checks that its states exist in the RSI it uses.
/// </summary>
[TestFixture]
public sealed class BorgSkinTest
{
    [Test]
    public async Task AllSkinsHaveValidStates()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        var client = pair.Client;
        var entMan = client.EntMan;
        var protoMan = client.ResolveDependency<IPrototypeManager>();
        var loc = client.ResolveDependency<ILocalizationManager>();

        await client.WaitAssertion(() =>
        {
            var borgSystem = entMan.System<BorgSwitchableTypeSystem>();
            var spriteSystem = entMan.System<SpriteSystem>();

            Assert.Multiple(() =>
            {
                foreach (var type in protoMan.EnumeratePrototypes<BorgTypePrototype>())
                {
                    foreach (var skin in borgSystem.GetSkins(type))
                    {
                        var uid = entMan.SpawnEntity(type.DummyPrototype, Robust.Shared.Map.MapCoordinates.Nullspace);
                        var comp = entMan.EnsureComponent<BorgSwitchableTypeComponent>(uid);
                        comp.SelectedBorgSkin = skin;
                        borgSystem.UpdateEntityAppearance((uid, comp), type);

                        var sprite = entMan.GetComponent<SpriteComponent>(uid);
                        Check(BorgVisualLayers.Body, skin.SpriteBodyState);
                        Check(BorgVisualLayers.Light, skin.SpriteHasMindState);
                        Check(BorgVisualLayers.Light, skin.SpriteNoMindState);
                        Check(BorgVisualLayers.LightStatus, skin.SpriteToggleLightState);

                        if (skin.Name.StartsWith("borg-skin-"))
                            Assert.That(loc.HasString(skin.Name), $"{type.ID}: no localization for {skin.Name}");

                        entMan.DeleteEntity(uid);

                        void Check(BorgVisualLayers key, string state)
                        {
                            Assert.That(spriteSystem.TryGetLayer((uid, sprite), key, out var layer, false), $"{type.ID}: no layer {key}");
                            Assert.That(layer?.ActualRsi?.TryGetState(state, out _), Is.True,
                                $"{type.ID}/{skin.Name}: no state {state} in {layer?.ActualRsi?.Path}");
                            if (skin.Sprite != null)
                                Assert.That(layer?.Offset, Is.EqualTo(skin.SpriteOffset));
                        }
                    }
                }
            });
        });

        await pair.CleanReturnAsync();
    }
}
