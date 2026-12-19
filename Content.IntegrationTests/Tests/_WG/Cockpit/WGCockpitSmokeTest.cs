#nullable enable annotations

using System.Linq;
using System.Numerics;
using Content.Client._Mono.FireControl.UI;
using Content.Client._WG.Cockpit;
using Content.Client.Shuttles.UI;
using Content.Client.UserInterface.Screens;
using Content.IntegrationTests.Tests.Interaction;
using Content.Server.Shuttles.Components;
using Content.Server.Shuttles.Systems;
using Content.Shared._Mono.FireControl;
using Content.Shared.Buckle;
using Content.Shared.Shuttles.BUIStates;
using Content.Shared.Shuttles.Components;
using Robust.Client.UserInterface;
using Robust.Shared.GameObjects;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests._WG.Cockpit;

/// <summary>StarHorizon: the instrument consoles build, and the cockpit opens, shows every page and gives the HUD back.</summary>
public sealed class WGCockpitSmokeTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task CockpitOpensEveryPageAndRestoresTheConsole()
    {
        EntityUid console = default;
        await Server.WaitAssertion(() =>
        {
            console = SEntMan.SpawnEntity("ComputerShuttle", MapData.GridCoords);
            var chair = SEntMan.SpawnEntity("Chair", MapData.GridCoords);
            SEntMan.EnsureComponent<PilotComponent>(SPlayer);
            SEntMan.System<ShuttleConsoleSystem>().AddPilot(console, SPlayer, SEntMan.GetComponent<ShuttleConsoleComponent>(console));
            Assert.That(SEntMan.System<SharedBuckleSystem>().TryBuckle(SPlayer, SPlayer, chair), Is.True);
        });
        await RunTicks(10);

        ShuttleConsoleWindow window = default!;
        await Client.WaitAssertion(() =>
        {
            var ui = Client.ResolveDependency<IUserInterfaceManager>();
            var screen = (InGameScreen) ui.ActiveScreen!;
            var before = screen.ChildCount;

            window = new ShuttleConsoleWindow();
            window.WgSetCockpitConsole(ToClient(SEntMan.GetNetEntity(console)));
            window.OpenCentered();
            window.Measure(new Vector2(1240, 960));
            window.Arrange(UIBox2.FromDimensions(Vector2.Zero, new Vector2(1240, 960)));

            var controller = ui.GetUIController<WGCockpitUIController>();
            Assert.That(controller.Enter(window), Is.True);
            var view = screen.Children.OfType<WGCockpitView>().Single();
            foreach (var page in new[]
                     {
                         "wg-cockpit-nav", "wg-cockpit-ship", "wg-cockpit-map", "wg-cockpit-dock",
                         "wg-cockpit-access", "wg-cockpit-systems", "wg-cockpit-alarms",
                     })
            {
                view.SelectPage(page);
                view.Measure(new Vector2(1600, 900));
                view.Arrange(UIBox2.FromDimensions(Vector2.Zero, new Vector2(1600, 900)));
            }
        });
        await RunTicks(10);
        await Client.WaitAssertion(() =>
        {
            var ui = Client.ResolveDependency<IUserInterfaceManager>();
            var screen = (InGameScreen) ui.ActiveScreen!;
            var controller = ui.GetUIController<WGCockpitUIController>();
            Assert.That(controller.Active, Is.True, "The cockpit must stay up while the pilot stays seated.");
            controller.Exit(window);
            Assert.That(screen.Children.OfType<WGCockpitView>(), Is.Empty);
            Assert.That(window.Visible, Is.True);
            Assert.That(controller.Enter(window), Is.True, "The cockpit must open a second time.");
            controller.Exit(window);
            window.Close();
        });
        await RunTicks(5);
    }

    /// <summary>The way a player gets in: seated, the helm's interface opened by the server, nothing set by hand.</summary>
    [Test]
    public async Task OpeningTheHelmWhileSeatedEntersTheCockpit()
    {
        EntityUid console = default;
        await Server.WaitAssertion(() =>
        {
            console = SEntMan.SpawnEntity("ComputerShuttle", MapData.GridCoords);
            SEntMan.RemoveComponent<Content.Server.Power.Components.ApcPowerReceiverComponent>(console);
            var chair = SEntMan.SpawnEntity("Chair", MapData.GridCoords);
            Assert.That(SEntMan.System<SharedBuckleSystem>().TryBuckle(SPlayer, SPlayer, chair), Is.True);
        });
        await RunTicks(10);
        await Server.WaitPost(() =>
        {
            SEntMan.EnsureComponent<PilotComponent>(SPlayer);
            SEntMan.System<ShuttleConsoleSystem>().AddPilot(console, SPlayer, SEntMan.GetComponent<ShuttleConsoleComponent>(console));
            SEntMan.System<SharedUserInterfaceSystem>().OpenUi(console, ShuttleConsoleUiKey.Key, SPlayer);
        });
        await RunTicks(60);
        await Client.WaitAssertion(() =>
        {
            var ui = Client.ResolveDependency<IUserInterfaceManager>();
            var controller = ui.GetUIController<WGCockpitUIController>();
            Assert.That(controller.Active, Is.True, "Opening the helm from a seat must enter the cockpit.");
        });
        await Server.WaitPost(() =>
            SEntMan.System<SharedUserInterfaceSystem>().CloseUi(console, ShuttleConsoleUiKey.Key, SPlayer));
        await RunTicks(10);
    }

    [Test]
    public async Task GunneryConsoleBuildsAndListsAWeapon()
    {
        await Client.WaitAssertion(() =>
        {
            var window = new FireControlWindow();
            window.OpenCentered();
            var weapon = new FireControllableEntry(new NetEntity(int.MaxValue - 1), default, "Test gun", 3, true);
            var state = new FireControlConsoleBoundInterfaceState(true, new[] { weapon },
                new NavInterfaceState(250, null, null, new(), default, default, null, null, false));
            window.UpdateStatus(state);
            window.Measure(new Vector2(1180, 780));
            window.Arrange(UIBox2.FromDimensions(Vector2.Zero, new Vector2(1180, 780)));
            Assert.That(window.WeaponsList, Has.Count.EqualTo(1));
            window.Close();
        });
        await RunTicks(5);
    }
}
