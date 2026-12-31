## Contractors

wg-contractor-cael-port = Frontier Port Authority
wg-contractor-cael-port-desc = Runs the sector's mail and freight out of Frontier Outpost.
wg-contractor-cael-marshals = Frontier Marshals
wg-contractor-cael-marshals-desc = Keeps the lanes around Frontier Outpost clear of the people who make them dangerous.
wg-contractor-mmc = Mieyo Manufacturing Concern
wg-contractor-mmc-desc = MMC buys ore by the crate and pays to keep its claims its own.
wg-contractor-sevastopol = Edison Data Storage
wg-contractor-sevastopol-desc = Keeps the sector's records, and wants its data moved by hand and never read.
wg-contractor-stellar-blessing = Grifty's Settlement Board
wg-contractor-stellar-blessing-desc = A colony ship of Frontier citizens that needs everything a new settlement needs.
wg-contractor-halcyon = NFSD Logistics
wg-contractor-halcyon-desc = Supplies the NFSD at the NFSD Outpost, and pays crews that thin out the pirates.
wg-contractor-camelot = The Waypoint Station Harbourmaster
wg-contractor-camelot-desc = Keeps the Waypoint Station fed, fuelled and trading, a long way from anywhere.
wg-contractor-anomalous-lab = Anomalous Lab Directorate
wg-contractor-anomalous-lab-desc = The sector's research station; pays well for anything strange, intact and delivered.

## Bounty targets

wg-contract-target-skip = Bail jumper {$designation}
wg-contract-target-data-thief = Data thief {$designation}
wg-contract-target-claim-jumper = Claim jumpers {$designation}
wg-contract-target-smuggler = Smuggler {$designation}
wg-contract-target-raider-pair = Raider pair {$designation}
wg-contract-target-gunship = Raider gunship {$designation}
wg-contract-target-warlord = Warlord {$designation}

wg-contract-goods-anomaly-core = anomaly cores

## Frontier Port Authority

wg-contract-cael-parcel-run = Parcel run to {$destination}
wg-contract-cael-parcel-run-brief = {$count ->
    [one] A sealed parcel is waiting at the board for {$destination}.
   *[other] {$count} sealed parcels are waiting at the board for {$destination}.
} Hand-carried; any shuttle will do. {$count ->
    [one] Walk it aboard the station and it's signed for.
   *[other] Walk them aboard the station and they're signed for.
}

wg-contract-cael-priority-mail = Priority mail for {$destination}
wg-contract-cael-priority-mail-brief = {$count} priority parcels for {$destination}, {$km} km out. The clock is short and the addressees are impatient. A quick shuttle is worth more than a big one here.

wg-contract-cael-fragile = Fragile goods to {$destination}
wg-contract-cael-fragile-brief = {$count ->
    [one] A fragile parcel goes
   *[other] {$count} fragile parcels go
} to {$destination}. {$count ->
    [one] It is insured, so a deposit is taken against it. Don't get into a fight with it in your bag.
   *[other] They are insured, so a deposit is taken against them. Don't get into a fight with them in your bag.
}

wg-contract-cael-general-freight = General freight to {$destination}
wg-contract-cael-general-freight-brief = {$count} crates of general stores for {$destination}, {$km} km out. They need a hold or a lot of patience: load them at the board, fly them over, and drag them onto the station.

wg-contract-cael-inbound-freight = Freight pickup at {$origin}
wg-contract-cael-inbound-freight-brief = {$count} crates of machine parts are sitting at {$origin} with Frontier Outpost's name on them. Collect them there and bring them back to Frontier Outpost. You'll need a hold.

wg-contract-cael-bulk-freight = Bulk freight to {$destination}
wg-contract-cael-bulk-freight-brief = {$count} heavy equipment crates for {$destination}, {$km} km out. This is a job for a real freighter; a light shuttle will crawl. A deposit is held against the cargo.

wg-contract-cael-luxury-convoy = Insured convoy to {$destination}
wg-contract-cael-luxury-convoy-brief = {$count} crates of luxury goods for {$destination}, worth more than most ships that will carry them. The insurer wants a large deposit and expects you to arrive. Bring escorts if you have friends.

wg-contract-cael-station-stores = Station stores for Frontier Outpost
wg-contract-cael-station-stores-brief = Frontier Outpost's maintenance crews are short of stock: {$goods}. Pack them into the manifest crate at the board and close it anywhere aboard the station.

wg-contract-cael-medical-stock = Medical stock for Frontier Outpost
wg-contract-cael-medical-stock-brief = The infirmary is running low: {$goods}. Buy, make or find them, pack the manifest crate and close it aboard Frontier Outpost.

## Frontier Marshals

wg-contract-marshal-skip = Bail jumper near {$home}
wg-contract-marshal-skip-brief = {$target} skipped a hearing and is drifting about {$km} km from {$home} in an unarmed shuttle. They won't fight, but they will run. Disable or destroy the shuttle; a gun or a boarding party will do.

wg-contract-marshal-smuggler = Smuggler run near {$home}
wg-contract-marshal-smuggler-brief = {$target} is moving contraband through the lanes around {$home} in a lightly armed runner. Expect them to run and to shoot back. Destroy the ship.

wg-contract-marshal-raiders = Raider pair near {$home}
wg-contract-marshal-raiders-brief = Two raiders are working a lane about {$km} km out from {$home} and firing on anyone who comes close. Both hulls have to go. Bring a gunboat or a friend.

wg-contract-marshal-gunship = Raider gunship near {$home}
wg-contract-marshal-gunship-brief = A Reaver gunship with a boarding crew is holding a lane about {$km} km out from {$home}. This needs a crewed, armed ship. The Marshals take a deposit so they know you mean it.

wg-contract-marshal-warlord = Warlord sighted near {$home}
wg-contract-marshal-warlord-brief = {$target} is sitting about {$km} km out from {$home} in a heavy warship with a veteran crew. Only take this with a warship and a crew to match. Whatever is left of the hull is yours to claim.

wg-contract-marshal-evidence = Evidence recovery
wg-contract-marshal-evidence-brief = A smuggler's hulk has turned up about {$km} km out from {$home}. Its cargo manifest is evidence in a case the Marshals would like to close. Find it aboard the wreck and bring it to the board. The wreck may not be empty.

## Mieyo Manufacturing Concern

wg-contract-mmc-iron-quota = Iron quota for the Expedition Lodge
wg-contract-mmc-iron-quota-brief = MMC's smelters want {$goods}. Mine it, pack the manifest crate from the board, and close it at the Expedition Lodge. Any mining shuttle can do this.

wg-contract-mmc-bulk-minerals = Bulk minerals for the Expedition Lodge
wg-contract-mmc-bulk-minerals-brief = The Expedition Lodge's process lines need {$goods}. Pack the manifest crate and close it at the Expedition Lodge.

wg-contract-mmc-precious-ore = Precious ore for the Expedition Lodge
wg-contract-mmc-precious-ore-brief = MMC is buying {$goods} above market. Metallic rocks further out hold the most. Pack the manifest crate and close it at the Expedition Lodge.

wg-contract-mmc-plasma-ore = Plasma ore for the Expedition Lodge
wg-contract-mmc-plasma-ore-brief = The refinery is starved of plasma: {$goods}. Pack the manifest crate and close it at the Expedition Lodge.

wg-contract-mmc-lithium = Lithium contract
wg-contract-mmc-lithium-brief = MMC needs {$goods} for cell production, and lithium is scarce. It is found in chromite asteroids. Pack the manifest crate and close it at the Expedition Lodge.

wg-contract-mmc-rare-ore = Rare ore order
wg-contract-mmc-rare-ore-brief = A board-level order: {$goods}. Expect a long search. Pack the manifest crate and close it at the Expedition Lodge.

wg-contract-mmc-refined = Refined stock for the Expedition Lodge
wg-contract-mmc-refined-brief = MMC's fabricators want finished stock: {$goods}. Smelt it, buy it or print it. Pack the manifest crate and close it at the Expedition Lodge.

wg-contract-mmc-machine-parts = Machine parts for the Expedition Lodge
wg-contract-mmc-machine-parts-brief = {$count} crates of drill and conveyor parts are waiting at the board for the Expedition Lodge, {$km} km out. They need a hold.

wg-contract-mmc-claim-jumpers = Claim jumpers near the Expedition Lodge
wg-contract-mmc-claim-jumpers-brief = {$target} have parked a gun-fitted hull on an MMC claim about {$km} km from the Expedition Lodge and warn off anyone who comes near. Remove them. A lightly armed civilian ship can do it if it doesn't sit still.

wg-contract-mmc-survey-recorder = Lost survey craft
wg-contract-mmc-survey-recorder-brief = An MMC survey craft went quiet about {$km} km out from the Expedition Lodge. Recover its flight recorder from the wreck and bring it to the Expedition Lodge.

## Edison Data Storage

