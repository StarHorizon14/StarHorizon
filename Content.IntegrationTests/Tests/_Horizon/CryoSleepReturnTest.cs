#nullable enable
using Content.IntegrationTests.Pair;
using Content.Server._NF.CryoSleep;
using Content.Server.Mind;
using Content.Shared._NF.CryoSleep.Events;
using Robust.Server.Console;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;
using Robust.Shared.Network;

namespace Content.IntegrationTests.Tests._Horizon;

/// <summary>
/// Players must always be able to return to a body stored in cryosleep, even if someone else is in the pod.
/// </summary>
[TestFixture]
[TestOf(typeof(CryoSleepSystem))]
public sealed class CryoSleepReturnTest
{
    [Test]
    [TestCase(false, false)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(true, true)]
    public async Task ReturnToBody(bool occupied, bool podDeleted)
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var entMan = server.EntMan;
        var cryo = entMan.System<CryoSleepSystem>();
        var minds = entMan.System<MindSystem>();
        var user = pair.Player!.UserId;
        var map = await pair.CreateTestMap();

        EntityUid pod = default, body = default, other = default;
        await server.WaitPost(() =>
        {
            pod = entMan.SpawnEntity("MachineCryoSleepPod", map.GridCoords);
            body = entMan.SpawnEntity("MobHuman", map.GridCoords);
            minds.ControlMob(user, body);
        });
        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            var comp = entMan.GetComponent<CryoSleepComponent>(pod);
            Assert.That(cryo.InsertBody(body, (pod, comp), false), Is.True);
            cryo.CryoStoreBody(body, pod);
            Assert.That(cryo.HasCryosleepingBody(user), Is.True);
            Assert.That(comp.BodyContainer.ContainedEntity, Is.Null, "Storing a body must free the pod.");

            // With the original pod gone, the player has to come back at the fallback pod.
            if (podDeleted)
            {
                entMan.DeleteEntity(pod);
                pod = entMan.SpawnEntity("MachineCryoSleepPodFallback", map.GridCoords);
                comp = entMan.GetComponent<CryoSleepComponent>(pod);
            }

            if (!occupied)
                return;

            other = entMan.SpawnEntity("MobHuman", map.GridCoords);
            Assert.That(entMan.System<SharedContainerSystem>().Insert(other, comp.BodyContainer), Is.True);
        });
        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            Assert.That(minds.TryGetMind(user, out _, out var mind), Is.True);
            Assert.That(cryo.TryReturnToBody(mind!), Is.EqualTo(ReturnToBodyStatus.Success));
            Assert.That(pair.Player!.AttachedEntity, Is.EqualTo(body));
            Assert.That(cryo.HasCryosleepingBody(user), Is.False);

            var xform = entMan.GetComponent<TransformComponent>(body);
            Assert.That(xform.MapUid, Is.EqualTo(map.MapUid));
            Assert.That(entMan.GetComponent<MetaDataComponent>(body).EntityPaused, Is.False);

            var contained = entMan.GetComponent<CryoSleepComponent>(pod).BodyContainer.ContainedEntity;
            Assert.That(contained, Is.EqualTo(occupied ? other : body));
            if (occupied)
                Assert.That(xform.GridUid, Is.EqualTo(map.Grid.Owner));
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// An admin who aghosts while in the pod must have their body stored, not the temporary admin ghost.
    /// </summary>
    [Test]
    public async Task ReturnToBodyAfterAdminGhost()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var entMan = server.EntMan;
        var cryo = entMan.System<CryoSleepSystem>();
        var minds = entMan.System<MindSystem>();
        var user = pair.Player!.UserId;
        var map = await pair.CreateTestMap();

        EntityUid pod = default, body = default;
        await server.WaitPost(() =>
        {
            pod = entMan.SpawnEntity("MachineCryoSleepPod", map.GridCoords);
            body = entMan.SpawnEntity("MobHuman", map.GridCoords);
            minds.ControlMob(user, body);
        });
        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            var comp = entMan.GetComponent<CryoSleepComponent>(pod);
            Assert.That(cryo.InsertBody(body, (pod, comp), false), Is.True);
            Assert.That(minds.TryGetMind(user, out var mindId, out var mind), Is.True);
            minds.Visit(mindId!.Value, entMan.SpawnEntity("AdminObserver", map.GridCoords), mind);
            cryo.CryoStoreBody(body, pod);
        });
        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            Assert.That(cryo.TryGetSleepingBody(user, out var stored, out _), Is.True);
            Assert.That(stored, Is.EqualTo(body));

            var xform = entMan.GetComponent<TransformComponent>(body);
            Assert.That(entMan.GetComponent<MetaDataComponent>(xform.MapUid!.Value).EntityName, Is.EqualTo("Cryosleep storage"));
            Assert.That(xform.LocalPosition, Is.EqualTo(System.Numerics.Vector2.Zero));

            Assert.That(minds.TryGetMind(user, out _, out var mind), Is.True);
            Assert.That(cryo.TryReturnToBody(mind!), Is.EqualTo(ReturnToBodyStatus.Success));
            Assert.That(pair.Player!.AttachedEntity, Is.EqualTo(body));
        });

        await pair.CleanReturnAsync();
    }

    /// <summary>
    /// The cryobodies command finds a stored body by player name and ID, and still lists the body once its player has given it up.
    /// </summary>
    [Test]
    public async Task CryoBodiesCommand()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true, Dirty = true });
        var server = pair.Server;
        var entMan = server.EntMan;
        var cryo = entMan.System<CryoSleepSystem>();
        var minds = entMan.System<MindSystem>();
        var console = server.ResolveDependency<IServerConsoleHost>();
        var player = pair.Player!;
        var map = await pair.CreateTestMap();

        await server.WaitAssertion(() =>
        {
            var pod = entMan.SpawnEntity("MachineCryoSleepPod", map.GridCoords);
            var body = entMan.SpawnEntity("MobHuman", map.GridCoords);
            minds.ControlMob(player.UserId, body);
            Assert.That(cryo.InsertBody(body, (pod, entMan.GetComponent<CryoSleepComponent>(pod)), false), Is.True);
            cryo.CryoStoreBody(body, pod);
            Assert.That(cryo.GetCryosleepingBodies(), Is.EqualTo(new[] { (body, (NetUserId?) player.UserId) }));

            var storage = entMan.GetComponent<TransformComponent>(body).MapUid;
            var ghost = player.AttachedEntity!.Value;
            Assert.That(entMan.GetComponent<TransformComponent>(ghost).MapUid, Is.Not.EqualTo(storage));
            console.ExecuteCommand(player, "cryobodies");
            console.ExecuteCommand(player, $"cryobodies {player.Name}");
            Assert.That(entMan.GetComponent<TransformComponent>(ghost).MapUid, Is.EqualTo(storage));

            // Given up by the player, the body is still there and can be reached by ID.
            cryo.ResetCryosleepState(player.UserId);
            Assert.That(cryo.GetCryosleepingBodies(), Is.EqualTo(new[] { (body, (NetUserId?) null) }));
            entMan.System<SharedTransformSystem>().SetCoordinates(ghost, map.GridCoords);
            console.ExecuteCommand(player, $"cryobodies {entMan.GetNetEntity(body)}");
            Assert.That(entMan.GetComponent<TransformComponent>(ghost).MapUid, Is.EqualTo(storage));
        });

        await pair.CleanReturnAsync();
    }
}
