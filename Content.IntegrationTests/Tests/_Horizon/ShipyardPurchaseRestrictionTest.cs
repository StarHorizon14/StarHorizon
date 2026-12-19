using Content.Server._NF.Shipyard.Systems;
using Content.Server.Mind;
using Content.Shared._NF.Roles.Components;
using Content.Shared.Roles;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Shipyard purchase restriction must be decided by the job of the pawn using the console,
/// not by the job written on the inserted ID card.
/// </summary>
[TestFixture]
public sealed class ShipyardPurchaseRestrictionTest
{
    private const string RestrictedJob = "AnCoMercenary";
    private const string FreeJob = "Contractor";

    [Test]
    public async Task RestrictionUsesPawnJob()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;

        var entMan = server.EntMan;
        var mindSystem = entMan.System<MindSystem>();
        var roleSystem = entMan.System<SharedRoleSystem>();
        var shipyard = entMan.System<ShipyardSystem>();

        await server.WaitAssertion(() =>
        {
            // Sanity: the AnCo mercenary job is flagged as restricted.
            Assert.That(server.ProtoMan.Index<JobPrototype>(RestrictedJob).ShipyardPurchaseRestricted, Is.True);
            Assert.That(server.ProtoMan.Index<JobPrototype>(FreeJob).ShipyardPurchaseRestricted, Is.False);

            // Pawn with AnCo mercenary job in its mind -> restricted.
            var mercenary = entMan.SpawnEntity(null, MapCoordinates.Nullspace);
            var mercMind = mindSystem.CreateMind(null);
            mindSystem.TransferTo(mercMind, mercenary, mind: mercMind);
            roleSystem.MindAddJobRole(mercMind, mercMind, silent: true, jobPrototype: RestrictedJob);
            Assert.That(shipyard.IsShipyardPurchaseRestricted(mercenary), Is.True);

            // Pawn with an ordinary job -> allowed.
            var contractor = entMan.SpawnEntity(null, MapCoordinates.Nullspace);
            var contrMind = mindSystem.CreateMind(null);
            mindSystem.TransferTo(contrMind, contractor, mind: contrMind);
            roleSystem.MindAddJobRole(contrMind, contrMind, silent: true, jobPrototype: FreeJob);
            Assert.That(shipyard.IsShipyardPurchaseRestricted(contractor), Is.False);

            // Pawn without a mind job but with an IC tracked AnCo mercenary job -> restricted.
            var tracked = entMan.SpawnEntity(null, MapCoordinates.Nullspace);
#pragma warning disable RA0002 // test setup: JobTrackingComponent has no public setter
            entMan.EnsureComponent<JobTrackingComponent>(tracked).Job = RestrictedJob;
#pragma warning restore RA0002
            Assert.That(shipyard.IsShipyardPurchaseRestricted(tracked), Is.True);

            // Pawn with no job at all -> allowed.
            var nobody = entMan.SpawnEntity(null, MapCoordinates.Nullspace);
            Assert.That(shipyard.IsShipyardPurchaseRestricted(nobody), Is.False);

            entMan.DeleteEntity(mercenary);
            entMan.DeleteEntity(contractor);
            entMan.DeleteEntity(tracked);
            entMan.DeleteEntity(nobody);
        });

        await pair.CleanReturnAsync();
    }
}
