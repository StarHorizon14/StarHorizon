using System.Linq;
using Content.Server.CrewManifest;
using Content.Server.StationRecords;
using Content.Server.StationRecords.Systems;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.PDA;
using Content.Shared.Preferences;
using Content.Shared.StationRecords;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._Horizon;

[TestFixture]
public sealed class CrewManifestHiddenRolesTest
{
    /// <summary>
    /// Манифест в КПК раскрывает скрытые роли только по вставленной ID-карте той же группы.
    /// </summary>
    [Test]
    public async Task PdaIdDecidesVisibleRoles()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var ent = server.EntMan;
        var manifest = server.System<CrewManifestSystem>();
        var records = server.System<StationRecordsSystem>();
        var slots = server.System<ItemSlotsSystem>();

        await server.WaitAssertion(() =>
        {
            var station = ent.SpawnEntity(null, MapCoordinates.Nullspace);
            var recordsComp = ent.EnsureComponent<StationRecordsComponent>(station);
            var profile = new HumanoidCharacterProfile();
            foreach (var job in new[] { "Pilot", "Prisoner", "SyndicateMedic", "NFPirate" })
            {
                records.CreateGeneralRecord(station, null, job, 30, profile.Species, profile.Gender, job, null, null, profile, recordsComp);
            }

            Assert.Multiple(() =>
            {
                Check(null, "Pilot", "Prisoner");
                Check("PassengerIDCard", "Pilot", "Prisoner");
                Check("SyndicateIDCardMedic", "Pilot", "Prisoner", "SyndicateMedic");
                Check("NFPirateIDCard", "Pilot", "Prisoner", "NFPirate");
            });

            ent.DeleteEntity(station);
            return;

            void Check(string card, params string[] expected)
            {
                var pda = ent.SpawnEntity("PassengerPDA", MapCoordinates.Nullspace);
                var slot = ent.GetComponent<PdaComponent>(pda).IdSlot;
                if (slot.Item is { } old)
                    ent.DeleteEntity(old);

                if (card != null)
                    Assert.That(slots.TryInsert(pda, slot, ent.SpawnEntity(card, MapCoordinates.Nullspace), null), card);

                var (_, entries) = manifest.GetVisibleCrewManifest(station, manifest.GetPdaJob(pda));
                Assert.That(entries!.Entries.Select(e => e.JobPrototype), Is.EquivalentTo(expected), card ?? "no card");
                ent.DeleteEntity(pda);
            }
        });

        await pair.CleanReturnAsync();
    }
}
