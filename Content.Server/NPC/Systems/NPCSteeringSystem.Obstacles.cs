using Content.Server.Destructible;
using Content.Server.NPC.Components;
using Content.Server.NPC.Pathfinding;
using Content.Shared.Climbing;
using Content.Shared.CombatMode;
using Content.Shared.DoAfter;
using Content.Shared.Doors.Components;
using Content.Shared.Mobs.Components;
using Content.Shared.NPC;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Utility;
using ClimbableComponent = Content.Shared.Climbing.Components.ClimbableComponent;
using ClimbingComponent = Content.Shared.Climbing.Components.ClimbingComponent;

namespace Content.Server.NPC.Systems;

public sealed partial class NPCSteeringSystem
{
    // Horizon: reused under the _obstacles lock.
    private readonly HashSet<EntityUid> _obstacleLookup = new();
    private EntityQuery<MobStateComponent> _mobStateQuery;

    /*
     * For any custom path handlers, e.g. destroying walls, opening airlocks, etc.
     * Putting it onto steering seemed easier than trying to make a custom compound task for it.
     * I also considered task interrupts although the problem is handling stuff like pathfinding overlaps
     * Ideally we could do interrupts but that's TODO.
     */

    /*
     * TODO:
     * - Add path cap
     * - Circle cast BFS in LOS to determine targets.
     * - Store last known coordinates of X targets.
     * - Require line of sight for melee
     * - Add new behavior where they move to melee target's last known position (diffing theirs and current)
     *  then do the thing like from dishonored where it gets passed to a search system that opens random stuff.
     *
     * Also need to make sure it picks nearest obstacle path so it starts smashing in front of it.
     */


    private SteeringObstacleStatus TryHandleFlags(EntityUid uid, NPCSteeringComponent component, PathPoly poly)
    {
        DebugTools.Assert(!poly.Data.IsFreeSpace);

        // WOLFGATE(NpcCrew): crew shove a loose crate off their path
        if (TryShoveCrewObstacle(uid, component, poly) is { } shove)
            return shove;
        // TODO: Store PathFlags on the steering comp
        // and be able to re-check it.

        var layer = 0;
        var mask = 0;

        if (TryComp<FixturesComponent>(uid, out var manager))
        {
            (layer, mask) = _physics.GetHardCollision(uid, manager);
        }
        else
        {
            return SteeringObstacleStatus.Failed;
        }

        // TODO: Should cache the fact we're doing this somewhere.
        // See https://github.com/space-wizards/space-station-14/issues/11475
        if ((poly.Data.CollisionLayer & mask) != 0x0 ||
            (poly.Data.CollisionMask & layer) != 0x0)
        {
            var id = component.DoAfterId;

            // Still doing what we were doing before.
            var doAfterStatus = _doAfter.GetStatus(id);

            switch (doAfterStatus)
            {
                case DoAfterStatus.Running:
                    return SteeringObstacleStatus.Continuing;
                case DoAfterStatus.Cancelled:
                    return SteeringObstacleStatus.Failed;
            }

            var obstacleEnts = new List<EntityUid>();

            GetObstacleEntities(uid, poly, mask, layer, obstacleEnts);
            var isDoor = (poly.Data.Flags & PathfindingBreadcrumbFlag.Door) != 0x0;
            var isAccessRequired = (poly.Data.Flags & PathfindingBreadcrumbFlag.Access) != 0x0;
            var isClimbable = (poly.Data.Flags & PathfindingBreadcrumbFlag.Climb) != 0x0;

            // WOLFGATE(NpcCrew) START: open authorized doors through normal interaction before considering prying.
            if (isDoor && TryOpenCrewAccessDoor(uid, component, obstacleEnts))
                return SteeringObstacleStatus.Continuing;
            // WOLFGATE END

            // Just walk into it stupid
            if (isDoor && !isAccessRequired)
            {
                var doorQuery = GetEntityQuery<DoorComponent>();

                // ... At least if it's not a bump open.
                foreach (var ent in obstacleEnts)
                {
                    if (!doorQuery.TryGetComponent(ent, out var door))
                        continue;

                    if (!door.BumpOpen && (component.Flags & PathFlags.Interact) != 0x0)
                    {
                        if (door.State != DoorState.Opening)
                        {
                            _interaction.InteractionActivate(uid, ent);
                            return SteeringObstacleStatus.Continuing;
                        }
                    }
                }

                // If we get to here then didn't succeed for reasons.
            }

            if ((component.Flags & PathFlags.Prying) != 0x0 && isDoor)
            {
                var doorQuery = GetEntityQuery<DoorComponent>();

                // Get the relevant obstacle
                foreach (var ent in obstacleEnts)
                {
                    if (doorQuery.TryGetComponent(ent, out var door) && door.State != DoorState.Open)
                    {
                        // TODO: Use the verb.

                        // WOLFGATE(NpcPry) START: give up on a door that keeps failing instead of retrying every tick
                        if (door.State != DoorState.Opening)
                        {
                            if (!TryNotePryAttempt(uid, ent))
                                return SteeringObstacleStatus.Failed;

                            _pryingSystem.TryPry(ent, uid, out id, uid);
                        }
                        // WOLFGATE END

                        component.DoAfterId = id;
                        return SteeringObstacleStatus.Continuing;
                    }
                }

                if (obstacleEnts.Count == 0)
                    return SteeringObstacleStatus.Completed;
            }
            // Try climbing obstacles
            else if ((component.Flags & PathFlags.Climbing) != 0x0 && isClimbable)
            {
                if (TryComp<ClimbingComponent>(uid, out var climbing))
                {
                    if (climbing.IsClimbing)
                    {
                        return SteeringObstacleStatus.Completed;
                    }
                    else if (climbing.NextTransition != null)
                    {
                        return SteeringObstacleStatus.Continuing;
                    }

                    var climbableQuery = GetEntityQuery<ClimbableComponent>();

                    // Get the relevant obstacle
                    foreach (var ent in obstacleEnts)
                    {
                        if (climbableQuery.TryGetComponent(ent, out var table) &&
                            _climb.CanVault(table, uid, uid, out _) &&
                            _climb.TryClimb(uid, uid, ent, out id, table, climbing))
                        {
                            component.DoAfterId = id;
                            return SteeringObstacleStatus.Continuing;
                        }
                    }
                }

                if (obstacleEnts.Count == 0)
                    return SteeringObstacleStatus.Completed;
            }
            // Try smashing obstacles.
            else if ((component.Flags & PathFlags.Smashing) != 0x0)
            {
                // Horizon-Start: obstacle is already gone (destroyed or pushed away) so just keep walking.
                if (obstacleEnts.Count == 0)
                    return SteeringObstacleStatus.Completed;

                if (!_melee.TryGetWeapon(uid, out _, out var meleeWeapon) ||
                    !TryComp<CombatModeComponent>(uid, out var combatMode))
                {
                    return SteeringObstacleStatus.Failed;
                }

                // Weapon is still on cooldown between swings: keep smashing instead of giving up on the path.
                if (meleeWeapon.NextAttack > _timing.CurTime)
                    return SteeringObstacleStatus.Continuing;
                // Horizon-End

                _combat.SetInCombatMode(uid, true, combatMode);
                var destructibleQuery = GetEntityQuery<DestructibleComponent>();

                // TODO: This is a hack around grilles and windows.
                // Horizon-Start
                System.Random.Shared.Shuffle(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(obstacleEnts));
                // Horizon-End
                var attackResult = false;

                foreach (var ent in obstacleEnts)
                {
                    // TODO: Validate we can damage it
                    if (destructibleQuery.HasComponent(ent))
                    {
                        attackResult = _melee.AttemptLightAttack(uid, uid, meleeWeapon, ent);
                        break;
                    }
                }

                _combat.SetInCombatMode(uid, false, combatMode);

                // Blocked or the likes?
                if (!attackResult)
                    return SteeringObstacleStatus.Failed;

                return SteeringObstacleStatus.Continuing;
            }

            return SteeringObstacleStatus.Failed;
        }

        return SteeringObstacleStatus.Completed;
    }

