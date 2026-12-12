using Content.Server.Salvage.Expeditions;
using Content.Shared.Salvage.Expeditions;
using Robust.Shared.Audio;
using Robust.Shared.GameObjects;
using Robust.Shared.Log;
using Robust.Shared.Timing;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>Команда expeditiontime ставит, прибавляет и убавляет время экспедиции.</summary>
[TestFixture]
public sealed class ExpeditionTimeCommandTest
{
    [Test]
    public async Task CommandChangesExpeditionTime()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { FailureLogLevel = LogLevel.Fatal });
        var server = pair.Server;
        var map = await pair.CreateTestMap();
        var timing = server.Resolve<IGameTiming>();

        SalvageExpeditionComponent expedition = default!;
        await server.WaitPost(() =>
        {
            expedition = server.EntMan.AddComponent<SalvageExpeditionComponent>(map.MapUid);
            expedition.SelectedSong = new ResolvedPathSpecifier("/Audio/Expedition/deadline.ogg");
            expedition.MissionParams = new SalvageMissionParams();
            expedition.EndTime = timing.CurTime + TimeSpan.FromHours(1);
        });

        var net = server.EntMan.GetNetEntity(map.MapUid);
        async Task Run(string arg, double expectedMinutes)
        {
            await server.WaitPost(() =>
            {
                server.ConsoleHost.ExecuteCommand($"expeditiontime {arg} {net}");
                var left = (expedition.EndTime - timing.CurTime).TotalMinutes;
                Assert.That(left, Is.EqualTo(expectedMinutes).Within(0.05), arg);
            });
        }

        await Run("5", 5);
        await Run("+2", 7);
        await Run("-3", 4);
        await Run("-10", 0);

        // Время прибавили после начала отсчёта конца: отсчёт начинается заново.
        await server.WaitPost(() => expedition.Stage = ExpeditionStage.MusicCountdown);
        await Run("30", 30);
        Assert.That(expedition.Stage, Is.EqualTo(ExpeditionStage.Running));

        await pair.CleanReturnAsync();
    }
}