wg-contract-sev-data-courier = Data courier to {$destination}
wg-contract-sev-data-courier-brief = {$count ->
    [one] An encrypted data case is
   *[other] {$count} encrypted data cases are
} ready at Edison for {$destination}. Collect at Edison, carry by hand, deliver aboard {$destination}.

wg-contract-sev-data-inbound = Archive transfer to Edison
wg-contract-sev-data-inbound-brief = {$count ->
    [one] A data case at the board is
   *[other] {$count} data cases at the board are
} bound for Edison's archive, {$km} km out. Hand-carried; any shuttle will do.

wg-contract-sev-secure-transfer = Secure transfer to {$destination}
wg-contract-sev-secure-transfer-brief = {$count} encrypted cases from Edison to {$destination}, on a tight clock. The deposit covers what the data is worth to the wrong people. Don't stop for anything.

wg-contract-sev-server-racks = Server racks for Edison
wg-contract-sev-server-racks-brief = {$count} crates of rack hardware are waiting at the board for Edison, {$km} km out. They need a hold.

wg-contract-sev-hardware = Hardware for Edison
wg-contract-sev-hardware-brief = Edison's technicians need {$goods}. Pack the manifest crate from the board and close it at Edison.

wg-contract-sev-core-recovery = Data core recovery
wg-contract-sev-core-recovery-brief = A ship carrying Edison storage cores broke up about {$km} km out from the station. Telemetry says one core survived. Find it in the wreck and bring it home before someone else reads it.

wg-contract-sev-data-thief = Data thief near Edison
wg-contract-sev-data-thief-brief = {$target} walked out of Edison with an archive and is running in an unarmed shuttle with one hired gun. Stop the ship; the data is not to leave the sector.

## Grifty's Settlement Board

wg-contract-sb-colony-stores = Colony stores
wg-contract-sb-colony-stores-brief = The colony is short of {$goods}. Pack the manifest crate from the board and close it at Grifty's. A good first contract: the colony is next door to Frontier Outpost.

wg-contract-sb-construction = Building stock for the colony
wg-contract-sb-construction-brief = The colony is building out: {$goods}. Pack the manifest crate and close it at Grifty's.

wg-contract-sb-settler-mail = Settlers' mail to {$destination}
wg-contract-sb-settler-mail-brief = {$count ->
    [one] A parcel from the colonists is
   *[other] {$count} parcels from the colonists are
} waiting at Grifty's for {$destination}. Hand-carried; any shuttle will do.

wg-contract-sb-inbound-supplies = Supplies for the colony
wg-contract-sb-inbound-supplies-brief = {$count} crates of colony stores are waiting at the board. Haul them over to Grifty's; it is close, but they need a hold or a long drag.

wg-contract-sb-medical-relief = Medical relief from {$origin}
wg-contract-sb-medical-relief-brief = {$origin} has {$count} crates of medical supplies set aside for the colony. Collect them there and bring them to Grifty's.

wg-contract-sb-ore-quota = Ore for the colony foundry
wg-contract-sb-ore-quota-brief = The colony foundry wants {$goods}. Pack the manifest crate and close it at Grifty's.

wg-contract-sb-lost-shuttle = Missing colony shuttle
wg-contract-sb-lost-shuttle-brief = A colonists' shuttle went missing about {$km} km from Grifty's. The colonists' families want to know what happened. Bring back its flight recorder.

## NFSD Logistics

wg-contract-tsf-munitions = Munitions run to the NFSD Outpost
wg-contract-tsf-munitions-brief = {$count} crates of munitions for the NFSD Outpost, {$km} km out. They're heavy and they make you a target. A deposit is held against the load.

wg-contract-tsf-reactor-parts = Reactor parts for the NFSD Outpost
wg-contract-tsf-reactor-parts-brief = {$count} crates of reactor components for the NFSD Outpost's engineers. Each is bulk cargo: bring a freighter with a strong drive, and friends.

wg-contract-tsf-dispatches = Sealed dispatches to {$destination}
wg-contract-tsf-dispatches-brief = {$count ->
    [one] A sealed dispatch
   *[other] {$count} sealed dispatches
} from the NFSD Outpost for {$destination}. The clock is short. Collect {$count ->
    [one] it
   *[other] them
} at the NFSD Outpost and carry {$count ->
    [one] it
   *[other] them
} by hand.

wg-contract-tsf-med-supply = Field medical supply
wg-contract-tsf-med-supply-brief = The NFSD's medics need {$goods}. Pack the manifest crate from the board and close it at the NFSD Outpost.

wg-contract-tsf-armour-stock = Armour stock for the NFSD Outpost
wg-contract-tsf-armour-stock-brief = The NFSD Outpost's fabricators want {$goods} for plating and munitions. Pack the manifest crate and close it at the NFSD Outpost.

wg-contract-tsf-raiders = Pirate sweep
wg-contract-tsf-raiders-brief = Two raiders are preying on traffic about {$km} km from the NFSD Outpost. The NFSD would rather pay a contractor than divert a patrol. Destroy both.

wg-contract-tsf-gunship = Gunship interdiction
wg-contract-tsf-gunship-brief = A Reaver gunship with a boarding crew is about {$km} km out from the NFSD Outpost. Crewed, armed ships only. Destroy it.

wg-contract-tsf-recorder = Downed patrol recorder
wg-contract-tsf-recorder-brief = A patrol craft was lost about {$km} km out from the NFSD Outpost. Command wants its flight recorder back before anyone else listens to it. Expect the wreck to be dangerous.

## the Waypoint Station Harbourmaster

wg-contract-camelot-provisions = Provisions for the Waypoint Station
wg-contract-camelot-provisions-brief = The freeport's galleys need {$goods}. Pack the manifest crate from the board and close it at the Waypoint Station, {$km} km out.

wg-contract-camelot-fuel = Reactor fuel for the Waypoint Station
wg-contract-camelot-fuel-brief = The Waypoint Station's reactors are running thin. Bring {$goods} in the manifest crate and close it at the Waypoint Station, {$km} km out.

wg-contract-camelot-scrap-stock = Repair stock for the Waypoint Station
wg-contract-camelot-scrap-stock-brief = The freeport is held together by whatever arrives: {$goods}. Pack the manifest crate and close it at the Waypoint Station.

wg-contract-camelot-long-haul = Long haul to the Waypoint Station
wg-contract-camelot-long-haul-brief = {$count} crates of stores for the Waypoint Station, {$km} km out. A long trip through open space: bring fuel and a hold.

wg-contract-camelot-exports = The Waypoint Station exports to {$destination}
wg-contract-camelot-exports-brief = {$count} crates of the freeport's finest exports are waiting at the Waypoint Station for {$destination}. Collect them at the Waypoint Station and deliver them with seals intact.

wg-contract-camelot-parcel = Freeport mail to {$destination}
wg-contract-camelot-parcel-brief = {$count ->
    [one] A parcel at the Waypoint Station is
   *[other] {$count} parcels at the Waypoint Station are
} addressed to {$destination}. Hand-carried.

wg-contract-camelot-smuggler = Smuggler near the Waypoint Station
wg-contract-camelot-smuggler-brief = {$target} has been undercutting the freeport's traders with stolen goods. They fly a light runner near the Waypoint Station and shoot back. Destroy the ship.

wg-contract-camelot-manifest = Lost freighter's manifest
wg-contract-camelot-manifest-brief = A freighter bound for the Waypoint Station never arrived. Its wreck is about {$km} km out. Recover the cargo manifest for the insurers and bring it to the Waypoint Station.

## Anomalous Lab Directorate

wg-contract-lab-samples = Sample courier to {$destination}
wg-contract-lab-samples-brief = {$count ->
    [one] A sealed sample case
   *[other] {$count} sealed sample cases
} from the Anomalous Lab for {$destination}. Collect at the Lab. {$count ->
    [one] It hums.
   *[other] They hum.
} That is normal.

wg-contract-lab-instruments = Instruments for the Lab
wg-contract-lab-instruments-brief = {$count} crates of instruments and reagents are waiting at the board for the Anomalous Lab, {$km} km out. They need a hold.

wg-contract-lab-cores = Anomaly cores wanted
wg-contract-lab-cores-brief = The Lab wants {$goods}, any kind, intact. Pack the manifest crate from the board and close it aboard the Anomalous Lab.

wg-contract-lab-fragments = Artifact fragments wanted
wg-contract-lab-fragments-brief = The Lab is reconstructing an artifact and needs {$goods}. Salvage turns them up. Pack the manifest crate and close it aboard the Anomalous Lab.

wg-contract-lab-materials = Lab materials
wg-contract-lab-materials-brief = The Lab's fabricators need {$goods}. Pack the manifest crate and close it aboard the Anomalous Lab.

wg-contract-lab-exotic-ore = Exotic ore for the Lab
wg-contract-lab-exotic-ore-brief = The Lab is paying for {$goods}. The far belts are the place to look. Pack the manifest crate and close it aboard the Anomalous Lab.

