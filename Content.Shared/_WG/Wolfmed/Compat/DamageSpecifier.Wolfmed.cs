namespace Content.Shared.Damage;

public sealed partial class DamageSpecifier
{
    /// <summary>Onyx-compatible deep copy; Wolfgate only has a copy constructor.</summary>
    public DamageSpecifier Clone() => new(this);
}
