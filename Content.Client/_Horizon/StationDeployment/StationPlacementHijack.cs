using Robust.Client.GameObjects;
using Robust.Client.Placement;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Client._Horizon.StationDeployment;

/// <summary>
/// Turns the engine's placement mode into a hologram: clicks never place anything, they only pin the
/// hologram (or pick equipment to move) until the player confirms it in the placement window.
/// </summary>
public sealed class StationPlacementHijack : PlacementHijack
{
    private readonly EntityPrototype _prototype;

    public readonly EntityUid Grid;

    /// <summary>
    /// True while picking which installed equipment to move.
    /// </summary>
    public readonly bool Selecting;

    /// <summary>
    /// The equipment being moved, which doesn't block its own new position.
    /// </summary>
    public readonly EntityUid? Moving;

    /// <summary>
    /// Where the hologram is pinned, awaiting confirmation.
    /// </summary>
    public EntityCoordinates? Pinned;

    public Action<EntityCoordinates>? OnSelect;

    public EntProtoId Prototype => _prototype.ID;

    public override bool CanRotate { get; }

    public StationPlacementHijack(EntityPrototype prototype, EntityUid grid, bool canRotate, bool selecting, EntityUid? moving)
    {
        _prototype = prototype;
        Grid = grid;
        CanRotate = canRotate;
        Selecting = selecting;
        Moving = moving;
    }

    /// <summary>
    /// Whether this is still the placement the manager is running (right click cancels it).
    /// </summary>
    public bool IsRunning => Manager != null && Manager.IsActive && Manager.Hijack == this;

    public override bool HijackPlacementRequest(EntityCoordinates coordinates)
    {
        // While pinned the mode reports the pinned position, so take the real cursor from the mode.
        var cursor = Manager.CurrentMode is AlignStationUpgrade mode ? mode.Cursor : coordinates;

        if (Selecting)
            OnSelect?.Invoke(cursor);
        else
            Pinned = cursor;

        return true;
    }

    public override bool HijackDeletion(EntityUid entity)
    {
        return true;
    }

    public override void StartHijack(PlacementManager manager)
    {
        base.StartHijack(manager);

        manager.CurrentPrototype = _prototype;
        if (!CanRotate)
            manager.Direction = Direction.South;

        // Copy the sprite of a throwaway dummy so layers and offsets look like the real thing.
        var entMan = IoCManager.Resolve<IEntityManager>();
        var dummy = entMan.SpawnEntity(_prototype.ID, MapCoordinates.Nullspace);
        if (entMan.TryGetComponent<SpriteComponent>(dummy, out var sprite))
            manager.PreparePlacementSprite((dummy, sprite));

        entMan.DeleteEntity(dummy);
    }
}