    private void GetObstacleEntities(EntityUid uid, PathPoly poly, int mask, int layer, List<EntityUid> ents)
    {
        // TODO: Can probably re-use this from pathfinding or something
        if (!TryComp<MapGridComponent>(poly.GraphUid, out var grid))
        {
            return;
        }

        foreach (var ent in _mapSystem.GetLocalAnchoredEntities(poly.GraphUid, grid, poly.Box))
        {
            if (!IsObstacle(ent, mask, layer))
                continue;

            ents.Add(ent);
        }

        // Horizon-Start: the pathfinder also marks polys blocked by dynamic (unanchored) bodies such as
        // lockers and crates, so look those up too. Otherwise NPCs walk up to a closet and just stand there,
        // letting players barricade themselves completely safely.
        _obstacleLookup.Clear();
        _lookup.GetLocalEntitiesIntersecting(poly.GraphUid, poly.Box, _obstacleLookup, LookupFlags.Dynamic);

        foreach (var ent in _obstacleLookup)
        {
            if (ent == uid ||
                ents.Contains(ent) ||
                _mobStateQuery.HasComponent(ent) ||
                Transform(ent).ParentUid != poly.GraphUid ||
                !IsObstacle(ent, mask, layer))
            {
                continue;
            }

            ents.Add(ent);
        }
        // Horizon-End
    }

    private bool IsObstacle(EntityUid ent, int mask, int layer)
    {
        return _physicsQuery.TryGetComponent(ent, out var body) &&
               body.Hard &&
               body.CanCollide &&
               ((body.CollisionMask & layer) != 0x0 || (body.CollisionLayer & mask) != 0x0);
    }

    private enum SteeringObstacleStatus : byte
    {
        Completed,
        Failed,
        Continuing
    }
}
