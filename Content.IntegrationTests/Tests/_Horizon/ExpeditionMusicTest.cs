using System.Linq;
using Content.Client._Horizon.ExpeditionMusic;
using System.Numerics;
using Content.Server.Shuttles.Events;
using Content.Shared._Horizon.ExpeditionMusic;
using Content.Shared.Inventory;
using Content.Shared.Radio.Components;
using Content.Shared.Salvage.Expeditions;
using Robust.Shared.Audio;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;
using Robust.Shared.Log;
using Robust.Shared.Map;
using Robust.Shared.Maths;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Ключ музыки экспедиции: вставляется в свой слот гарнитуры, на экспедиции включает фон, на финальном отсчёте -
/// музыку эвакуации, вынутый ключ музыку выключает.
/// </summary>
[TestFixture]
public sealed class ExpeditionMusicTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: ExpeditionMusicTestMob
  components:
  - type: Inventory
    templateId: human
  - type: MobState
  - type: Eye
";

    [Test]
    public void GaplessStartsJustBeforeTheEnd()
    {
        Assert.That(ExpeditionMusicSystem.ShouldStartNext(12.7f, 5f), Is.False);
        Assert.That(ExpeditionMusicSystem.ShouldStartNext(12.7f, 12.6f), Is.True);
        Assert.That(ExpeditionMusicSystem.ShouldStartNext(0f, 0f), Is.False, "неизвестная длина");
    }

    [Test]
    public async Task KeyInHeadsetPlaysExpeditionMusic()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, FailureLogLevel = LogLevel.Fatal });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var inventory = server.System<InventorySystem>();
        var containers = server.System<SharedContainerSystem>();
        var music = pair.Client.System<ExpeditionMusicSystem>();

        EntityUid headset = default, key = default;
        BaseContainer keys = default!;
        Content.Server.Salvage.Expeditions.SalvageExpeditionComponent expedition = default!;
        await server.WaitPost(() =>
        {
            var mob = server.EntMan.SpawnEntity("ExpeditionMusicTestMob", map.GridCoords);
            headset = server.EntMan.SpawnEntity("ClothingHeadsetGrey", map.GridCoords);
            key = server.EntMan.SpawnEntity("HorizonExpeditionMusicKey", map.GridCoords);
            Assert.That(inventory.TryEquip(mob, headset, "ears", force: true));
            // Ключ музыки вставляется в гарнитуру как обычный ключ шифрования, рядом с ключом общего канала.
            keys = containers.GetContainer(headset, EncryptionKeyHolderComponent.KeyContainerName);
            Assert.That(containers.Insert(key, keys));
            Assert.That(server.EntMan.GetComponent<EncryptionKeyHolderComponent>(headset).Channels, Does.Contain("Common"), "радио работает");

            server.PlayerMan.SetAttachedEntity(server.PlayerMan.Sessions.First(), mob, out _, true);
        });

        await pair.RunSeconds(1.5f);
        Assert.That(music.LocalHasKey);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.None), "не на экспедиции");

        await server.WaitPost(() =>
        {
            expedition = server.EntMan.AddComponent<Content.Server.Salvage.Expeditions.SalvageExpeditionComponent>(map.MapUid);
            expedition.SelectedSong = new ResolvedPathSpecifier("/Audio/Expedition/deadline.ogg");
            expedition.MissionParams = new SalvageMissionParams();
            expedition.EndTime = server.Resolve<IGameTiming>().CurTime + TimeSpan.FromHours(1);
            server.EntMan.Dirty(map.MapUid, expedition);
        });
        await pair.RunSeconds(1.5f);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Ambient));

        // Шаттл прыгнул в БСС на экспедицию: музыка полёта; вышел из БСС: стингер, потом фон.
        await server.WaitPost(() =>
        {
            var started = new FTLStartedEvent(map.Grid, new EntityCoordinates(map.MapUid, Vector2.Zero), null, Matrix3x2.Identity, Angle.Zero);
            server.EntMan.EventBus.RaiseLocalEvent(map.Grid.Owner, ref started, true);
        });
        await pair.RunSeconds(1.5f);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Rig));
        Assert.That(music.CurrentTrack, Does.Contain("_RIG_"));

        await server.WaitPost(() =>
        {
            var completed = new FTLCompletedEvent(map.Grid, map.MapUid);
            server.EntMan.EventBus.RaiseLocalEvent(map.Grid.Owner, ref completed, true);
        });
        await pair.RunSeconds(1.5f);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Ambient));
        Assert.That(music.CurrentTrack, Does.EndWith("_Tittle.ogg"), "после выхода из БСС стингер посадки");

        // Шаттл улетел с экспедиции: победная мелодия.
        await server.WaitPost(() =>
        {
            var started = new FTLStartedEvent(map.Grid, EntityCoordinates.Invalid, map.MapUid, Matrix3x2.Identity, Angle.Zero);
            server.EntMan.EventBus.RaiseLocalEvent(map.Grid.Owner, ref started, true);
        });
        await pair.RunSeconds(1.5f);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Win));
        Assert.That(music.CurrentTrack, Does.Contain("_WINSCREEN_"));

        await server.WaitPost(() =>
        {
            var completed = new FTLCompletedEvent(map.Grid, map.MapUid);
            server.EntMan.EventBus.RaiseLocalEvent(map.Grid.Owner, ref completed, true);
        });
        await pair.RunSeconds(1.5f);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Ambient));

        // Идёт волна: музыка волны, пока жив её последний моб.
        EntityUid waveMob = default;
        await server.WaitPost(() =>
        {
            waveMob = server.EntMan.SpawnEntity("ExpeditionMusicTestMob", map.GridCoords);
            server.EntMan.AddComponent<Content.Server._Horizon.ExpeditionWaves.ExpeditionWaveMobComponent>(waveMob);
            server.EntMan.AddComponent<Content.Shared._Horizon.ExpeditionWaves.ExpeditionWaveActiveComponent>(map.MapUid);
        });
        await pair.RunSeconds(1.5f);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Wave));
        Assert.That(music.CurrentTrack, Does.Contain("_WD_"));

        await server.WaitPost(() => server.EntMan.DeleteEntity(waveMob));
        await pair.RunSeconds(1.5f);
        await server.WaitPost(() => Assert.That(server.EntMan.HasComponent<Content.Shared._Horizon.ExpeditionWaves.ExpeditionWaveActiveComponent>(map.MapUid), Is.False, "волна кончилась"));
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Ambient));

        await server.WaitPost(() =>
        {
            expedition.Stage = ExpeditionStage.MusicCountdown;
            server.EntMan.Dirty(map.MapUid, expedition);
        });
        await pair.RunSeconds(1.5f);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.Extraction));

        await pair.Client.WaitAssertion(() =>
        {
            var query = pair.Client.EntMan.EntityQueryEnumerator<Content.Client.Salvage.SalvageExpeditionComponent>();
            while (query.MoveNext(out var comp))
                Assert.That(comp.Stream, Is.Null, "обычная музыка конца экспедиции не играет");
        });

        await server.WaitPost(() => Assert.That(containers.Remove(key, keys)));
        await pair.RunSeconds(1.5f);
        Assert.That(music.LocalHasKey, Is.False);
        Assert.That(music.CurrentScene, Is.EqualTo(ExpeditionMusicSystem.Scene.None));

        await pair.CleanReturnAsync();
    }
}
