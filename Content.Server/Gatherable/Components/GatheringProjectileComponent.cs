namespace Content.Server.Gatherable.Components;

/// <summary>
/// Destroys a gatherable entity when colliding with it.
/// </summary>
[RegisterComponent]
public sealed partial class GatheringProjectileComponent : Component
{
    /// <summary>
    /// How many more times we can gather.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite), DataField("amount")]
    public int Amount = 1;

    /// <summary>
    /// Horizon: if true, this projectile never ruins the ore, even if it matches the vein's GatherDestructionWhitelist.
    /// </summary>
    [DataField]
    public bool PreserveOre;
}
