namespace Content.IntegrationTests.Tests._WG.Encounters;

/// <summary>
/// StarHorizon: Wolfgate's tests crew its Dredger, whose map is not ported (WG-PORT(ShipMaps)). Under the same id they
/// get AnCo's Dabber, an armed hull with a helm, a gunnery console, a turret and docking ports. Their scenarios also
/// fly under Wolfgate's companies and pirate faction (WG-PORT(Company)), stood in for here.
/// </summary>
public static class WGTestHulls
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: vessel
  id: WGDredger
  name: MMC-GGS Dredger
  description: Test stand-in for Wolfgate's Dredger.
  price: 133100
  category: Medium
  group: Custom
  shuttlePath: /Maps/_Horizon/_Fraction/AnCo/Shuttle/Dabber.yml
  class:
  - Salvage
  engine:
  - APU

- type: characterFaction
  id: PDV
  name: PDV
  desc: Test stand-in for a Wolfgate company.
  roundstart: false

- type: characterFaction
  id: TSF
  name: TSF
  desc: Test stand-in for a Wolfgate company.
  roundstart: false

- type: characterFaction
  id: USSP
  name: USSP
  desc: Test stand-in for a Wolfgate company.
  roundstart: false

- type: characterFaction
  id: WGAshfallReavers
  name: WGAshfallReavers
  desc: Test stand-in for a Wolfgate company.
  roundstart: false

- type: npcFaction
  id: PirateNF
  hostile:
  - NanoTrasen
";
}
