using Robust.Client.GameObjects;

namespace Content.Client.Interaction;

public sealed partial class DragDropSystem
{
    /// <summary>Drops the passes a drag shadow copied, whose shaders the dragged sprite disposes and re-adds.</summary>
    private void WgStripPasses(SpriteComponent shadow)
    {
        _sprite.ClearPostShaders(shadow);
    }
}
