using Content.Shared.Silicons.Borgs;
using Robust.Shared.Prototypes;

namespace Content.Shared._Horizon.Silicon;

/// <summary>
/// Additional skins for a borg type, offered after the ones listed in <see cref="BorgTypePrototype.Skins"/>.
/// </summary>
[Prototype]
public sealed partial class BorgSkinsPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>
    /// The borg type these skins are available to.
    /// </summary>
    [DataField(required: true)]
    public ProtoId<BorgTypePrototype> BorgType;

    [DataField(required: true)]
    public List<BorgSkin> Skins = new();
}
