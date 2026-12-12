using Content.Client.Salvage;
using Robust.Client.Graphics;
using Robust.Client.Player;

namespace Content.Client._Horizon.PlanetTitle;

/// <summary>
/// Название планеты при прилёте на экспедицию: игрок попал на её карту (шаттл вышел из БСС). Только имя, без фона,
/// со звуком печати.
/// </summary>
public sealed class PlanetTitleSystem : EntitySystem
{
    [Dependency] private readonly IOverlayManager _overlays = default!;
    [Dependency] private readonly IPlayerManager _player = default!;

    private PlanetTitleOverlay? _overlay;
    private EntityUid? _lastMap;

    /// <summary>Название, которое сейчас на экране.</summary>
    public string? CurrentTitle => _overlay?.Title;

    public override void Shutdown()
    {
        base.Shutdown();
        RemoveOverlay();
    }

    public override void Update(float frameTime)
    {
        if (_overlay is { Finished: true })
            RemoveOverlay();

        var map = _player.LocalEntity is { } player ? Transform(player).MapUid : null;
        if (map == _lastMap)
            return;

        _lastMap = map;
        if (!HasComp<SalvageExpeditionComponent>(map) || MetaData(map.Value).EntityName is not { Length: > 0 } name)
            return;

        RemoveOverlay();
        _overlay = new PlanetTitleOverlay(name);
        _overlays.AddOverlay(_overlay);
    }

    private void RemoveOverlay()
    {
        if (_overlay == null)
            return;

        _overlays.RemoveOverlay(_overlay);
        _overlay.Cleanup();
        _overlay = null;
    }
}
