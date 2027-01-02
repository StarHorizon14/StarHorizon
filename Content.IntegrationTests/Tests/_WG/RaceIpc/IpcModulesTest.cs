#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Content.IntegrationTests.Pair;
using Content.Server._WG.CoreUpload;
using Content.Server._WG.HelmLink;
using Content.Server._WG.PlayerAsk;
using Content.Server._WG.RaceIpc;
using Content.Server._WG.RaceSynth.EnergyCoil;
using Content.Server._WG.RaceSynth.Software;
using Content.Server._WG.RaceSynth.SpareBay;
using Content.Server._WG.RaceSynth.Workshop;
using Content.Server._WG.Synthetics;
using Content.Server.Atmos.Components;
using Content.Server.Mind;
using Content.Server.Power.Components;
using Content.Server.Power.EntitySystems;
using Content.Shared._WG.Biotype;
using Content.Shared._WG.CoreUpload;
using Content.Shared._WG.HelmLink;
using Content.Shared._WG.RaceIpc;
using Content.Shared._WG.RaceProtogen.Visor;
using Content.Shared._WG.RaceSynth.EnergyCoil;
using Content.Shared._WG.RaceSynth.Software;
using Content.Shared._WG.RaceSynth.SpareBay;
using Content.Shared._WG.RaceSynth.Workshop;
using Content.Shared._WG.ShipAccess;
using Content.Shared._WG.Synthetics;
using Content.Shared.Body.Part;
using Content.Shared.Body.Systems;
using Content.Shared.Buckle;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.DoAfter;
using Content.Shared.Hands.Components;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Humanoid;
using Content.Shared.Humanoid.Markings;
using Content.Shared.Humanoid.Prototypes;
using Content.Shared.Power.Components;
using Content.Shared.Preferences;
using Content.Shared.Silicons.StationAi;
using Robust.Shared.GameObjects;
using Robust.Shared.Localization;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;
using Robust.Shared.Reflection;

namespace Content.IntegrationTests.Tests._WG.RaceIpc;

/// <summary>What an IPC can do beyond its chassis: kits, screen, readings, fittings, programs, the helm link and the AI core.</summary>
[TestFixture]
public sealed class IpcModulesTest
{
    private const string Steel = "Steel";
    private const string Wrench = "Wrench";

    /// <summary>A test pair with a floor and an IPC on it that has a full cell.</summary>
    private sealed class Scene(TestPair pair, TestMapData map) : IAsyncDisposable
    {
        public readonly TestPair Pair = pair;
        public readonly TestMapData Map = map;
        public EntityUid Ipc;

        public IEntityManager Ents => Pair.Server.EntMan;
        public IPrototypeManager Protos => Pair.Server.ProtoMan;
        public SharedBodySystem Bodies => Sys<SharedBodySystem>();
        public int HandCount => Comp<HandsComponent>().Hands.Count;

        public T Sys<T>() where T : IEntitySystem => Ents.System<T>();
        public T Comp<T>(EntityUid? uid = null) where T : IComponent => Ents.GetComponent<T>(uid ?? Ipc);
        public Entity<T> Ent<T>() where T : IComponent => (Ipc, Comp<T>());
        public Task Run(Action act) => Pair.Server.WaitAssertion(act);
        public Task Seconds(float seconds) => Pair.RunSeconds(seconds);

        public EntityUid Spawn(string prototype, float x = 0f) =>
            Ents.SpawnAttachedTo(prototype, Map.GridCoords.Offset(new Vector2(0.5f + x, 0.5f)));

        public Entity<BatteryComponent> Cell()
        {
            Assert.That(Sys<WGChassisPanelSystem>().TryGetCell(Ipc, out var cell), Is.True, "the IPC has no cell.");
            return cell!.Value;
        }

        /// <summary>Takes out what is in a slot of the torso, if anything is, and puts something else in.</summary>
        public EntityUid Fit(string slot, string prototype)
        {
            foreach (var organ in Bodies.GetBodyOrgans(Ipc).Where(organ => organ.Component.SlotId == slot).ToList())
                Assert.That(Bodies.RemoveOrgan(organ.Id), Is.True, $"{slot} doesn't come out.");

            var torso = Bodies.GetBodyChildrenOfType(Ipc, BodyPartType.Torso).First().Id;
            var item = Spawn(prototype);
            Assert.That(Bodies.InsertOrgan(torso, item, slot), Is.True, $"{prototype} doesn't fit {slot}.");
            return item;
        }

