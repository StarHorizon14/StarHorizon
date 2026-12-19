#nullable enable
using Content.Client._WG.ShipPreview;
using Content.Shared._NF.Shipyard.Prototypes;
using Robust.Client.GameObjects;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._WG.ShipPreview;

/// <summary>StarHorizon: a previewed ship's sprites survive their visualizers, which once crashed the client.</summary>
[TestFixture]
public sealed class WGShipPreviewTest
{
    [TestCase("Adder")]
    public async Task PreviewedShipSpritesCanBeChanged(string vessel)
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var client = pair.Client;
        var entMan = client.EntMan;
        ShipPreviewHandle handle = default!;
        ShipPreviewGrid preview = default;

        await client.WaitAssertion(() =>
        {
            var system = entMan.System<ShipPreviewSystem>();
            handle = system.Acquire();
            Assert.That(system.TryLoad(handle, client.ProtoMan.Index<VesselPrototype>(vessel), out preview), Is.True);
        });
        // The visualizers run on the frames after the load.
        await pair.RunTicksSync(10);

        await client.WaitAssertion(() =>
        {
            var sprites = entMan.System<SpriteSystem>();
            var checkedLayers = 0;
            var children = entMan.GetComponent<TransformComponent>(preview.Grid.Owner).ChildEnumerator;
            while (children.MoveNext(out var uid))
            {
                if (!entMan.TryGetComponent(uid, out SpriteComponent? sprite))
                    continue;

                var index = 0;
                foreach (var layer in sprite.AllLayers)
                {
                    // Fails an engine assertion if the layer does not know its entity.
                    Assert.That(sprites.TryGetLayer((uid, sprite), index++, out _, false), Is.True);
                    checkedLayers++;
                }
            }

            Assert.That(checkedLayers, Is.GreaterThan(0), "The preview held no artwork.");
            entMan.System<ShipPreviewSystem>().Release(handle);
        });
        await pair.CleanReturnAsync();
    }
}
