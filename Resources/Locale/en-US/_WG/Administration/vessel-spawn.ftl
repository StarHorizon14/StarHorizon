## Vessel spawn page, in Shipmaster
wg-vessel-spawn-search = Search by name, ID or class...
wg-vessel-spawn-size-label = Size:{" "}
wg-vessel-spawn-category-label = Category:{" "}
wg-vessel-spawn-owner-label = Owner:{" "}
wg-vessel-spawn-owner-none = None
wg-vessel-spawn-name-placeholder = Ship name (optional)
wg-vessel-spawn-none = None
wg-vessel-spawn-button = Spawn
wg-vessel-spawn-count = Showing {$shown} of {$total} vessels
wg-vessel-spawn-none-selected = No vessel selected
wg-vessel-spawn-tooltip-none = Select a vessel to spawn it.
wg-vessel-spawn-tooltip-denied = You do not have permission to spawn vessels.

wg-vessel-spawn-detail-id = ID
wg-vessel-spawn-detail-category = Category
wg-vessel-spawn-detail-classes = Classes
wg-vessel-spawn-detail-size = Size
wg-vessel-spawn-detail-engines = Engines
wg-vessel-spawn-detail-price = Price
wg-vessel-spawn-detail-grid = Grid
wg-vessel-spawn-grid-value = {$width} x {$height} ({$count} tiles)

# Category filter and grouped-list headers
wg-vessel-spawn-category-all = All
wg-vessel-spawn-category-Salvage = Salvage
wg-vessel-spawn-category-Science = Science
wg-vessel-spawn-category-CargoEngineering = Cargo & Engineering
wg-vessel-spawn-category-Medical = Medical
wg-vessel-spawn-category-Civilian = Civilian & Service
wg-vessel-spawn-category-Expedition = Expedition
wg-vessel-spawn-category-Escort = Pursuit & Escort
wg-vessel-spawn-category-Security = Security
wg-vessel-spawn-category-Military = Military
wg-vessel-spawn-category-Antagonist = Antagonist
wg-vessel-spawn-category-Other = Other
wg-vessel-spawn-category-AdminOnly = Admin only


## spawnvessel command
cmd-spawnvessel-desc = Spawns a vessel prototype's grid at your current position with its late-join job slots, optionally registering it to a player (their account, and the ID card they carry as its deed) and naming it.
cmd-spawnvessel-help = Usage: {$command} <vessel ID> [owner username, or - for none] [ship name] [preset:<name>, a commanded ship's preset to apply]
cmd-spawnvessel-hint = <vessel ID>
cmd-spawnvessel-owner-hint = [owner username, or - for none]
cmd-spawnvessel-name-hint = [ship name]
cmd-spawnvessel-name-too-long = Ship names can be at most {$max} characters.
cmd-spawnvessel-invalid-args = Expected one or two arguments.
cmd-spawnvessel-no-entity = You need an entity in the world to spawn a vessel at.
cmd-spawnvessel-no-map = You are not on a map.
cmd-spawnvessel-unknown-vessel = No vessel prototype with ID "{$id}".
cmd-spawnvessel-failed = Failed to spawn vessel "{$id}". Check the server log.
cmd-spawnvessel-success = Spawned {$name} (entity {$uid}).
cmd-spawnvessel-owner-not-found = No connected player named "{$name}".
cmd-spawnvessel-owner-no-entity = {$name} has no body to hold an ID card.
cmd-spawnvessel-owner-ghost = {$name} is a ghost, and a ghost's ID card doesn't last.
cmd-spawnvessel-owner-no-id = {$name} has no ID card on them.
cmd-spawnvessel-owner-has-deed = {$name}'s ID card already holds a ship deed.
cmd-spawnvessel-owner-assigned = Deed assigned to {$name}, and the ship registered to their account.
cmd-spawnvessel-owner-registered = Registered to {$name}'s account, with no deed card: {$reason} Its access follows them into any body.
cmd-spawnvessel-owner-failed = Could not assign the deed to {$name}.

# StarHorizon: ключи, на которые ссылается код, но которых не было в локализации
cmd-renamevessel-failed = The vessel was spawned, but it could not be renamed.