wg-contract-lab-anomaly-sample = Anomalous wreck
wg-contract-lab-anomaly-sample-brief = Something in a wreck about {$km} km from the Lab is giving off readings it should not. Recover the sample canister and bring it to the Lab. Handle with care.

## Escort runs

wg-contract-escort-quiet = Trader {$designation}
wg-contract-escort-light = Freighter {$designation}
wg-contract-escort-heavy = Convoy freighter {$designation}

wg-contract-cael-escort-trader = Shepherd a trader to {$destination}
wg-contract-cael-escort-trader-brief = A nervous independent trader won't fly to {$destination} ({$km} km) alone. Meet {$target} at the rendezvous near {$home} and stay with it until it docks. Nobody is known to be after it; any ship will do.

wg-contract-cael-escort-freighter = Freighter escort to {$destination}
wg-contract-cael-escort-freighter-brief = {$target} is carrying Port Authority freight to {$destination}, {$km} km out, and a raider has been seen on that lane. Meet it at the rendezvous and see it there. It waits for you; a light gunboat can handle this.

wg-contract-cael-escort-convoy = Convoy escort to {$destination}
wg-contract-cael-escort-convoy-brief = A heavy freighter bound for {$destination} has attracted a two-ship raid: one raider early, a gunship later. Bring a crew and something with real guns. The freighter must arrive.

wg-contract-mmc-escort-ore-hauler = Ore hauler escort to {$destination}
wg-contract-mmc-escort-ore-hauler-brief = An MMC ore hauler is taking a load to {$destination} and pirates know it. Meet {$target} near the Expedition Lodge and keep it alive until it docks.

wg-contract-camelot-escort-trader = Freeport trader escort to {$destination}
wg-contract-camelot-escort-trader-brief = A the Waypoint Station trader is making the long run to {$destination} ({$km} km) with a raider on its tail. Meet it near the freeport and bring it in.

wg-contract-tsf-escort-supply = NFSD supply convoy to {$destination}
wg-contract-tsf-escort-supply-brief = A the NFSD supply freighter is bound for {$destination} and two raiders mean to have it. The NFSD would rather pay you than pull a patrol. Bring a crewed gunship.

## Faction boards

wg-contractor-tsf-requisitions = NFSD Requisitions
wg-contractor-tsf-requisitions-desc = NFSD work for NFSD people, paid in credits and Frontier uplink coins.
wg-contractor-ussp-commissariat = UAC Commissariat
wg-contractor-ussp-commissariat-desc = The freeport's own needs, posted for its citizens at good rates.
wg-contractor-pdv-quartermaster = Syndicate Quartermaster
wg-contractor-pdv-quartermaster-desc = Prizes and stores wanted at the Syndicate Outpost, paid in credits and doubloons.

wg-contract-tsf-faction-patrol = Lane patrol near the NFSD Outpost
wg-contract-tsf-faction-patrol-brief = NFSD Requisitions wants {$target} cleared off a NFSD lane about {$km} km from the NFSD Outpost. NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.

wg-contract-tsf-faction-sweep = Pirate sweep for the Navy
wg-contract-tsf-faction-sweep-brief = Two raiders have been hitting NFSD traffic about {$km} km out. Destroy both. Paid in credits and Frontier uplink coins.

wg-contract-tsf-faction-materiel = War materiel for the NFSD Outpost
wg-contract-tsf-faction-materiel-brief = The NFSD needs {$goods}. Pack the manifest crate and close it at the NFSD Outpost. The Syndicate and the Commissariat will hear who supplied it.

wg-contract-tsf-faction-colony-run = Navy stores to the colony
wg-contract-tsf-faction-colony-run-brief = {$count} crates of Navy stores are waiting at the NFSD Outpost for Grifty's. Collect them there and haul them over.

wg-contract-tsf-faction-convoy = NFSD convoy escort
wg-contract-tsf-faction-convoy-brief = A NFSD freighter is bound for {$destination} with a raider waiting. Meet it near the NFSD Outpost and see it home.

wg-contract-tsf-faction-recorder = Lost patrol recorder
wg-contract-tsf-faction-recorder-brief = A NFSD patrol craft went down about {$km} km from the NFSD Outpost. Bring its flight recorder back before the Syndicate finds it.

wg-contract-ussp-faction-rations = Rations for the freeport
wg-contract-ussp-faction-rations-brief = The Commissariat needs {$goods} for the freeport's canteens. Pack the manifest crate and close it at the Waypoint Station. For UAC members only.

wg-contract-ussp-faction-reactor = Reactor fuel for the freeport
wg-contract-ussp-faction-reactor-brief = The Waypoint Station's reactors run on what its citizens bring: {$goods}. Pack the manifest crate and close it at the Waypoint Station. The NFSD won't like it.

wg-contract-ussp-faction-defence = Defend the freeport lanes
wg-contract-ussp-faction-defence-brief = Two raiders are preying on ships making for the Waypoint Station, about {$km} km out. Destroy both. The Commissariat pays its own well.

wg-contract-ussp-faction-smugglers = Smuggler undercutting the freeport
wg-contract-ussp-faction-smugglers-brief = {$target} is undercutting the freeport's traders. Destroy the ship.

wg-contract-ussp-faction-convoy = Freeport convoy escort
wg-contract-ussp-faction-convoy-brief = A freeport freighter is making the long run to {$destination} ({$km} km) with a raider waiting. Meet it near the Waypoint Station and bring it through.

wg-contract-pdv-faction-prize = Prize near the Syndicate Outpost
wg-contract-pdv-faction-prize-brief = {$target} is sitting about {$km} km from the Syndicate Outpost with a hold worth taking. Take the ship. Syndicate crews only. Paid in credits and doubloons.

wg-contract-pdv-faction-rivals = Rival raiders on Syndicate ground
wg-contract-pdv-faction-rivals-brief = Two raiders who answer to nobody are hunting near the Syndicate Outpost, about {$km} km out. Show them whose ground it is. Paid in credits and doubloons.

wg-contract-pdv-faction-armoury = Stores for the Syndicate Outpost armoury
wg-contract-pdv-faction-armoury-brief = The Quartermaster wants {$goods}. Pack the manifest crate and close it at the Syndicate Outpost. The NFSD will remember who armed us.

wg-contract-pdv-faction-salvage = Plunder recovery
wg-contract-pdv-faction-salvage-brief = A freighter's wreck is drifting about {$km} km from the Syndicate Outpost. Its cargo manifest says where the rest of the convoy went. Bring it to the Syndicate Outpost.

## Crew work: quotas too big for one shuttle, priced for a crew.

wg-contract-mmc-bulk-ore = Bulk ore run for the Expedition Lodge
wg-contract-mmc-bulk-ore-brief = MMC is short on feedstock for a full smelter shift and wants {$goods}. Too much for one miner: bring a crew, pack the manifest crate from the board and close it at the Expedition Lodge.
wg-contract-mmc-deep-core = Deep core haul
wg-contract-mmc-deep-core-brief = A forward contract MMC can't fill from its own claims: {$goods}. Needs a crew of two working rock together. Pack the manifest crate and close it at the Expedition Lodge.
wg-contract-mmc-strip-claim = Strip a claim for MMC
wg-contract-mmc-strip-claim-brief = MMC has bought out a claim and wants it stripped bare before the lease runs out: {$goods}. A full mining crew's work. Pack the manifest crate and close it at the Expedition Lodge.
wg-contract-sb-foundation = Foundation pour for the colony
wg-contract-sb-foundation-brief = Grifty's Settlement Board is laying a new habitat deck and needs {$goods} all at once. Buy, print or refine them as a crew, pack the manifest crate and close it at Grifty's.
wg-contract-sb-colony-ore = Colony ore drive
wg-contract-sb-colony-ore-brief = The colony's fabricators run on raw ore and they are nearly dry. Bring {$goods} with a crew, packed in the manifest crate and closed at Grifty's.
wg-contract-tsf-faction-ore = Fleet ore requisition
wg-contract-tsf-faction-ore-brief = NFSD Requisitions needs {$goods} for the fleet's yards. Crew work, for NFSD personnel and Frontier citizens only. Close the manifest crate at the NFSD Outpost. Paid in credits and Frontier uplink coins.
wg-contract-ussp-faction-ore = Commissariat ore quota
wg-contract-ussp-faction-ore-brief = The Commissariat sets the quota and the brigade meets it: {$goods}, closed in the manifest crate at the Waypoint Station. Crew work, for UAC members only.

## Science: anomaly surveys.

wg-contract-lab-survey = Anomaly survey
wg-contract-lab-survey-brief = Survey drones picked up {$count ->
        [one] an anomaly
       *[other] {$count} anomalies
    } aboard a derelict about {$km} km from the Lab. Fly out and scan {$count ->
        [one] it
       *[other] each one
    } with an anomaly scanner before {$count ->
        [one] it collapses
       *[other] any of them collapse
    }. Scanners are in the contractor tool loadout and on any protolathe.
