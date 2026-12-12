#nullable enable
using Content.IntegrationTests.Tests.Interaction;
using Content.Server._Horizon.Planet;
using Content.Server.Atmos.Components;
using Content.Shared.Gravity;
using Content.Shared.Weather;
using Robust.Shared.Console;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests._WG.PlanetControl;

/// <summary>StarHorizon: the planet control command changes a planet's light, weather, air and gravity, and only a planet's.</summary>
public sealed class WGPlanetControlTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    private async Task Run(string command)
    {
        await Server.WaitPost(() => Server.ResolveDependency<IConsoleHost>().ExecuteCommand(command));
    }

    [Test]
    public async Task TheCommandChangesAPlanetsSky()
    {
        MapId map = default;
        await Server.WaitAssertion(() =>
        {
            var planet = SEntMan.System<PlanetSystem>().SpawnPlanet("Grasslands");
            map = SEntMan.GetComponent<MapComponent>(planet).MapId;
        });
        await RunTicks(5);

        var id = (int) map;
        await Run($"wg_planetcontrol light {id} #102030");
        await Run($"wg_planetcontrol temperature {id} 250");
        await Run($"wg_planetcontrol gravity {id} off");
        await Run($"wg_planetcontrol weather {id} Rain 60");
        await RunTicks(5);

        await Server.WaitAssertion(() =>
        {
            var maps = SEntMan.System<Robust.Shared.GameObjects.SharedMapSystem>();
            var uid = maps.GetMapOrInvalid(map);
            Assert.That(SEntMan.GetComponent<MapLightComponent>(uid).AmbientLightColor, Is.EqualTo(Color.FromHex("#102030")));
            Assert.That(SEntMan.GetComponent<MapAtmosphereComponent>(uid).Mixture.Temperature, Is.EqualTo(250f).Within(0.01f));
            Assert.That(SEntMan.GetComponent<GravityComponent>(uid).Enabled, Is.False);
            Assert.That(SEntMan.GetComponent<WeatherComponent>(uid).Weather, Is.Not.Empty);
        });

        await Run($"wg_planetcontrol gravity {id} on");
        await Run($"wg_planetcontrol weather {id} clear");
        await RunTicks(5);

        await Server.WaitAssertion(() =>
        {
            var uid = SEntMan.System<Robust.Shared.GameObjects.SharedMapSystem>().GetMapOrInvalid(map);
            Assert.That(SEntMan.GetComponent<GravityComponent>(uid).Enabled, Is.True);
        });
    }
}
