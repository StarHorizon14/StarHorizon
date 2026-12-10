using System.Numerics;
using Content.Shared.Roles;
using Content.Shared.StatusIcon;
using Robust.Client.GameObjects;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._WG.Companies;

/// <summary>The job icon used on company member and rank rows. Wolfgate keeps it in its crew setup rows.</summary>
public static class WGJobIcon
{
    /// <summary>The job's status icon, or the company rank's own icon once the client has it.</summary>
    public static TextureRect Create(string? job, int rankId = 0)
    {
        var icon = rankId != 0 ? new RankedJobIcon(rankId) : new TextureRect();
        icon.SetSize = new Vector2(24);
        icon.Stretch = TextureRect.StretchMode.Scale;
        icon.VerticalAlignment = Control.VAlignment.Center;
        icon.MouseFilter = Control.MouseFilterMode.Ignore;
        var prototypes = IoCManager.Resolve<IPrototypeManager>();
        if (prototypes.TryIndex<JobPrototype>(job ?? "Contractor", out var prototype) && prototypes.TryIndex(prototype.Icon, out var status))
            icon.Texture = IoCManager.Resolve<IEntityManager>().System<SpriteSystem>().Frame0(status.Icon);
        return icon;
    }

    private sealed class RankedJobIcon(int rankId) : TextureRect
    {
        private bool _waiting = true;

        protected override void FrameUpdate(FrameEventArgs args)
        {
            base.FrameUpdate(args);
            if (!_waiting || WGCompanyRankIcons.Get(rankId) is not { } rank)
                return;
            Texture = rank;
            _waiting = false;
        }
    }
}