wg-contract-lab-infested-hulk = Infested hulk survey
wg-contract-lab-infested-hulk-brief = A hulk about {$km} km from the Lab has gone over to flesh: {$count} anomalies are feeding whatever is crawling around in there. Bring a crew, cut through the infestation and scan every anomaly aboard before one goes critical.
wg-contract-lab-xeno-nest = Xeno nest survey
wg-contract-lab-xeno-nest-brief = The Directorate has found a xeno nest grown around {$count} anomalies, about {$km} km from the Lab. They want readings from every one of them, and the nest will not make that easy. Armed crews only.
wg-contract-sev-signal-survey = Signal source survey
wg-contract-sev-signal-survey-brief = Edison's arrays are picking up interference from a derelict about {$km} km out. Scan the {$count ->
        [one] anomaly
       *[other] {$count} anomalies
    } aboard with an anomaly scanner so the archive can filter it out. Carp have been seen around it.
wg-contract-tsf-faction-anomaly = Anomalous contact
wg-contract-tsf-faction-anomaly-brief = A patrol logged {$count} anomalies and hostile life aboard a derelict about {$km} km from the NFSD Outpost. NFSD Intelligence wants every one scanned before they destabilise. Crew work, for NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.

## Tows: bring a derelict hull in.

wg-contract-cael-clear-lane = Clear a derelict from the lanes
wg-contract-cael-clear-lane-brief = A dead hull is drifting about {$km} km out from Frontier Outpost, across an approach lane. The Port Authority wants it towed in where it can be broken up. Bring it in by tether, in one piece. Towing takes a rope coil and a tether installer; bring both to take the job.
wg-contract-sb-scrap-hull = Scrap hull for the colony
wg-contract-sb-scrap-hull-brief = The colony's recyclers can turn a wreck into a season of plating. Tow the derelict about {$km} km out from Grifty's back to the colony. Carp have been nesting in it. Towing takes a rope coil and a tether installer; bring both to take the job.
wg-contract-mmc-hauler-hull = Recover a lost ore hauler
wg-contract-mmc-hauler-hull-brief = One of MMC's haulers lost power about {$km} km from the Expedition Lodge and its crew got out. MMC wants the hull back for refit. Tow it to the Expedition Lodge intact. Towing takes a rope coil and a tether installer; bring both to take the job.
wg-contract-camelot-prize-hull = Prize hull for the Waypoint Station
wg-contract-camelot-prize-hull-brief = The Harbourmaster has a buyer for a hull drifting about {$km} km from the Waypoint Station, if someone can bring it in. Something has taken root aboard. Bring a crew, clear what you must and tow the hull into the harbour. Towing takes a rope coil and a tether installer; bring both to take the job.

## Who each contractor works for, shown with every contract.

wg-contractor-cael-port-employer = the Frontier Outpost administration
wg-contractor-cael-marshals-employer = Frontier Outpost's law enforcement
wg-contractor-mmc-employer = the Mieyo Manufacturing Concern, a mining company
wg-contractor-sevastopol-employer = Edison Data Storage, an independent data haven
wg-contractor-stellar-blessing-employer = Grifty's, a civilian colony
wg-contractor-halcyon-employer = the New Frontier Sheriff's Department
wg-contractor-camelot-employer = the Waypoint Station, an independent port
wg-contractor-anomalous-lab-employer = the Anomalous Lab, an independent research station
wg-contractor-tsf-requisitions-employer = the New Frontier Sheriff's Department (NFSD and Frontier only)
wg-contractor-ussp-commissariat-employer = the UAC (UAC members only)
wg-contractor-pdv-quartermaster-employer = the Syndicate (Syndicate members only)

## Second batch.

wg-contract-halcyon-pouch = Diplomatic pouch to the Waypoint Station
wg-contract-halcyon-pouch-brief = The NFSD has a sealed pouch for the Harbourmaster at the Waypoint Station, {$km} km away, and wants it carried by someone who isn't in uniform. Deliver it unopened. The Commissariat watches who carries NFSD mail.
wg-contract-camelot-pouch = Diplomatic pouch to the NFSD Outpost
wg-contract-camelot-pouch-brief = The Harbourmaster has a sealed pouch for the NFSD Outpost, {$km} km away, and wants a neutral courier. Deliver it unopened. NFSD Requisitions keeps a list of who runs freeport errands.
wg-contract-camelot-fuel-relay = Plasma relay from the Expedition Lodge
wg-contract-camelot-fuel-relay-brief = The Waypoint Station's reactors are running lean. Collect {$count} crates of plasma canisters at {$origin} and haul them {$km} km to the freeport. They are heavy: bring a ship with a hold.
wg-contract-sb-livestock = Livestock for the colony farms
wg-contract-sb-livestock-brief = The colony's farm decks are ready for animals. Collect {$count} livestock crates from the board and haul them to Grifty's, {$km} km away. Keep them warm and pressurised.
wg-contract-sb-seed-bank = Seed bank for the colony
wg-contract-sb-seed-bank-brief = The colony is building a seed bank and wants variety: {$goods}. Buy, grow or trade for them, pack the manifest crate and close it at Grifty's.
wg-contract-sev-electronics = Circuit boards for Edison
wg-contract-sev-electronics-brief = Edison is expanding its archive and needs {$goods}. Print or salvage them, pack the manifest crate and close it at Edison.
wg-contract-halcyon-shipwright = Shipwright order for the NFSD Outpost
wg-contract-halcyon-shipwright-brief = The NFSD Outpost's yards are refitting patrol craft and need {$goods}. Pack the manifest crate and close it at the NFSD Outpost.
wg-contract-halcyon-pirate-cull = Pirate cull
wg-contract-halcyon-pirate-cull-brief = A raider pack has spread itself thin over the lanes about {$km} km from the NFSD Outpost: four light ships, each on its own. The NFSD pays for all four. Hunt them down one by one before they regroup.
wg-contract-cael-repossession = Repossession
wg-contract-cael-repossession-brief = A ship registered at Frontier Outpost left dock without settling its berthing fees or its loan, and was last seen about {$km} km out. The Port Authority wants {$target} disabled or destroyed. The Waypoint Station's fences were hoping to buy it.
wg-contract-marshals-smuggler-convoy = Smuggler convoy
wg-contract-marshals-smuggler-convoy-brief = Two smugglers are running cargo together about {$km} km from Frontier Outpost: a fast lead ship that will try to slip away, and an armed wing that covers it. The Marshals want both stopped.
wg-contract-marshals-ace = Ace hunt
wg-contract-marshals-ace-brief = A veteran pilot in a fast light ship has been raiding traffic about {$km} km from Frontier Outpost, and runs from anything that can fight back. Catch {$target} and destroy it. Bring something quick.
wg-contract-mmc-motherlode = Motherlode order
wg-contract-mmc-motherlode-brief = MMC has signed a long contract and needs a mountain of ore: {$goods}. You have most of a shift to do it. Bring a crew, a big hold and plenty of drills, then close the manifest crate at the Expedition Lodge.
wg-contract-mmc-annual-quota = Annual quota
wg-contract-mmc-annual-quota-brief = MMC's yearly quota is due and it is short by {$goods}. The biggest job on the board, priced for a full mining crew working all shift. Close the manifest crate at the Expedition Lodge.
wg-contract-tsf-faction-ammo = Ammunition drive
wg-contract-tsf-faction-ammo-brief = NFSD Requisitions is stocking the fleet's magazines and wants {$goods}. NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins; the freeport and the Syndicate Outpost won't thank you for it.
wg-contract-ussp-faction-ammo = Ammunition drive
wg-contract-ussp-faction-ammo-brief = The Commissariat is arming the brigade and wants {$goods}, closed in the manifest crate at the Waypoint Station. For UAC members. The NFSD keeps count of who arms the freeport.

wg-contract-goods-seeds = seed packets
wg-contract-goods-machine-boards = machine circuit boards
wg-contract-goods-computer-boards = computer circuit boards
wg-contract-goods-ammo = full magazines or ammo boxes

wg-contract-target-smuggler-convoy = Smuggler convoy {$designation}
wg-contract-target-ace = Ace {$designation}
wg-contract-target-repossession = Unpaid ship {$designation}
wg-contract-target-pirate-cull = Raider pack {$designation}

wg-contract-marshals-black-box = Black box from an infested hulk
wg-contract-marshals-black-box-brief = A shuttle that went missing near Frontier Outpost has turned up about {$km} km out, overrun by flesh. The Marshals want its flight recorder for the inquiry. Cut your way in, recover the recorder and bring it to the board at Frontier Outpost.
wg-contract-tsf-faction-hull = Warship hull for the NFSD Outpost
wg-contract-tsf-faction-hull-brief = NFSD Requisitions has found a wrecked warship hull about {$km} km from the NFSD Outpost and wants it back for study. Crew work, for NFSD personnel and Frontier citizens only. Towing takes a rope coil and a tether installer; bring both to take the job. Paid in credits and Frontier uplink coins.

