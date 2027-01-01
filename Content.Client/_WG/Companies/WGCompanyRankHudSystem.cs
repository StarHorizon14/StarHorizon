using Content.Client.Overlays;
using Content.Shared._WG.Companies;
using Content.Shared.Access.Components;
using Content.Shared.Access.Systems;
using Content.Shared.PDA;
using Content.Shared.StatusIcon;
using Content.Shared.StatusIcon.Components;
using Robust.Client.Graphics;

namespace Content.Client._WG.Companies;

/// <summary>Swaps the HUD job icon for the company rank icon of the ID a body carries.</summary>
public sealed partial class WGCompanyRankHudSystem : EntitySystem
{
    [Dependency] private AccessReaderSystem _accessReader = default!;
    [Dependency] private WGCompanyClientSystem _companies = default!;

    private readonly Dictionary<(int Rank, JobIconPrototype Job), WGRankStatusIconData> _icons = new();

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WGCompanyRankHudComponent, GetStatusIconsEvent>(OnGetStatusIcons, after: new[] { typeof(ShowJobIconsSystem) });
    }

    private void OnGetStatusIcons(Entity<WGCompanyRankHudComponent> body, ref GetStatusIconsEvent args)
    {
        var index = args.StatusIcons.FindIndex(icon => icon is JobIconPrototype);
        if (index < 0 || RankIcon(body) is not { } rank || _companies.GetRankIconLatest(rank) is not { } texture)
            return;
        var job = (JobIconPrototype) args.StatusIcons[index];
        if (!_icons.TryGetValue((rank, job), out var icon) || icon.Texture != texture)
        {
            // Same placement and layer as the job icon it replaces, only the picture changes.
            icon = new WGRankStatusIconData(texture)
            {
                Icon = job.Icon, Priority = job.Priority, VisibleToGhosts = job.VisibleToGhosts,
                HideInContainer = job.HideInContainer, HideOnStealth = job.HideOnStealth, ShowTo = job.ShowTo,
                LocationPreference = job.LocationPreference, Layer = job.Layer, Offset = job.Offset, IsShaded = job.IsShaded,
            };
            _icons[(rank, job)] = icon;
        }
        args.StatusIcons[index] = icon;
    }

    /// <summary>The rank of the company ID the body wears, directly or in a PDA.</summary>
    private int? RankIcon(EntityUid body)
    {
        if (!_accessReader.FindAccessItemsInventory(body, out var items))
            return null;
        foreach (var item in items)
        {
            var card = HasComp<IdCardComponent>(item) ? item
                : TryComp<PdaComponent>(item, out var pda) && pda.ContainedId is { } contained ? contained : (EntityUid?) null;
            if (card == null)
                continue;
            return TryComp<WGCompanyRankIconComponent>(card, out var rank) ? rank.RankId : null;
        }
        return null;
    }
}

/// <summary>A status icon drawn from a texture the server sent, which has no resource path to point <see cref="StatusIconData.Icon"/> at.</summary>
public sealed partial class WGRankStatusIconData(Texture texture) : StatusIconData
{
    public readonly Texture Texture = texture;
}
