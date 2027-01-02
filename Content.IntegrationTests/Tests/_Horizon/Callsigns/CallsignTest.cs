#nullable enable
using System.Linq;
using Content.Server.Database;
using Content.Server.IdentityManagement;
using Content.Server.Station.Systems;
using Content.Shared._Horizon.Callsigns;
using Content.Shared.Access.Systems;
using Content.Shared.Chat;
using Content.Shared.Inventory;
using Content.Shared.Preferences;
using Content.Shared.Roles;
using Content.Shared.Verbs;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Robust.Shared.Configuration;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Localization;
using Robust.Shared.Log;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Horizon.Callsigns;

/// <summary>
/// A callsign is cleaned up and saved with the character, and only replaces the name seen on examining and in chat when its owner asks.
/// </summary>
[TestFixture]
public sealed class CallsignTest
{
    private static readonly ProtoId<JobPrototype> Job = "Contractor";

    [Test]
    public async Task ShownOnlyWhenChosen()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;
        var ent = server.EntMan;
        var map = await pair.CreateTestMap();
        var callsigns = ent.System<CallsignSystem>();
        EntityUid mob = default, viewer = default, ghost = default;
        string shown = string.Empty;

        await server.WaitPost(() =>
        {
            shown = server.ResolveDependency<ILocalizationManager>().GetString("horizon-callsign-examine", ("callsign", "Ворон"));
            var profile = new HumanoidCharacterProfile().WithName("Ivan Petrov").WithCallsign("Ворон");
            mob = ent.System<StationSpawningSystem>().SpawnPlayerMob(map.GridCoords, Job, profile, null);
            viewer = ent.SpawnEntity("MobHuman", map.GridCoords);
            ghost = ent.SpawnEntity("MobObserver", map.GridCoords);
        });
        await pair.RunTicksSync(5);

        await server.WaitAssertion(() =>
        {
            string VoiceName()
            {
                var ev = new TransformSpeakerNameEvent(mob, ent.GetComponent<MetaDataComponent>(mob).EntityName);
                ent.EventBus.RaiseLocalEvent(mob, ev);
                return ev.VoiceName;
            }

            Assert.That(callsigns.ExamineName(mob, viewer), Is.EqualTo("Ivan Petrov"));
            Assert.That(callsigns.ChatName(mob), Is.EqualTo("Ivan Petrov"));
            Assert.That(VoiceName(), Is.EqualTo("Ivan Petrov"));

            var verbs = ent.System<SharedVerbSystem>();
            var text = server.ResolveDependency<ILocalizationManager>().GetString("horizon-callsign-verb-show");
            Assert.That(verbs.GetLocalVerbs(mob, viewer, typeof(Verb)).Any(v => v.Text == text), Is.False);
            var verb = verbs.GetLocalVerbs(mob, mob, typeof(Verb)).Single(v => v.Text == text);
            verbs.ExecuteVerb(verb, mob, mob);

            Assert.That(callsigns.ExamineName(mob, viewer), Is.EqualTo(shown));
            Assert.That(callsigns.ExamineName(mob, ghost), Is.EqualTo($"Ivan Petrov ({shown})"));
            Assert.That(ent.GetComponent<MetaDataComponent>(mob).EntityName, Is.EqualTo("Ivan Petrov"));
            Assert.That(ent.System<SharedIdCardSystem>().TryFindIdCard(mob, out var id));
            Assert.That(id.Comp.FullName, Is.EqualTo("Ivan Petrov"));

            Assert.That(callsigns.ChatName(mob), Is.EqualTo(shown));
            Assert.That(VoiceName(), Is.EqualTo(shown));

            // A voice mask still wins over the callsign.
            var mask = ent.SpawnEntity("ClothingMaskGasVoiceChameleon", map.GridCoords);
            Assert.That(ent.System<InventorySystem>().TryEquip(mob, mask, "mask", silent: true, force: true));
            Assert.That(VoiceName(), Is.Not.EqualTo(shown).And.Not.EqualTo("Ivan Petrov"));

            // A covered face hides the callsign as well as the name.
            ent.EnsureComponent<Content.Shared.IdentityManagement.Components.IdentityBlockerComponent>(mob);
            id.Comp.FullName = "Someone Else";
            ent.System<IdentitySystem>().QueueIdentityUpdate(mob);
        });
        await pair.RunTicksSync(5);
        await server.WaitAssertion(() => 
        {
            Assert.That(callsigns.ExamineName(mob, viewer), Is.EqualTo("Someone Else"));
            Assert.That(callsigns.ChatName(mob), Is.EqualTo("Someone Else"));
        });

        await server.WaitPost(() => ent.System<SharedMapSystem>().DeleteMap(map.MapId));
        await pair.CleanReturnAsync();
    }

    [Test]
    public async Task CleanedAndSaved()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        var server = pair.Server;
        var session = server.PlayerMan.Sessions.Single();

        await server.WaitAssertion(() =>
        {
            string Clean(string callsign)
            {
                var profile = new HumanoidCharacterProfile().WithCallsign(callsign);
                return ((HumanoidCharacterProfile) profile.Validated(session, server.InstanceDependencyCollection)).Callsign;
            }

            Assert.That(Clean("  К-9 [bold]Ёж[/bold]\n "), Is.EqualTo("К-9 boldЁжbold"));
            Assert.That(Clean(new string('a', 100)), Has.Length.EqualTo(HumanoidCharacterProfile.MaxCallsignLength));
            Assert.That(Clean("[]"), Is.Empty);
        });

        var builder = new DbContextOptionsBuilder<SqliteServerDbContext>();
        var conn = new SqliteConnection("Data Source=:memory:");
        conn.Open();
        builder.UseSqlite(conn);
        var db = new ServerDbSqlite(() => builder.Options,
            true,
            server.ResolveDependency<IConfigurationManager>(),
            true,
            server.ResolveDependency<ILogManager>().GetSawmill("db.ops"));

        var user = new NetUserId(Guid.NewGuid());
        await db.InitPrefsAsync(user, new HumanoidCharacterProfile());
        await db.SaveCharacterSlotAsync(user, new HumanoidCharacterProfile().WithCallsign("Ворон"), 0);
        var loaded = (HumanoidCharacterProfile) (await db.GetPlayerPreferencesAsync(user))!.Characters[0];
        Assert.That(loaded.Callsign, Is.EqualTo("Ворон"));

        await pair.CleanReturnAsync();
    }

    /// <summary>The hand-kept snapshots match the model for both databases, so no migration is missing.</summary>
    [Test]
    public void MigrationsMatchModel()
    {
        using var sqlite = new SqliteServerDbContext(
            new DbContextOptionsBuilder<SqliteServerDbContext>().UseSqlite("Data Source=:memory:").Options);
        using var postgres = new PostgresServerDbContext(
            new DbContextOptionsBuilder<PostgresServerDbContext>().UseNpgsql("Host=localhost").Options);

        Assert.Multiple(() =>
        {
            Assert.That(sqlite.Database.HasPendingModelChanges(), Is.False);
            Assert.That(postgres.Database.HasPendingModelChanges(), Is.False);
        });
    }
}
