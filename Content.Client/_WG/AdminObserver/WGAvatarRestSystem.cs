using Content.Shared._WG.AdminObserver;
using Robust.Client.Player;
using Robust.Shared.Player;

namespace Content.Client._WG.AdminObserver;

/// <summary>The rest key, pressed in a manifested avatar that has a rest pose, asks the server to lie it down or get it up.</summary>
public sealed partial class WGAvatarRestSystem : SharedWGAvatarRestSystem
{
    [Dependency] private IPlayerManager _player = default!;

    public override void Initialize()
    {
        base.Initialize();

        // WG-PORT(Standing): the lie-down key belongs to Wolfgate's laying-down system, which this game doesn't have.
    }

    /// <summary>Whether the local player's avatar took the rest key. Anyone else's press goes on to the laying-down system.</summary>
    public bool TryToggleLocal()
    {
        if (_player.LocalEntity is not { } local
            || !TryComp<WGManifestedComponent>(local, out var manifested)
            || !TryGetRest(manifested, out _))
        {
            return false;
        }

        RaiseNetworkEvent(new WGAvatarToggleRestEvent());
        return true;
    }
}
