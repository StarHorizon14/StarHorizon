using Content.Server.Lathe;
using Content.Server.Lathe.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.FixedPoint;
using Content.Shared.Lathe;
using Content.Shared.Materials;
using Content.Shared.Research.Prototypes;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Horizon.Lathe;

/// <summary>
/// Horizon. Проверяет входной и выходной слоты жидкостей автолата.
/// </summary>
[TestFixture]
public sealed class LatheReagentSlotsTest
{
    private const string LatheProto = "Autolathe";
    private const string BeakerProto = "Beaker";
    private static readonly ProtoId<LatheRecipePrototype> WaterRecipe = "HorizonTestLatheWater";
    private static readonly ProtoId<LatheRecipePrototype> ItemRecipe = "HorizonTestLatheReagentItem";

    [Test]
    public async Task AutolatheReagentInputAndOutput()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var mapData = await pair.CreateTestMap();

        var entMan = server.EntMan;
        var protoMan = server.ProtoMan;
        var latheSys = server.System<LatheSystem>();
        var itemSlots = server.System<ItemSlotsSystem>();
        var solutionSys = server.System<SharedSolutionContainerSystem>();
        var materialSys = server.System<SharedMaterialStorageSystem>();

        await server.WaitAssertion(() =>
        {
            var lathe = entMan.SpawnEntity(LatheProto, mapData.GridCoords);
            var latheComp = entMan.GetComponent<LatheComponent>(lathe);
            Assert.That(latheComp.ReagentInputSlotId, Is.Not.Null);
            Assert.That(latheComp.ReagentOutputSlotId, Is.Not.Null);

            Assert.That(materialSys.TryChangeMaterialAmount(lathe, "Glass", 10000));
            Assert.That(materialSys.TryChangeMaterialAmount(lathe, "Steel", 10000));

            var waterRecipe = protoMan.Index(WaterRecipe);
            var itemRecipe = protoMan.Index(ItemRecipe);

            // Без ёмкости во входном слоте рецепт с жидкостью недоступен.
            Assert.That(latheSys.CanProduce(lathe, itemRecipe, 1, latheComp), Is.False);
            Assert.That(latheSys.CanProduce(lathe, waterRecipe, 1, latheComp), Is.True);

            // Выход: рецепт наливает воду в мензурку из выходного слота.
            var outBeaker = entMan.SpawnEntity(BeakerProto, mapData.GridCoords);
            Assert.That(itemSlots.TryInsert(lathe, latheComp.ReagentOutputSlotId!, outBeaker, null));

            latheComp.CurrentRecipe = WaterRecipe;
            var producing = entMan.EnsureComponent<LatheProducingComponent>(lathe);
            latheSys.FinishProducing(lathe, latheComp, producing);

            Assert.That(solutionSys.TryGetFitsInDispenser(outBeaker, out _, out var outSolution));
            Assert.That(outSolution!.GetTotalPrototypeQuantity("Water"), Is.EqualTo(FixedPoint2.New(50)));

            // Вход: переставляем мензурку с водой во входной слот.
            Assert.That(itemSlots.TryEject(lathe, latheComp.ReagentOutputSlotId!, null, out _));
            Assert.That(itemSlots.TryInsert(lathe, latheComp.ReagentInputSlotId!, outBeaker, null));

            Assert.That(latheSys.CanProduce(lathe, itemRecipe, 1, latheComp), Is.True);
            Assert.That(latheSys.CanProduce(lathe, itemRecipe, 2, latheComp), Is.False);
            Assert.That(latheSys.TryAddToQueue(lathe, itemRecipe, 1, latheComp));

            Assert.That(solutionSys.TryGetFitsInDispenser(outBeaker, out _, out var inSolution));
            Assert.That(inSolution!.GetTotalPrototypeQuantity("Water"), Is.EqualTo(FixedPoint2.Zero));
            Assert.That(latheSys.CanProduce(lathe, itemRecipe, 1, latheComp), Is.False);
        });

        await pair.CleanReturnAsync();
    }
}