## Contracts on the new objectives.

wg-contract-cael-mail-sweep = Mail sweep
wg-contract-cael-mail-sweep-brief = A sack of mail bound for {$count} stations around the sector. Each parcel is addressed to its own station: walk each one aboard where it belongs. One run, about {$km} km all told.
wg-contract-cael-lane-survey = Lane survey
wg-contract-cael-lane-survey-brief = The Port Authority is re-charting the approach lanes. Fly within range of {$count} survey points out from Frontier Outpost and the readings log themselves. Any ship will do.
wg-contract-cael-beacon = Relight a nav beacon
wg-contract-cael-beacon-brief = A navigation beacon on a derelict about {$km} km from Frontier Outpost has gone dark. Weld it whole and fit a fresh power cell. Once it is broadcasting, the derelict jumps away on its own.
wg-contract-marshals-carp-nests = Carp nest clearing
wg-contract-marshals-carp-nests-brief = Carp are nesting in a wreck about {$km} km from Frontier Outpost and the nests keep spawning more. Destroy every nest aboard. Expect company.
wg-contract-marshals-inspection = Customs inspection
wg-contract-marshals-inspection-brief = A ship flagged for smuggling has stopped dead about {$km} km from Frontier Outpost. Board it, find the crate with the doctored manifest and inspect it. Its crew will not welcome you.
wg-contract-marshals-lieutenant = Reaver lieutenant
wg-contract-marshals-lieutenant-brief = A Reaver lieutenant and their wingman are running raids about {$km} km from Frontier Outpost. Take them down. The Marshals expect the lieutenant's logs to point to whoever gives the orders.
wg-contract-marshals-warlord-chain = The lieutenant's warlord
wg-contract-marshals-warlord-chain-brief = The lieutenant's logs gave up their warlord's position, about {$km} km from Frontier Outpost. This offer is held for your crew alone and will not wait long. A crewed warship's work.
wg-contract-lab-artifact = Live artifact recovery
wg-contract-lab-artifact-brief = A derelict about {$km} km from the Lab holds a live xenoarchaeology artifact. Recover it and bring it aboard the Lab. Every node you unlock on it before delivery adds to the pay.
wg-contract-lab-gravity-readings = Gravity readings
wg-contract-lab-gravity-readings-brief = The Directorate wants gravity readings from {$count} points in open space near the Lab. Fly within range of each and the instruments do the rest.
wg-contract-lab-twin-survey = Twin derelict survey
wg-contract-lab-twin-survey-brief = Two derelicts drifting side by side about {$km} km from the Lab share {$count} anomalies between them. Scan every one before any collapses. A job for a crew.
wg-contract-sev-archive-pull = Archive pull
wg-contract-sev-archive-pull-brief = A derelict about {$km} km out still holds an intact archive. Stand by its terminal while it downloads; the download only runs with someone beside it, and whatever lives aboard will come for you in waves.
wg-contract-sev-deep-archive = Deep archive recovery
wg-contract-sev-deep-archive-brief = A derelict about {$km} km out holds a long download, and the xenos nesting aboard will not sit still for it. Hold the terminal as a crew until the archive is copied.
wg-contract-sev-debris-charting = Debris charting
wg-contract-sev-debris-charting-brief = Edison is charting debris fields for its maps. Fly within range of {$count} points out from the station to log each one.
wg-contract-sb-carp-nests = Carp nests near the colony
wg-contract-sb-carp-nests-brief = Carp keep coming at the colony's shuttles from a wreck about {$km} km out. Destroy every nest aboard it.
wg-contract-halcyon-beacon = Restore a patrol beacon
wg-contract-halcyon-beacon-brief = One of the NFSD's patrol beacons, on a derelict about {$km} km from the NFSD Outpost, is down. Weld it whole and fit a power cell; the derelict jumps away once the beacon is broadcasting.
wg-contract-halcyon-fleet-salvage = Fleet salvage operation
wg-contract-halcyon-fleet-salvage-brief = A battle wreck about {$km} km from the NFSD Outpost needs a full salvage crew: scan its {$count} anomalies, bring its flight recorder to the NFSD Outpost, and tow the hull home. Towing takes a rope coil and a tether installer; bring both to take the job.

## Fifth batch.

wg-contract-ussp-faction-mail = Citizens' mail to the Waypoint Station
wg-contract-ussp-faction-mail-brief = {$count} parcels for freeport citizens are waiting at {$origin}. Carry them by hand to the Waypoint Station, {$km} km away. For UAC members only.
wg-contract-ussp-faction-clinic = Clinic stock for the freeport
wg-contract-ussp-faction-clinic-brief = The freeport clinic is short of {$goods}. Pack the manifest crate and close it at the Waypoint Station. For UAC members only.
wg-contract-ussp-faction-approaches = Survey the freeport approaches
wg-contract-ussp-faction-approaches-brief = The Commissariat wants the approaches to the Waypoint Station charted. Fly within range of {$count} points out from the freeport and the readings log themselves. For UAC members only.
wg-contract-ussp-faction-beacon = Freeport beacon repair
wg-contract-ussp-faction-beacon-brief = A beacon guiding ships into the Waypoint Station sits dark on a derelict about {$km} km out. Weld it whole and fit a power cell. For UAC members only.
wg-contract-ussp-faction-customs = Freeport customs inspection
wg-contract-ussp-faction-customs-brief = A ship that has been cheating the freeport's tariffs has stopped dead about {$km} km from the Waypoint Station. Board it, find the crate with the doctored manifest and inspect it. Its crew will resist. For UAC members only.
wg-contract-ussp-faction-scrap-tow = Scrap for the freeport
wg-contract-ussp-faction-scrap-tow-brief = The freeport's yards will strip anything that floats. Tow the derelict about {$km} km from the Waypoint Station into the harbour. Towing takes a rope coil and a tether installer; bring both to take the job. For UAC members only.
wg-contract-ussp-faction-records = Recover Commissariat records
wg-contract-ussp-faction-records-brief = A Commissariat courier was lost with its records about {$km} km out, and something has made a nest of the wreck. Hold its terminal until the records are copied. Crew work, for UAC members only.
wg-contract-ussp-faction-gunship = Reaver gunship on the freeport run
wg-contract-ussp-faction-gunship-brief = A Reaver gunship is preying on ships bound for the Waypoint Station, about {$km} km out. The Commissariat will pay a full crew to end it. Crew work, for UAC members only.
wg-contract-sev-backup-tapes = Backup tape run
wg-contract-sev-backup-tapes-brief = Edison keeps off-site backups at {$count} stations around the sector. Each data case is addressed to its own station: walk each one aboard where it belongs. About {$km} km all told.
wg-contract-camelot-beacon = Harbour beacon repair
wg-contract-camelot-beacon-brief = The beacon that guides traders into the Waypoint Station has failed on a derelict about {$km} km out. Weld it whole and fit a power cell before someone misses the harbour.
wg-contract-camelot-harbour-clearance = Harbour clearance
wg-contract-camelot-harbour-clearance-brief = A dead hull is drifting into the approach to the Waypoint Station, about {$km} km out. Tow it into the harbour for scrap. Towing takes a rope coil and a tether installer; bring both to take the job.
wg-contract-mmc-heavy-convoy = Heavy ore convoy escort to {$destination}
wg-contract-mmc-heavy-convoy-brief = A heavy MMC freighter is hauling a season's ore to {$destination}, {$km} km out, and the Reavers want it. Meet {$target} near the Expedition Lodge and bring it through. Crew work, with guns.
wg-contract-mmc-outpost-core = Survey core from an abandoned outpost
wg-contract-mmc-outpost-core-brief = An abandoned MMC outpost about {$km} km from the Expedition Lodge still holds its survey core. Stand by its terminal while the core is copied; the carp living there will object.
wg-contract-sb-census-mail = Colony census mail
wg-contract-sb-census-mail-brief = Grifty's Settlement Board is sending census returns to {$count} stations around the sector. Each parcel is addressed to its own station: walk each one aboard where it belongs. About {$km} km all told.
wg-contract-halcyon-lane-survey = Marine lane survey
wg-contract-halcyon-lane-survey-brief = The NFSD is re-charting its patrol lanes. Fly within range of {$count} points out from the NFSD Outpost and the readings log themselves. Any ship will do.

## Syndicate board: Syndicate raiding, plunder and smuggling.

