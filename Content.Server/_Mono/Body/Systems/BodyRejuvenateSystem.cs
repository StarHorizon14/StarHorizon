using System.Linq;
using Content.Server._WG.BodyRig; // WOLFGATE(BodyRig)
using Content.Shared.Body.Components;
using Content.Shared.Body.Organ;
using Content.Shared.Body.Part;
using Content.Shared.Body.Prototypes;
using Content.Shared.Body.Systems;
using Content.Shared.Rejuvenate;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Server._Mono.Body.Systems;

/// <summary>
/// System that handles restoring missing body parts and organs during rejuvenation.
/// StarHorizon: loose parts lying around are left where they are, as whose they were can only be guessed.
/// </summary>
public sealed partial class BodyRejuvenateSystem : EntitySystem
{
    [Dependency] private SharedBodySystem _bodySystem = default!;
    [Dependency] private IPrototypeManager _prototypeManager = default!;
    [Dependency] private SharedContainerSystem _containerSystem = default!;
    [Dependency] private BodyRigSystem _bodyRig = default!; // WOLFGATE(BodyRig)

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<BodyComponent, RejuvenateEvent>(OnRejuvenate);
    }

    private void OnRejuvenate(Entity<BodyComponent> entity, ref RejuvenateEvent args)
    {
        // Validate entity
        if (!entity.Owner.Valid || TerminatingOrDeleted(entity.Owner))
            return;

        // Only restore if we have a prototype to work from
        if (entity.Comp.Prototype == null)
            return;

        if (!_prototypeManager.TryIndex(entity.Comp.Prototype.Value, out BodyPrototype? prototype))
            return;

        RestoreMissingBodyParts(entity, prototype);

        // Ensure the entity is properly revived after restoration
        EnsureProperMobState(entity);
    }

    /// <summary>
    /// Ensures the entity has proper mob state after body restoration.
    /// This fixes issues where players remain stuck dying after head restoration.
    /// </summary>
    private void EnsureProperMobState(Entity<BodyComponent> bodyEntity)
    {
        // The rejuvenate event should have already handled damage and mob state,
        // but we need to make sure the body is properly recognized as complete

        // Force a body update to recalculate mob state based on new parts
        var rootPart = _bodySystem.GetRootPartOrNull(bodyEntity, bodyEntity.Comp);
        if (rootPart != null)
        {
            // Trigger a recursive body update to ensure all new parts are properly registered
            var updateEvent = new BodyPartAddedEvent("rejuvenate_update", rootPart.Value);
            RaiseLocalEvent(bodyEntity, ref updateEvent);
        }
    }

    /// <summary>
    /// Restores any missing body parts and organs based on the original body prototype.
    /// </summary>
    private void RestoreMissingBodyParts(Entity<BodyComponent> bodyEntity, BodyPrototype prototype)
    {
        // Get the root part
        var rootPart = _bodySystem.GetRootPartOrNull(bodyEntity, bodyEntity.Comp);
        if (rootPart == null)
            return;

        // Use BFS to traverse the prototype structure and restore missing parts
        var frontier = new Queue<string>();
        frontier.Enqueue(prototype.Root);

        // Track which slots we've processed
        var processedSlots = new HashSet<string>();
        processedSlots.Add(prototype.Root);

        // Map prototype slots to actual entities
        var slotToEntity = new Dictionary<string, EntityUid>();
        slotToEntity[prototype.Root] = rootPart.Value.Entity;

        while (frontier.TryDequeue(out var currentSlotId))
        {
            var currentSlot = prototype.Slots[currentSlotId];
            var currentEntity = slotToEntity[currentSlotId];

            // Process each connection from this slot
            foreach (var connectionSlotId in currentSlot.Connections)
            {
                if (processedSlots.Contains(connectionSlotId))
                    continue;

                processedSlots.Add(connectionSlotId);
                var connectionSlot = prototype.Slots[connectionSlotId];

                // Validate current entity before proceeding
                if (!currentEntity.Valid || TerminatingOrDeleted(currentEntity))
                    continue;

                // Check if this part already exists
                var existingPart = FindExistingPart(currentEntity, connectionSlotId);

                if (existingPart != null && existingPart.Value.Valid)
                {
                    // Part exists, add it to our mapping and continue
                    slotToEntity[connectionSlotId] = existingPart.Value;
                    frontier.Enqueue(connectionSlotId);

                    // Restore missing organs on this existing part
                    RestoreMissingOrgans(existingPart.Value, connectionSlot.Organs);
                }
                else if (connectionSlot.Part is { } missing && _bodyRig.Restores(bodyEntity, missing)) // WOLFGATE(BodyRig): a custom body fits its own limbs
                {
                    // Part is missing, spawn and attach it
                    var newPart = SpawnAndAttachPart(currentEntity, connectionSlotId, connectionSlot.Part);
                    if (newPart != null && newPart.Value.Valid)
                    {
                        slotToEntity[connectionSlotId] = newPart.Value;
                        frontier.Enqueue(connectionSlotId);

                        // Add organs to the newly created part
                        RestoreMissingOrgans(newPart.Value, connectionSlot.Organs);
                    }
                }
            }
        }

        // Restore missing organs on the root part
        var rootSlot = prototype.Slots[prototype.Root];
        RestoreMissingOrgans(rootPart.Value.Entity, rootSlot.Organs);
    }

    /// <summary>
    /// Finds an existing body part in the specified slot.
    /// </summary>
    private EntityUid? FindExistingPart(EntityUid parentEntity, string slotId)
    {
        if (!TryComp<BodyPartComponent>(parentEntity, out var parentPart))
            return null;

        var containerId = SharedBodySystem.GetPartSlotContainerId(slotId);
        if (!_containerSystem.TryGetContainer(parentEntity, containerId, out var container))
            return null;

        return container.ContainedEntities.FirstOrDefault();
    }

    /// <summary>
    /// Spawns and attaches a new body part to the specified parent.
    /// </summary>
    private EntityUid? SpawnAndAttachPart(EntityUid parentEntity, string slotId, string partPrototype)
    {
        // Validate parent entity
        if (!parentEntity.Valid || TerminatingOrDeleted(parentEntity))
            return null;

        if (!TryComp<TransformComponent>(parentEntity, out var parentTransform))
            return null;

        // Spawn the new part
        var newPart = Spawn(partPrototype, parentTransform.Coordinates);

        if (!TryComp<BodyPartComponent>(newPart, out var partComponent))
        {
            QueueDel(newPart);
            return null;
        }

        // Try to attach it
        if (_bodySystem.TryCreatePartSlotAndAttach(parentEntity, slotId, newPart, partComponent.PartType))
        {
            return newPart;
        }
        else
        {
            QueueDel(newPart);
            return null;
        }
    }

    /// <summary>
    /// Restores any missing organs on the specified body part.
    /// </summary>
    private void RestoreMissingOrgans(EntityUid partEntity, Dictionary<string, string> requiredOrgans)
    {
        // Validate part entity
        if (!partEntity.Valid || TerminatingOrDeleted(partEntity))
            return;

        if (!TryComp<BodyPartComponent>(partEntity, out var partComponent))
            return;

        if (!TryComp<TransformComponent>(partEntity, out var partTransform))
            return;

        foreach (var (organSlotId, organPrototype) in requiredOrgans)
        {
            // WG-PORT(Wolfmed): a slot a body leaves empty on purpose (a cavity, say) has no organ to restore
            if (string.IsNullOrEmpty(organPrototype) || organPrototype == "null") // "null" as in SharedBodySystem.SetupOrgans
                continue;

            // Check if organ already exists
            var containerId = SharedBodySystem.GetOrganContainerId(organSlotId);
            if (_containerSystem.TryGetContainer(partEntity, containerId, out var container)
                && container.ContainedEntities.Any())
            {
                continue; // Organ already exists
            }

            // Create the organ slot if it doesn't exist
            _bodySystem.TryCreateOrganSlot(partEntity, organSlotId, out var slot, partComponent);

            // Spawn and attach the missing organ
            var newOrgan = Spawn(organPrototype, partTransform.Coordinates);
            if (TryComp<OrganComponent>(newOrgan, out var organComponent))
            {
                if (!_bodySystem.InsertOrgan(partEntity, newOrgan, organSlotId, partComponent, organComponent))
                {
                    // If insertion failed, clean up the spawned organ
                    QueueDel(newOrgan);
                }
            }
            else
            {
                QueueDel(newOrgan);
            }
        }
    }
}
