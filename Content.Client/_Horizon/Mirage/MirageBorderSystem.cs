using Content.Shared._Horizon.Mirage;
using Robust.Client.Graphics;

namespace Content.Client._Horizon.Mirage;

/// <summary>
/// Registers <see cref="MirageBorderOverlay"/>, which draws every on-screen mirage straight into the viewport.
/// </summary>
public sealed class MirageBorderSystem : SharedMirageBorderSystem
{
    [Dependency] private readonly IOverlayManager _overlay = default!;

    public override void Initialize()
    {
        base.Initialize();

        _overlay.AddOverlay(new MirageBorderOverlay(EntityManager));
    }

    public override void Shutdown()
    {
        base.Shutdown();

        _overlay.RemoveOverlay<MirageBorderOverlay>();
    }
}