wg-contract-pdv-faction-convoy-raid = Raid a NFSD convoy
wg-contract-pdv-faction-convoy-raid-brief = A NFSD transport and its escort are running cargo about {$km} km from the Syndicate Outpost. Hit them both and the lanes will know whose ground this is. Crew work, for Syndicate crews only. Paid in credits and doubloons. The NFSD will not forget it.
wg-contract-pdv-faction-patrol-hunt = Break a NFSD patrol
wg-contract-pdv-faction-patrol-hunt-brief = A NFSD patrol pair has been sniffing around {$km} km from the Syndicate Outpost. Send them home in pieces. Syndicate crews only. Paid in credits and doubloons.
wg-contract-pdv-faction-warship-hunt = Sink a NFSD warship
wg-contract-pdv-faction-warship-hunt-brief = A NFSD warship and two gunboats are holding station about {$km} km from the Syndicate Outpost. The Quartermaster wants it gone, and is paying a full crew to do it. Syndicate crews only. Paid in credits and doubloons.
wg-contract-pdv-faction-hunter-killer = Hunt the hunter
wg-contract-pdv-faction-hunter-killer-brief = A mercenary bounty hunter has been taking Syndicate heads for the Marshals, and was last seen about {$km} km from the Syndicate Outpost. Return the favour. Paid in credits and doubloons.
wg-contract-pdv-faction-hostage = Take NFSD hostages
wg-contract-pdv-faction-hostage-brief = A NFSD patrol is flying about {$km} km from the Syndicate Outpost. Disable it, and the Quartermaster will see what its crew are worth to the NFSD Outpost. Syndicate crews only. Paid in credits and doubloons.
wg-contract-pdv-faction-ransom = Collect the ransom
wg-contract-pdv-faction-ransom-brief = The NFSD Outpost has agreed to pay for its people. Collect the strongbox at {$origin} and bring it to the Syndicate Outpost, {$km} km away, before anyone changes their mind. Held for your crew alone.
wg-contract-pdv-faction-plunder-tow = Plunder haul
wg-contract-pdv-faction-plunder-tow-brief = A crippled hauler is drifting about {$km} km from the Syndicate Outpost with its hold still full. Tow the whole thing in. Towing takes a rope coil and a tether installer; bring both to take the job. Paid in credits and doubloons.
wg-contract-pdv-faction-contraband = Contraband run from the Waypoint Station
wg-contract-pdv-faction-contraband-brief = A the Waypoint Station fence has {$count} crates waiting at {$origin} with the wrong labels on them. Haul them {$km} km to the Syndicate Outpost without the Commissariat looking inside. Paid in credits and doubloons.
wg-contract-pdv-faction-strongbox = Strongbox from Frontier Outpost
wg-contract-pdv-faction-strongbox-brief = A sealed strongbox is waiting at {$origin} for whoever knows to ask for it. Bring it to the Syndicate Outpost, {$km} km away, and don't let the Marshals see you carry it. Paid in credits and doubloons.
wg-contract-pdv-faction-black-market = Black market stock
wg-contract-pdv-faction-black-market-brief = The Syndicate Outpost market is running low. The Quartermaster wants {$goods}, packed in the manifest crate and closed at the Syndicate Outpost. The NFSD keeps count of who arms the Syndicate.
wg-contract-pdv-faction-picket = Picket the approaches
wg-contract-pdv-faction-picket-brief = Fly the picket: pass within range of {$count} points around the Syndicate Outpost so the Quartermaster knows the approaches are clear. Paid in credits and doubloons.
wg-contract-pdv-faction-wreck-strip = Strip a NFSD wreck
wg-contract-pdv-faction-wreck-strip-brief = A NFSD wreck about {$km} km from the Syndicate Outpost still holds its nav data. Stand by its terminal while you copy it; something aboard will object. Paid in credits and doubloons.
wg-contract-pdv-faction-fleet-plunder = Fleet plunder
wg-contract-pdv-faction-fleet-plunder-brief = A battle wreck about {$km} km from the Syndicate Outpost is ripe for picking: scan its {$count} anomalies for the Quartermaster's buyers, bring its cargo manifest to the Syndicate Outpost, and tow the hull home. Towing takes a rope coil and a tether installer; bring both to take the job. A full crew's work.
wg-contract-pdv-faction-levy = Syndicate levy
wg-contract-pdv-faction-levy-brief = The Syndicate Outpost forges are owed their levy: {$goods}, closed in the manifest crate at the Syndicate Outpost. Crew work, for Syndicate crews only. Paid in credits and doubloons.

## NFSD board: counter-piracy, lane security and fleet logistics.

wg-contract-tsf-faction-convoy-escort = NFSD convoy escort
wg-contract-tsf-faction-convoy-escort-brief = A NFSD transport is leaving the NFSD Outpost for {$destination}, {$km} km away, and NFSD Intelligence says Syndicate gunboats are waiting for it. Meet it at the rendezvous and bring it through. Crew work, for NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-dynasty-hunt = Syndicate raider hunt
wg-contract-tsf-faction-dynasty-hunt-brief = A Syndicate patrol pair is prowling the lanes about {$km} km from the NFSD Outpost. Take them down. NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-warship-hunt = Syndicate warship
wg-contract-tsf-faction-warship-hunt-brief = A Syndicate warship and its two gunboats are holding station about {$km} km from the NFSD Outpost. NFSD Requisitions will pay a full crew to sink it. NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-rescue = Rescue the captured crew
wg-contract-tsf-faction-rescue-brief = A Syndicate patrol about {$km} km from the NFSD Outpost took one of our crews. Stop that patrol and recover what it knows about where our people are held. NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-rescue-beacon = Recover the crew's locator
wg-contract-tsf-faction-rescue-beacon-brief = The patrol's logs point to a hulk about {$km} km out where the Syndicate dumped our crew's locator. Recover it and bring it to the NFSD Outpost. Expect guards. Held for your crew alone.
wg-contract-tsf-faction-confiscate = Confiscate a Syndicate prize
wg-contract-tsf-faction-confiscate-brief = A Syndicate prize hull has been abandoned about {$km} km from the NFSD Outpost. Tow it in for impound. Towing takes a rope coil and a tether installer; bring both to take the job. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-blockade = Customs blockade
wg-contract-tsf-faction-blockade-brief = A ship flagged for running NFSD contraband to the freeport has stopped dead about {$km} km from the NFSD Outpost. Board it and inspect the suspect crate. Its crew will resist. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-beacons = Lane beacon repair
wg-contract-tsf-faction-beacons-brief = A NFSD lane beacon on a derelict about {$km} km from the NFSD Outpost has gone dark. Weld it whole and fit a power cell. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-signal-sweep = Signal sweep
wg-contract-tsf-faction-signal-sweep-brief = Someone has been jamming the patrol lanes. Fly within range of {$count} points out from the NFSD Outpost and log what's broadcasting there. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-classified = Recover classified data
wg-contract-tsf-faction-classified-brief = A downed NFSD craft about {$km} km out still holds classified data. Hold its terminal until the download completes; others are after it too. Crew work, for NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-prisoner = Prisoner transfer
wg-contract-tsf-faction-prisoner-brief = The Marshals are handing a Syndicate prisoner over to the NFSD. Collect the custody papers at {$origin} and bring them to the NFSD Outpost, {$km} km away. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-gunnery = Gunnery stores
wg-contract-tsf-faction-gunnery-brief = The NFSD Outpost's gun decks want {$goods} for armour and shells. Pack the manifest crate and close it at the NFSD Outpost. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-fleet-recovery = Fleet recovery operation
wg-contract-tsf-faction-fleet-recovery-brief = A NFSD battle wreck about {$km} km from the NFSD Outpost has to come home: scan its {$count} anomalies, bring its flight recorder to the NFSD Outpost, and tow the hull in. Towing takes a rope coil and a tether installer; bring both to take the job. A full crew's work.
wg-contract-tsf-faction-marine-survey = The NFSD anomaly survey
wg-contract-tsf-faction-marine-survey-brief = The NFSD wants readings from {$count ->
        [one] an anomaly
       *[other] {$count} anomalies
    } aboard a derelict about {$km} km from the NFSD Outpost before it is cleared. Scan {$count ->
        [one] it
       *[other] every one
    } with an anomaly scanner. Paid in credits and Frontier uplink coins.

wg-contract-target-tsf-patrol = NFSD patrol {$designation}
wg-contract-target-tsf-convoy = NFSD convoy {$designation}
wg-contract-target-tsf-heavy = NFSD warship {$designation}
wg-contract-target-pdv-patrol = Syndicate patrol {$designation}
wg-contract-target-pdv-heavy = Syndicate warship {$designation}
wg-contract-target-merc-hunter = Bounty hunter {$designation}
wg-contract-escort-federation = NFSD transport {$designation}

## Frontier Settlers' Council: the colony's own board.

wg-contractor-colony-council = Frontier Settlers' Council
wg-contractor-colony-council-desc = The colonists' own council, posting what the settlement needs for its own people.
wg-contractor-colony-council-employer = Grifty's settlers (Frontier citizens only)

