#nullable enable
using System.Numerics;
using System.Threading.Tasks;
using Content.Server._WG.NpcCrew.Components;
using Content.Server._WG.NpcCrew.Systems;
using Content.Server.NPC.HTN;
using Content.Server.Shuttles.Components;
using Content.Shared.Access.Components;
using Content.Shared.Inventory;
using Content.Shared.PDA;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;

namespace Content.IntegrationTests.Tests._WG.NpcCrew;

public sealed partial class WGCrewTest
{
    // WOLFGATE(NpcCrew): a forgiving profile of its own, so the tests do not depend on AdsIncursion
    [TestPrototypes]
    private const string ForgivingPrototypes = @"
- type: wgCrewProfile
  id: WGTestCrewProfileForgiving
  forgivesOwn: true
  bodies: [ WGMobCrewBodyHuman ]
  skills: [ Veteran ]
  loadouts:
    WGCrewDeckhand: [ WGCrewDeckhandGear ]
    WGCrewEngineer: [ WGCrewDeckhandGear ]
    WGCrewPilot: [ WGCrewDeckhandGear ]
    WGCrewRadioOperator: [ WGCrewDeckhandGear ]
    WGCrewCaptain: [ WGCrewDeckhandGear ]
    WGCrewGunner: [ WGCrewDeckhandGear ]
    WGCrewMarine: [ WGCrewMarineGear ]
  titles:
    WGCrewPilot: wg-crew-role-marine
";

    /// <summary>A profile's own title for a role goes on the crewman's name and card; a profile without one keeps the role's.</summary>
    [Test]
    public async Task ProfileTitlesReplaceTheRolesOwn()
    {
        var deck = await CreateDeck(new Vector2(760, 760), 7, true);
        await Server.WaitAssertion(() =>
        {
            // A crew card is only issued aboard a ship, so the deck is made one.
            SEntMan.EnsureComponent<ShuttleComponent>(deck);
            var crew = Server.System<WGCrewSystem>();
            var unit = crew.SpawnCrewman("WGCrewPilot", new EntityCoordinates(deck, new Vector2(2.5f)), "titles",
                null, null, "Orion Unit 07", "WGTestCrewProfileForgiving")!.Value;
            var spacer = crew.SpawnCrewman("WGCrewPilot", new EntityCoordinates(deck, new Vector2(4.5f)), "titles",
                null, null, "Jane Doe", "WGCrewProfileHauler")!.Value;
            foreach (var member in new[] { unit, spacer })
            {
                SEntMan.GetComponent<HTNComponent>(member).Enabled = false;
                crew.Apply((member, SEntMan.GetComponent<WGCrewComponent>(member)));
            }

            var loc = Server.ResolveDependency<Robust.Shared.Localization.ILocalizationManager>();
            var title = loc.GetString("wg-crew-role-marine");
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(unit).EntityName, Is.EqualTo($"{title} Orion Unit 07"));
            Assert.That(SEntMan.GetComponent<MetaDataComponent>(spacer).EntityName,
                Is.EqualTo($"{loc.GetString("wg-crew-role-pilot")} Jane Doe"));

            var inventory = Server.System<InventorySystem>();
            Assert.That(inventory.TryGetSlotEntity(unit, "id", out var slot) && slot is { } card, Is.True, "The automaton carries a card.");
            var found = false;
            foreach (var held in inventory.GetHandOrInventoryEntities(unit))
            {
                if (SEntMan.TryGetComponent<IdCardComponent>(held, out var id))
                {
                    Assert.That(id.LocalizedJobTitle, Is.EqualTo(title));
                    found = true;
                }
                else if (SEntMan.TryGetComponent<PdaComponent>(held, out var pda) && pda.ContainedId is { } inner
                         && SEntMan.TryGetComponent<IdCardComponent>(inner, out var pdaId))
                {
                    Assert.That(pdaId.LocalizedJobTitle, Is.EqualTo(title));
                    found = true;
                }
            }

            Assert.That(found, Is.True, "The automaton's card carries its title.");
        });
    }
}
