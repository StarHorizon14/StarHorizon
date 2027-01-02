using System.Collections.Generic;
using System.Numerics;
using Content.Server._Horizon._Fractions.AnCo.Biofabricator;
using Content.Server._Horizon.Medical.Limbs;
using Content.Shared._Horizon._Fractions.AnCo.Biofabricator;
using Content.Shared.Armor;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Damage;
using Content.Shared.Gibbing.Events;
using Content.Shared.Gibbing.Systems;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Network;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Cases that used to throw on the live server.
/// </summary>
[TestFixture]
public sealed class LogErrorsRegressionTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: LogErrorsTestBiofabricator
  components:
  - type: AnCoBiofabricator
  - type: ItemSlots
    slots:
      biofab-cardSlot: {}
  - type: ContainerContainer
    containers:
      biofab-bodyContainer: !type:ContainerSlot
      biofab-cardSlot: !type:ContainerSlot

- type: entity
  id: LogErrorsTestCard
  components:
  - type: Item
  - type: AnCoMemoryCard
";

    [Test]
    public async Task GibImplantWithoutContainers()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;

        await server.WaitAssertion(() =>
        {
            var outer = entMan.SpawnEntity(null, map.GridCoords);
            var implant = entMan.SpawnEntity("EyeImplantNight", map.GridCoords);
            Assert.That(entMan.HasComponent<ContainerManagerComponent>(implant), Is.False);

            var dropped = new HashSet<EntityUid>();
            Assert.That(entMan.System<GibbingSystem>().TryGibEntityWithRef(outer, implant, GibType.Drop,
                GibContentsOption.Skip, ref dropped, playAudio: false));
            Assert.That(dropped, Does.Contain(implant));
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task RadiationArmorStacks()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var entMan = server.EntMan;

        await server.WaitAssertion(() =>
        {
            var limbs = entMan.System<CyberLimbSystem>();
            var target = entMan.SpawnEntity(null, MapCoordinates.Nullspace);
            var radiation = new DamageModifierSet { Coefficients = { ["Radiation"] = 0.2f } };
            var other = new DamageModifierSet
            {
                Coefficients = { ["Blunt"] = 0.9f },
                FlatReductions = { ["Blunt"] = 2f },
            };

            limbs.IncreaseArmor(target, radiation);
            limbs.IncreaseArmor(target, other);

            var modifiers = entMan.GetComponent<ArmorComponent>(target).Modifiers;
            Assert.That(modifiers.Coefficients["Radiation"], Is.EqualTo(0.2f).Within(0.001f));
            Assert.That(modifiers.Coefficients["Blunt"], Is.EqualTo(0.9f).Within(0.001f));
            Assert.That(modifiers.FlatReductions["Blunt"], Is.EqualTo(2f).Within(0.001f));

            limbs.IncreaseArmor(target, other, true);
            limbs.IncreaseArmor(target, radiation, true);
            Assert.That(entMan.HasComponent<ArmorComponent>(target), Is.False);
            entMan.DeleteEntity(target);
        });

        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task BiofabricatorWaitsForOfflineOwner()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var entMan = server.EntMan;

        await server.WaitAssertion(() =>
        {
            var fab = entMan.SpawnEntity("LogErrorsTestBiofabricator", map.GridCoords);
            var cardUid = entMan.SpawnEntity("LogErrorsTestCard", map.GridCoords);
            var card = entMan.GetComponent<AnCoMemoryCardComponent>(cardUid);
            card.OwnerUserId = new NetUserId(Guid.NewGuid());
            card.ConsentGranted = true;

            var comp = entMan.GetComponent<AnCoBiofabricatorComponent>(fab);
            Assert.That(entMan.System<ItemSlotsSystem>().TryInsert(fab, comp.CardSlotId, cardUid, null));
            Assert.That(entMan.System<AnCoBiofabricatorSystem>().TryStartRestore((fab, comp), null), Is.False);
            Assert.That(card.ConsentGranted);
        });

        // The update loop retries every tick and must not throw either.
        await pair.RunTicksSync(5);
        await pair.CleanReturnAsync();
    }
}