wg-contract-colony-seed-drive = Seed drive for the colony farms
wg-contract-colony-seed-drive-brief = The farm decks need variety before the next planting: {$goods}. Pack the manifest crate and close it at Grifty's. For Frontier citizens only.
wg-contract-colony-rations = Water and rations for new arrivals
wg-contract-colony-rations-brief = A new group of settlers arrives this shift and the stores are thin. Bring {$goods} in the manifest crate and close it at Grifty's. For Frontier citizens only.
wg-contract-colony-medical = Colony clinic stock
wg-contract-colony-medical-brief = The colony clinic is short of {$goods}. Pack the manifest crate and close it at Grifty's. For Frontier citizens only.
wg-contract-colony-greenhouse = Greenhouse build
wg-contract-colony-greenhouse-brief = The council is raising a new greenhouse and needs {$goods}. Pack the manifest crate and close it at Grifty's. For Frontier citizens only.
wg-contract-colony-prefabs = Prefab housing from Frontier Outpost
wg-contract-colony-prefabs-brief = {$count} crates of prefab housing are waiting at {$origin} for the colony. Haul them {$km} km to Grifty's; they need a hold. For Frontier citizens only.
wg-contract-colony-letters = Letters home
wg-contract-colony-letters-brief = The settlers have letters for {$count} stations around the sector. Each one is addressed to its own station: walk each one aboard where it belongs. About {$km} km all told. For Frontier citizens only.
wg-contract-colony-settler-escort = Settler shuttle escort to {$destination}
wg-contract-colony-settler-escort-brief = A shuttle of settlers is leaving for {$destination}, {$km} km away, and a raider has been seen on the lane. Meet {$target} near the colony and see it there. For Frontier citizens only.
wg-contract-colony-carp-nests = Clear the colony's approaches
wg-contract-colony-carp-nests-brief = Carp keep coming at the colony's shuttles from a wreck about {$km} km out. Destroy every nest aboard it. For Frontier citizens only.
wg-contract-colony-raiders = Raiders off the colony
wg-contract-colony-raiders-brief = Two Reaver raiders are picking off colony traffic about {$km} km from Grifty's. The council has pooled what it can to see them gone. For Frontier citizens only.
wg-contract-colony-scrap-tow = Scrap hull for the recyclers
wg-contract-colony-scrap-tow-brief = The colony's recyclers want a hull to break down. Tow the derelict about {$km} km from Grifty's back to the colony. Towing takes a rope coil and a tether installer; bring both to take the job. For Frontier citizens only.
wg-contract-colony-habitat-survey = Survey a new habitat site
wg-contract-colony-habitat-survey-brief = The council is choosing where to anchor the next habitat module. Fly within range of {$count} candidate points out from the colony and the readings log themselves. For Frontier citizens only.
wg-contract-colony-beacon = Colony beacon repair
wg-contract-colony-beacon-brief = The beacon that guides settler shuttles home has failed on a derelict about {$km} km out. Weld it whole and fit a power cell. For Frontier citizens only.

## Horizon field research: the Geode Lab's board.

wg-contractor-asf-research = Horizon Field Research Office
wg-contractor-asf-research-desc = The Geode Lab's researchers paying for anything worth studying.
wg-contractor-asf-research-employer = the Innovative Horizon of Progress (Horizon members only)

wg-contract-asf-anomaly-survey = Field anomaly survey
wg-contract-asf-anomaly-survey-brief = The Geode Lab's sensors flagged {$count ->
        [one] an anomaly
       *[other] {$count} anomalies
    } aboard a derelict about {$km} km out. Scan {$count ->
        [one] it
       *[other] every one
    } with an anomaly scanner before {$count ->
        [one] it collapses
       *[other] any of them collapse
    }. For Horizon members only.
wg-contract-asf-gravimetry = Gravimetric readings
wg-contract-asf-gravimetry-brief = The Field Research Office is mapping the sector's gravity. Fly within range of {$count} points out from the Geode Lab and the readings log themselves. For Horizon members only.
wg-contract-asf-lenses = Lens stock for the labs
wg-contract-asf-lenses-brief = The Geode Lab's labs are grinding new laser optics and need {$goods}. Pack the manifest crate and close it aboard the Geode Lab. For Horizon members only.
wg-contract-asf-artifact = Live artifact for study
wg-contract-asf-artifact-brief = A derelict about {$km} km from the Geode Lab holds a live xenoarchaeology artifact. Recover it and bring it aboard the Geode Lab; every node you unlock on it first adds to the pay. For Horizon members only.
wg-contract-asf-infested-hulk = Infested hulk study
wg-contract-asf-infested-hulk-brief = A hulk about {$km} km out has gone over to flesh around {$count} anomalies. The researchers want every one scanned before one goes critical. Crew work, for Horizon members only.
wg-contract-asf-probe-data = Recover a lost probe's data
wg-contract-asf-probe-data-brief = An Horizon survey probe went silent aboard a derelict about {$km} km out. Stand by its terminal while its data is copied; the carp aboard will object. For Horizon members only.
wg-contract-asf-research-beacon = Research beacon repair
wg-contract-asf-research-beacon-brief = A research beacon on a derelict about {$km} km from the Geode Lab has gone dark. Weld it whole and fit a power cell. For Horizon members only.
wg-contract-asf-exotic-samples = Exotic ore samples
wg-contract-asf-exotic-samples-brief = The labs want {$goods} for materials research. Mine it, pack the manifest crate and close it aboard the Geode Lab. For Horizon members only.
wg-contract-asf-vessel-escort = Research vessel escort to {$destination}
wg-contract-asf-vessel-escort-brief = An Horizon research vessel is carrying samples to {$destination}, {$km} km away, and a raider is on the lane. Meet {$target} near the Geode Lab and see it there. For Horizon members only.
wg-contract-asf-cores = Anomaly cores for study
wg-contract-asf-cores-brief = The Field Research Office wants {$goods}, any kind, intact. Pack the manifest crate and close it aboard the Geode Lab. For Horizon members only.
wg-contract-asf-twin-survey = Twin derelict study
wg-contract-asf-twin-survey-brief = Two derelicts drifting side by side about {$km} km out share {$count} anomalies between them. Scan every one before any collapses. Crew work, for Horizon members only.
wg-contract-asf-field-station = Recover a lost field station
wg-contract-asf-field-station-brief = An Horizon field station was lost about {$km} km from the Geode Lab. Scan its {$count} anomalies, bring its data core to the Geode Lab and tow the hull home. Towing takes a rope coil and a tether installer; bring both to take the job. Crew work, for Horizon members only.
wg-contract-asf-xeno-study = Xeno nest study
wg-contract-asf-xeno-study-brief = A xeno nest has grown around {$count} anomalies about {$km} km out. The researchers want readings from every one, and the nest will not make that easy. Crew work for armed crews, Horizon members only.

## Batch 6: buoy runs and pickets.

wg-contract-cael-nav-buoys = Navigation buoys
wg-contract-cael-nav-buoys-brief = The port authority is re-marking the approach lanes. Collect {$count} relay buoys at the board and set each adrift at its marked point, up to {$km} km out from {$home}. Throw it out of an airlock or carry it out on a spacewalk; a buoy left aboard a ship doesn't count.
wg-contract-marshals-picket = Lane picket
wg-contract-marshals-picket-brief = Claim jumpers have been working a lane about {$km} km from {$home}. Sit on the marked point for six minutes, or drive off whoever comes for you.
wg-contract-marshals-hold-line = Hold the line
wg-contract-marshals-hold-line-brief = A Reaver raiding party is expected through a choke point about {$km} km from {$home}. Hold the marked point for eight minutes or destroy the raiders. Bring a crew of two or more.
wg-contract-mmc-claim-guard = Claim guard
wg-contract-mmc-claim-guard-brief = MMC surveyors staked a rich field about {$km} km from {$home}, and claim jumpers are circling. Hold the marked point for six minutes until the survey ship is done, or see the jumpers off.
wg-contract-sev-relay-chain = Relay chain
wg-contract-sev-relay-chain-brief = Edison's comms keep dropping out past the station's horizon. Collect {$count} relay buoys at the board and set each adrift at its marked point, up to {$km} km out. A buoy left aboard a ship doesn't count.
wg-contract-halcyon-sensor-line = Sensor line
wg-contract-halcyon-sensor-line-brief = NFSD traffic control wants more eyes on its approaches. Collect {$count} sensor buoys at the board and set each adrift at its marked point, up to {$km} km out from {$home}. A buoy left aboard a ship doesn't count.
wg-contract-lab-probe-line = Gravimetric probes
wg-contract-lab-probe-line-brief = The lab is mapping the gravity field around its anomalies. Collect {$count} gravimetric probes at the board and set each adrift at its marked point, up to {$km} km out. A probe left aboard a ship doesn't count.
wg-contract-camelot-picket = Freeport picket
wg-contract-camelot-picket-brief = The freeport's harbour watch wants a lane covered about {$km} km from {$home} while a convoy forms up. Hold the marked point for six minutes, or drive off whoever comes for you.
wg-contract-sb-comm-relays = Colony comm relays
wg-contract-sb-comm-relays-brief = Settlers out on the far claims can't reach Grifty's. Collect {$count} relay buoys at the board and set each adrift at its marked point, up to {$km} km out. A buoy left aboard a ship doesn't count.
wg-contract-colony-watch = Colony watch
wg-contract-colony-watch-brief = Raiders have been seen near the settlers' supply lane, about {$km} km from {$home}. Keep watch at the marked point for six minutes, or drive them off. For Frontier citizens only.
wg-contract-asf-probe-line = Probe line
wg-contract-asf-probe-line-brief = The Field Research Office is laying a gravimetric survey line. Collect {$count} probes at the board and set each adrift at its marked point, up to {$km} km out from {$home}. A probe left aboard a ship doesn't count. For Horizon members only.
wg-contract-tsf-faction-screen = Picket screen
wg-contract-tsf-faction-screen-brief = NFSD Requisitions needs a picket on a lane about {$km} km from the NFSD Outpost, and a Syndicate patrol is expected to test it. Hold the marked point for seven minutes, or destroy the patrol. NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins; the Syndicate Outpost will take it personally.
wg-contract-tsf-faction-sensor-net = Sensor net
wg-contract-tsf-faction-sensor-net-brief = NFSD Requisitions is seeding the Syndicate Outpost approaches with passive sensors. Collect {$count} sensor buoys at the board and set each adrift at its marked point, up to {$km} km out. A buoy left aboard a ship doesn't count. NFSD personnel and Frontier citizens only. Paid in credits and Frontier uplink coins.
wg-contract-pdv-faction-holdout = Holdout
wg-contract-pdv-faction-holdout-brief = The Quartermaster wants a lane held about {$km} km from the Syndicate Outpost while a run gets through, and a NFSD patrol will come looking. Hold the marked point for seven minutes, or destroy the patrol. Syndicate members only. Paid in credits and doubloons; the NFSD will remember it.
wg-contract-ussp-faction-screen = Freeport screen
wg-contract-ussp-faction-screen-brief = The Commissariat wants a lane screened about {$km} km from {$home} while a brigade convoy moves. Hold the marked point for seven minutes, or drive off whoever comes for you. For UAC members.