        public async ValueTask DisposeAsync()
        {
            await Pair.CleanReturnAsync();
            await Pair.DisposeAsync();
        }
    }

    private static async Task<Scene> Start(bool player = false)
    {
        var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = player, Dirty = true });
        var scene = new Scene(pair, await pair.CreateTestMap());
        await scene.Run(() =>
        {
            var maps = scene.Sys<SharedMapSystem>();
            for (var x = -2; x <= 2; x++)
            {
                for (var y = -2; y <= 2; y++)
                    maps.SetTile(scene.Map.Grid.Owner, scene.Map.Grid.Comp, new Vector2i(x, y), scene.Map.Tile.Tile);
            }

            scene.Ipc = scene.Spawn("MobIPC");
            scene.Ents.RemoveComponent<BarotraumaComponent>(scene.Ipc);
        });
        await scene.Seconds(1.5f);
        await scene.Run(() => scene.Sys<BatterySystem>().SetCharge(scene.Cell().Owner, scene.Cell().Comp.MaxCharge));
        return scene;
    }

    /// <summary>Every maker's kit goes on an IPC, looks like it and gives its own habit.</summary>
    [Test]
    public async Task MakerKitsTest()
    {
        await using var s = await Start();
        await s.Run(() =>
        {
            var kits = s.Sys<WGIpcMakerSystem>();
            var makers = s.Protos.EnumeratePrototypes<WGIpcMakerPrototype>().ToList();
            Assert.That(makers, Has.Count.EqualTo(7));
            foreach (var maker in makers)
            {
                s.Ipc = s.Spawn("MobIPC");
                var before = Chassis().Length;
                Assert.That(kits.TryFit(s.Ipc, maker.ID), Is.True, maker.ID);
                Assert.That(s.Comp<WGIpcHabitComponent>().Active, Is.EqualTo(maker.Habit), maker.ID);
                Assert.That(maker.Limbs.Values.Select(limb => limb.Id), Is.SubsetOf(Chassis()), $"{maker.ID} doesn't look like it.");
                Assert.That(Chassis(), Has.Length.EqualTo(before), $"{maker.ID} added or lost a part.");
                Assert.That(kits.TryFit(s.Ipc, maker.ID), Is.False, "the same kit fits twice.");
            }

            string[] Chassis() => s.Comp<HumanoidAppearanceComponent>().MarkingSet.Markings[MarkingCategories.Chassis]
                .Select(marking => marking.MarkingId).ToArray();
        });
    }

    /// <summary>Every face of the wheel and of a fault is an IPC screen; a picked one shows and the character's own stays as it was.</summary>
    [Test]
    public async Task LiveScreenTest()
    {
        await using var s = await Start();
        await s.Run(() =>
        {
            var markings = s.Pair.Server.ResolveDependency<MarkingManager>();
            var faces = s.Protos.EnumeratePrototypes<WGIpcScreenGroupPrototype>().SelectMany(group => group.Screens).ToList();
            Assert.That(faces, Is.Not.Empty);
            foreach (var face in faces)
                Assert.That(markings.Markings.ContainsKey(face.Id), Is.True, $"no marking {face}.");

            var screen = markings.Markings[faces[0].Id];
            s.Sys<SharedHumanoidAppearanceSystem>().AddMarking(s.Ipc, screen.ID, Color.White, forced: true);
            var screens = s.Sys<WGLiveScreenSystem>();
            Assert.That(screens.TryPick(s.Ent<WGLiveScreenComponent>(), "HumanHairAfro"), Is.False, "any marking goes on the screen.");
            Assert.That(screens.TryPick(s.Ent<WGLiveScreenComponent>(), faces[1]), Is.True);
            Assert.That(SharedWGLiveScreenSystem.Shown(s.Comp<WGLiveScreenComponent>())?.Id, Is.EqualTo(faces[1].Id));
            Assert.That(s.Comp<HumanoidAppearanceComponent>().MarkingSet.Markings.Values.SelectMany(m => m).Select(m => m.MarkingId),
                Does.Contain(screen.ID).And.Not.Contain(faces[1].Id), "the character's own screen changed.");
        });
    }

    /// <summary>A reading tells the cell's real charge.</summary>
    [Test]
    public async Task ReadingTest()
    {
        await using var s = await Start();
        await s.Run(() =>
        {
            s.Sys<BatterySystem>().SetCharge(s.Cell().Owner, s.Cell().Comp.MaxCharge * 0.42f);
            var loc = s.Pair.Server.ResolveDependency<ILocalizationManager>();
            Assert.That(s.Sys<WGMachineReadingSystem>().Read(s.Ipc, WGReadingGauge.Charge),
                Is.EqualTo(loc.GetString("wg-ipc-reading-charge", ("percent", 40f))));
            Assert.That(s.Sys<WGMachineReadingSystem>().TryStart(s.Ent<WGMachineReadingComponent>(), WGReadingGauge.Charge), Is.True);
        });
        await s.Seconds(4);
        await s.Run(() => Assert.That(s.Comp<WGMachineReadingComponent>().NextReading, Is.GreaterThan(TimeSpan.Zero), "it never read out."));
    }

    /// <summary>The module's tools fold out on extra hands, draw from the cell, and a pulse folds them in again.</summary>
    [Test]
    public async Task SpareBayTest()
    {
        await using var s = await Start();
        var own = 0;
        var before = 0f;
        await s.Run(() =>
        {
            own = s.HandCount;
            var cradle = s.Fit("sparebay", "WGIpcSpareCradle");
            var slot = s.Comp<WGSpareCradleComponent>(cradle).SlotId;
            Assert.That(s.Sys<ItemSlotsSystem>().TryInsert(cradle, slot, s.Spawn("BorgModuleTool"), null), Is.True, "the module doesn't fit.");
            var bay = s.Sys<WGSpareBaySystem>();
            Assert.That(bay.UnfoldRefusal(s.Ent<WGSpareBayComponent>())?.Id, Is.Null);
            Assert.That(bay.TryUnfold(s.Ent<WGSpareBayComponent>()), Is.True);
            Assert.That(s.HandCount, Is.GreaterThan(own));
            before = s.Cell().Comp.CurrentCharge;
        });
        await s.Seconds(5);
        await s.Run(() =>
        {
            Assert.That(s.Cell().Comp.CurrentCharge, Is.LessThan(before - 3f), "the tools draw nothing.");
            s.Sys<WGSpareBaySystem>().Fold(s.Ipc);
            Assert.That(s.HandCount, Is.EqualTo(own), "a tool's hand stayed.");
        });
    }

    /// <summary>A coil fits the chassis and holds charge; out of it, it is empty.</summary>
    [Test]
    public async Task EnergyCoilTest()
    {
        await using var s = await Start();
        await s.Run(() =>
        {
            var item = s.Fit("energycoil", "WGOrganIpcEnergyCoil");
            var coils = s.Sys<WGEnergyCoilSystem>();
            Assert.That(coils.TryGetCoil(s.Ent<WGCoilBodyComponent>(), out var coil), Is.True);
            Assert.That(coil.Owner, Is.EqualTo(item));
            coils.SetCharge(s.Ipc, coil, 1000f);
            Assert.That(coil.Comp.Charge, Is.EqualTo(1000f).Within(0.1f));
            Assert.That(s.Bodies.RemoveOrgan(item), Is.True);
            Assert.That(coil.Comp.Charge, Is.Zero, "it keeps its charge out of the chassis.");
        });
    }

    /// <summary>Steel goes in at 70%, and a known pattern comes out as a real tool.</summary>
    [Test]
    public async Task ConverterTest()
    {
        await using var s = await Start();
        WGConverterSystem workshop = default!;
        Entity<WGConverterComponent> converter = default;
        await s.Run(() =>
        {
            s.Fit("converter", "WGOrganIpcConverter");
            workshop = s.Sys<WGConverterSystem>();
            Assert.That(workshop.TryGetConverter(s.Ent<WGConverterBodyComponent>(), out converter), Is.True);
            Assert.That(workshop.TryStartFeed(s.Ent<WGConverterBodyComponent>(), s.Spawn("SheetPlasma")), Is.False, "it takes plasma.");
            Assert.That(workshop.TryStartFeed(s.Ent<WGConverterBodyComponent>(), s.Spawn("SheetSteel10")), Is.True);
        });
        await s.Seconds(3);
        await s.Run(() =>
        {
            Assert.That(converter.Comp.Stock[Steel], Is.EqualTo(700));
            Assert.That(workshop.TryPrint(s.Ent<WGConverterBodyComponent>(), Wrench), Is.False, "it prints what it never learned.");
            var pattern = workshop.FindPattern(converter.Comp, s.Spawn(Wrench));
            Assert.That(pattern, Is.Not.Null, "it can't learn a wrench.");
            converter.Comp.Patterns.Add(pattern!.ID);
            Assert.That(workshop.TryPrint(s.Ent<WGConverterBodyComponent>(), pattern.ID), Is.True);
        });
        await s.Seconds(8);
        await s.Run(() => Assert.That(s.Sys<SharedHandsSystem>().EnumerateHeld((s.Ipc, null))
            .Any(held => s.Comp<MetaDataComponent>(held).EntityPrototype?.ID == Wrench), Is.True, "nothing was printed."));
    }

    /// <summary>Programs load, run and close, every job on the list exists, and a character keeps what it knows.</summary>
    [Test]
    public async Task SoftwareTest()
    {
        await using var s = await Start();
        await s.Run(() =>
        {
            var events = s.Pair.Server.ResolveDependency<IReflectionManager>().GetAllChildren<DoAfterEvent>().Select(type => type.Name).ToHashSet();
            foreach (var jobs in s.Protos.EnumeratePrototypes<WGSynthJobsPrototype>())
                Assert.That(jobs.Events.Where(name => !events.Contains(name)), Is.Empty);

            var software = s.Sys<WGSynthSoftwareSystem>();
            var memory = s.Ent<WGSynthMemoryComponent>();
            Assert.That(software.TryGetCore(memory, out var core), Is.True, "the IPC has nothing to run programs on.");
            foreach (var program in s.Protos.EnumeratePrototypes<WGSynthProgramPrototype>())
            {
                software.Learn(memory, program.ID);
                Assert.That(core.Comp.Library.Select(id => id.Id), Does.Contain(program.ID));
                Assert.That(software.Run(memory, program.ID), Is.True, $"{program.ID} didn't load.");
                Assert.That(software.UsedBlocks(core.Comp), Is.EqualTo(program.Blocks));
                Assert.That(software.Close(memory, program.ID), Is.True);
                Assert.That(core.Comp.Active, Is.Empty);
            }

            var known = s.Protos.EnumeratePrototypes<WGSynthProgramPrototype>().Select(program => program.ID).ToHashSet();
            var profile = HumanoidCharacterProfile.DefaultWithSpecies("IPC").WithPrograms(known);
            Assert.That(HumanoidCharacterProfile.ProgramsFromStored(profile.ProgramsToStored()), Is.EquivalentTo(known));
        });
    }

    /// <summary>A screen its player made is the same after it is written down and read again, and every species without one says so.</summary>
    [Test]
    public async Task OwnScreenTest()
    {
        await using var s = await Start();
        await s.Run(() =>
        {
            var code = WGVisorCode.Write(new WGVisorDesign(), s.Protos);
            Assert.That(code, Is.Not.Empty);
            Assert.That(WGVisorCode.Clean(code, s.Protos), Is.EqualTo(code), "a second reading changes it.");

            Assert.That(WGVisorCode.VisorOf("IPC", s.Protos, s.Ents.ComponentFactory, WGBiotype.Synthetic), Is.Not.Null, "an IPC has no screen.");
            Assert.That(WGVisorCode.VisorOf("Human", s.Protos, s.Ents.ComponentFactory, WGBiotype.Organic), Is.Null, "flesh has a visor.");
            Assert.Multiple(() =>
            {
                foreach (var species in s.Protos.EnumeratePrototypes<SpeciesPrototype>().Where(species => species.RoundStart))
                {
                    var visor = WGVisorCode.VisorOf(species.ID, s.Protos, s.Ents.ComponentFactory, WGBiotype.Synthetic);
                    if (visor?.Head is { } head)
                        Assert.That(s.Protos.HasIndex(head), Is.True, $"{species.ID}: no {head}.");
                }
            });
        });
    }

    /// <summary>An IPC in a chair at the helm asks the owner first, plugs in, pays in charge and comes back to its body.</summary>
    [Test]
    public async Task HelmLinkTest()
    {
        await using var s = await Start(true);
        EntityUid helm = default;
        await s.Run(() =>
        {
            s.Sys<MindSystem>().ControlMob(s.Pair.Player!.UserId, s.Ipc);
            s.Ents.EnsureComponent<WGShipAccessComponent>(s.Map.Grid.Owner).OwnerUsers.Add(s.Pair.Player.UserId);
            helm = s.Spawn("ComputerShuttle", 1f);
            s.Sys<PowerReceiverSystem>().SetNeedsPower(helm, false);
        });
        await s.Seconds(1.5f);
        await s.Run(() =>
        {
            var links = s.Sys<WGHelmLinkSystem>();
            Assert.That(links.TryStartPlug(s.Ent<WGHelmPortComponent>(), helm), Is.False, "it plugged in standing up.");
            Assert.That(s.Sys<SharedBuckleSystem>().TryBuckle(s.Ipc, s.Ipc, s.Spawn("Chair")), Is.True);
            Assert.That(links.TryStartPlug(s.Ent<WGHelmPortComponent>(), helm), Is.True);
        });
        await s.Seconds(9);
        await s.Run(() =>
        {
            Assert.That(s.Ents.HasComponent<WGHelmLinkComponent>(s.Ipc), Is.True, "it didn't plug in.");
            s.Sys<WGHelmLinkSystem>().Unplug(s.Ent<WGHelmLinkComponent>(), WGHelmEnd.Returned);
            Assert.That(s.Ents.HasComponent<WGHelmLinkComponent>(s.Ipc), Is.False);
            Assert.That(s.Pair.Player!.AttachedEntity, Is.EqualTo(s.Ipc));
        });
    }

    /// <summary>A mind goes into an empty core as itself and comes back; the core is as empty and as named as it was.</summary>
    [TestCase(false)]
    [TestCase(true)]
    public async Task CoreUploadTest(bool coreLost)
    {
        await using var s = await Start(true);
        EntityUid core = default, brain = default;
        var coreName = string.Empty;
        await s.Run(() =>
        {
            s.Sys<MindSystem>().ControlMob(s.Pair.Player!.UserId, s.Ipc);
            s.Sys<MetaDataSystem>().SetEntityName(s.Ipc, "Testing Machine");
            core = s.Spawn("PlayerStationAiEmpty", 1f);
            coreName = s.Comp<MetaDataComponent>(core).EntityName;
        });
        await s.Seconds(1);
        for (var visit = 0; visit < 2; visit++)
        {
            await s.Run(() =>
            {
                var uploads = s.Sys<WGCoreUploadSystem>();
                Entity<WGCoreHostComponent> host = (core, s.Comp<WGCoreHostComponent>(core));
                Assert.That(uploads.TryStartMove(s.Ipc, host), Is.True, $"refused: {uploads.Refusal(s.Ipc, host)}");
            });
            await s.Seconds(11);
            await s.Run(() =>
            {
                Assert.That(s.Sys<SharedStationAiSystem>().TryGetHeld(new Entity<StationAiCoreComponent?>(core, null), out var held), Is.True, "there is no brain in the core.");
                brain = held!.Value;
                Assert.That(s.Pair.Player!.AttachedEntity, Is.EqualTo(brain), "the player isn't in the core.");
                Assert.That(s.Comp<MetaDataComponent>(brain).EntityName, Is.EqualTo("Testing Machine"));
                Assert.That(s.Ents.HasComponent<WGEmptyBodyComponent>(s.Ipc), Is.True);
                if (coreLost)
                    s.Ents.DeleteEntity(core);
                else
                    Assert.That(s.Sys<WGCoreUploadSystem>().TryComeHome(brain, "wg-core-home"), Is.True);
            });
            await s.Seconds(1);
            await s.Run(() =>
            {
                Assert.That(s.Pair.Player!.AttachedEntity, Is.EqualTo(s.Ipc), "the player isn't back in the body.");
                Assert.That(s.Ents.HasComponent<WGEmptyBodyComponent>(s.Ipc), Is.False);
                Assert.That(s.Ents.EntityExists(brain), Is.False, "the brain made for the visit stayed.");
                if (coreLost)
                    return;

                Assert.That(s.Comp<MetaDataComponent>(core).EntityName, Is.EqualTo(coreName));
                Assert.That(s.Ents.HasComponent<WGCoreOccupiedComponent>(core), Is.False);
            });
            if (coreLost)
                break;
        }
    }
}
