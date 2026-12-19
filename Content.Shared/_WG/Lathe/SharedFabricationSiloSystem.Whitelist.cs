using System.Linq;
using Content.Shared.Prototypes;
using Content.Shared.Tag;
using Content.Shared.Whitelist;
using Robust.Shared.Prototypes;

namespace Content.Shared._WG.Lathe;

/// <summary>
/// Derives what the silos accept from the part lists of every machine that can link to them.
/// </summary>
public abstract partial class SharedFabricationSiloSystem
{
    [Dependency] private IComponentFactory _factory = default!;
    [Dependency] private IPrototypeManager _prototype = default!;
    [Dependency] private TagSystem _tag = default!;

    private readonly HashSet<EntProtoId> _acceptedParts = new();

    /// <summary>
    /// Parts a parts silo accepts.
    /// </summary>
    public IReadOnlySet<EntProtoId> AcceptedParts => _acceptedParts;

    private void InitializeWhitelist()
    {
        SubscribeLocalEvent<PrototypesReloadedEventArgs>(OnPrototypesReloaded);
        BuildWhitelist();
    }

    /// <summary>
    /// Whether a linkable machine takes this part.
    /// </summary>
    public bool IsAcceptedPart(EntProtoId prototype)
    {
        return _acceptedParts.Contains(prototype);
    }

    /// <summary>
    /// Whether an item is a part a parts silo accepts, or a stack of one.
    /// </summary>
    public bool IsAcceptedPart(EntityUid item)
    {
        if (MetaData(item).EntityPrototype?.ID is not { } id)
            return false;

        return _acceptedParts.Contains(id) || _acceptedParts.Any(part => IsRecipePart(item, part));
    }

    private void OnPrototypesReloaded(PrototypesReloadedEventArgs args)
    {
        if (args.WasModified<EntityPrototype>())
            BuildWhitelist();
    }

    /// <summary>Collects every prototype a silo-linkable machine lists as a part of its own.</summary>
    private void BuildWhitelist()
    {
        _acceptedParts.Clear();

        var partWhitelists = new List<EntityWhitelist>();
        foreach (var proto in _prototype.EnumeratePrototypes<EntityPrototype>())
        {
            if (!proto.Abstract &&
                proto.TryComp<FabricationSiloClientComponent>(out var client, _factory) &&
                client.Parts != null)
                partWhitelists.Add(client.Parts);
        }

        foreach (var proto in _prototype.EnumeratePrototypes<EntityPrototype>())
        {
            if (!proto.Abstract && partWhitelists.Any(whitelist => PassesWhitelist(proto, whitelist)))
                _acceptedParts.Add(proto.ID);
        }
    }

    /// <summary>
    /// Checks a prototype's components and tags against a whitelist; other criteria count as a pass.
    /// </summary>
    private bool PassesWhitelist(EntityPrototype proto, EntityWhitelist whitelist)
    {
        var checks = new List<bool>();
        if (whitelist.Components != null)
        {
            foreach (var name in whitelist.Components)
            {
                checks.Add(proto.Components.ContainsKey(name));
            }
        }

        if (whitelist.Tags != null)
        {
            proto.TryComp<TagComponent>(out var tags, _factory);
            foreach (var tag in whitelist.Tags)
            {
                checks.Add(tags != null && _tag.HasTag(tags, tag));
            }
        }

        if (checks.Count == 0)
            return true;

        return whitelist.RequireAll ? checks.All(pass => pass) : checks.Any(pass => pass);
    }
}