## Batch 6: rescues.

wg-contract-marshals-rescue = Survivor rescue
wg-contract-marshals-rescue-brief = A crippled hull about {$km} km from {$home} still has survivors aboard in stasis bags. Carry every one of them back to {$destination}; losing one fails the job. Carp have found the wreck first. Bring a crew of two or more.
wg-contract-colony-lost-settlers = Lost settlers
wg-contract-colony-lost-settlers-brief = A settler transport went dark about {$km} km out, and its passengers are in stasis bags aboard. Bring every one of them home to {$destination}. Bring a crew of two or more. For Frontier citizens only.

## Batch 7: planetside work and the outpost chain.

wg-contractor-colonial-development = Colonial Development Office
wg-contractor-colonial-development-desc = The freeport office that licenses new outposts on the sector's worlds and pays crews to raise them.
wg-contractor-colonial-development-employer = Frontier Outpost Colonial Development Office



## AnroxComputer's Special Projects's board.

wg-contractor-viper-group = AnroxComputer's Special Projects
wg-contractor-viper-group-desc = A mercenary company out of the Waypoint Station. Raids, prizes, relics and extractions, done to the letter and never traced back to the client.
wg-contractor-viper-group-employer = AnroxComputer's Special Projects, the Waypoint Station branch office

wg-contract-vg-convoy-raid = Convoy raid
wg-contract-vg-convoy-raid-brief = A client wants {$target} hit about {$km} km from {$home}. Nobody will say who; nobody will ask. Bring a crew of two or more. AnroxComputer's only.
wg-contract-vg-dynasty-raid = Syndicate raid
wg-contract-vg-dynasty-raid-brief = A client wants {$target} gone, about {$km} km from {$home}. Deniable, as always. Bring a crew of two or more. AnroxComputer's only.
wg-contract-vg-rival-cull = Rival cull
wg-contract-vg-rival-cull-brief = {$target} has been taking contracts that should have been ours. Remind them, about {$km} km from {$home}. AnroxComputer's only.
wg-contract-vg-fangs = Show your fangs
wg-contract-vg-fangs-brief = The command wants proof the our fangs are still sharp: {$target}, about {$km} km from {$home}. Bring a crew of three or more. AnroxComputer's only.
wg-contract-vg-protection = Protection money
wg-contract-vg-protection-brief = A trader paid for a quiet lane. Hold it about {$km} km from {$home} for six minutes, or drive off whoever tests it. AnroxComputer's only.
wg-contract-vg-prize-hull = Prize hull
wg-contract-vg-prize-hull-brief = A hull worth taking is drifting about {$km} km out. Clear what's aboard and tow it to {$destination} for the yards. AnroxComputer's only.
wg-contract-vg-relic-hunt = Relic hunt
wg-contract-vg-relic-hunt-brief = An old Syndicate hulk about {$km} km out still holds strongboxes the black market will pay for. Bring every one to {$destination}. AnroxComputer's only.
wg-contract-vg-data-heist = Data heist
wg-contract-vg-data-heist-brief = A client wants what's on a terminal aboard a derelict about {$km} km out. Stay by it while it downloads; the client wasn't the only one who knew. AnroxComputer's only.
wg-contract-vg-arms = Arms for the brotherhood
wg-contract-vg-arms-brief = The armoury is running low. Bring {$goods}, closed in the manifest crate aboard {$destination}. AnroxComputer's only.

## Faction board variety: buoy nets, planetside recoveries, tows and repairs.

wg-contract-tsf-faction-listening-posts = Listening posts
wg-contract-tsf-faction-listening-posts-brief = Requisitions wants listening buoys seeded round the NFSD Outpost's approaches. Take the buoys from the board and set each one adrift at its mark. NFSD and Frontier only. Paid in credits and Frontier uplink coins.
wg-contract-tsf-faction-scrap-tow = Hull clearance
wg-contract-tsf-faction-scrap-tow-brief = A drifting hull is fouling a patrol lane. Tow it in to {$destination}. Bring a rope coil and a tether installer. NFSD and Frontier only. Paid in credits and Frontier uplink coins.
wg-contract-ussp-faction-sensor-net = Sensor net
wg-contract-ussp-faction-sensor-net-brief = The Commissariat wants sensor buoys laid round the Waypoint Station's approaches. Take them from the board and set each one adrift at its mark. UAC members only.
wg-contract-ussp-faction-mail-run = Post round
wg-contract-ussp-faction-mail-run-brief = The Commissariat has letters for {$count} stations around the sector, each addressed to its own. Walk each one aboard where it belongs. About {$km} km all told. UAC members only.
wg-contract-pdv-faction-listening-posts = Ears on the lanes
wg-contract-pdv-faction-listening-posts-brief = The Quartermaster wants listening buoys seeded where the convoys run. Take them from the board and set each one adrift at its mark. Syndicate members only. Paid in credits and doubloons.
wg-contract-pdv-faction-scrap-tow = Scrap haul
wg-contract-pdv-faction-scrap-tow-brief = A drifting hull is worth more in the Syndicate Outpost yards than out there. Tow it in to {$destination}. Bring a rope coil and a tether installer. Syndicate members only. Paid in credits and doubloons.
wg-contract-pdv-faction-beacon = Dark beacon
wg-contract-pdv-faction-beacon-brief = A Syndicate nav beacon on a wreck has gone dark. Weld it whole and give it a power cell. Carp have moved in. Syndicate members only. Paid in credits and doubloons.
wg-contract-colony-sensor-buoys = Weather buoys
wg-contract-colony-sensor-buoys-brief = The council wants weather buoys set out to warn of storms on the shipping lanes. Take them from the board and set each one adrift at its mark. For Frontier citizens only.
wg-contract-colony-lane-watch = Lane watch
wg-contract-colony-lane-watch-brief = Raiders have been seen where the settler shuttles run. Hold the marked spot for a few minutes and see off anyone who comes. For Frontier citizens only.
wg-contract-colony-route-survey = Route survey
wg-contract-colony-route-survey-brief = The council is charting safer routes for its shuttles. Fly past each marked point to log it. For Frontier citizens only.
wg-contract-asf-field-sweep = Field sweep
wg-contract-asf-field-sweep-brief = The Geode Lab wants readings from points round its station. Fly past each mark to log it. Horizon members only.
wg-contract-asf-relay-repair = Relay repair
wg-contract-asf-relay-repair-brief = An Horizon relay beacon on a wreck has failed. Weld it whole and give it a power cell. Carp have moved in. Horizon members only.
wg-contract-vg-listening-posts = Quiet ears
wg-contract-vg-listening-posts-brief = A client wants to hear who passes where. Take the buoys from the board and set each one adrift at its mark. AnroxComputer's only.
wg-contract-vg-scrap-tow = Hull lift
wg-contract-vg-scrap-tow-brief = A drifting hull has an owner who won't miss it. Tow it in to {$destination}. Bring a rope coil and a tether installer. AnroxComputer's only.
