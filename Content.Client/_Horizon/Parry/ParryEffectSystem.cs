using Content.Client.Camera;
using Content.Shared._Horizon.Parry;
using Robust.Client.Graphics;
using Robust.Client.Player;

namespace Content.Client._Horizon.Parry;

/// <summary>
/// Клиентская часть парирования: заморозка кадра, вспышка и толчок камеры у того, кто парировал.
/// </summary>
public sealed class ParryEffectSystem : EntitySystem
{
    [Dependency] private readonly IOverlayManager _overlay = default!;
    [Dependency] private readonly IPlayerManager _player = default!;
    [Dependency] private readonly CameraRecoilSystem _recoil = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    private ParryFreezeOverlay _freeze = default!;

    public override void Initialize()
    {
        base.Initialize();

        _freeze = new ParryFreezeOverlay();
        _overlay.AddOverlay(_freeze);

        SubscribeNetworkEvent<ParryEffectEvent>(OnParry);
    }

    public override void Shutdown()
    {
        base.Shutdown();
        _overlay.RemoveOverlay(_freeze);
    }

    private void OnParry(ParryEffectEvent ev)
    {
        var user = GetEntity(ev.User);
        if (user != _player.LocalEntity)
            return;

        var coords = _transform.ToMapCoordinates(GetCoordinates(ev.Coordinates));
        _freeze.Trigger(coords, ev.Direction, ev.FreezeTime);
        _recoil.KickCamera(user, -ev.Direction * 0.6f);
    }
}
