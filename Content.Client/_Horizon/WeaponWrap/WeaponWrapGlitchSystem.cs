using Content.Shared._Horizon.WeaponWrap;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Shared.Prototypes;

namespace Content.Client._Horizon.WeaponWrap;

/// <summary>
/// Цель, в которую попал снаряд «Глитч-вируса», рисуется с помехами, пока висит <see cref="WeaponWrapGlitchedComponent"/>.
/// Шейдер ставится, только если у спрайта нет своего пост-шейдера.
/// </summary>
public sealed class WeaponWrapGlitchSystem : EntitySystem
{
    [Dependency] private readonly IPrototypeManager _proto = default!;

    private static readonly ProtoId<ShaderPrototype> GlitchShader = "WeaponWrapGlitchHit";

    private ShaderInstance? _shader;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WeaponWrapGlitchedComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<WeaponWrapGlitchedComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnStartup(Entity<WeaponWrapGlitchedComponent> ent, ref ComponentStartup args)
    {
        if (!TryComp<SpriteComponent>(ent, out var sprite) || sprite.PostShader != null)
            return;

        _shader ??= _proto.Index(GlitchShader).Instance();
        sprite.PostShader = _shader;
    }

    private void OnShutdown(Entity<WeaponWrapGlitchedComponent> ent, ref ComponentShutdown args)
    {
        if (TryComp<SpriteComponent>(ent, out var sprite) && sprite.PostShader == _shader && _shader != null)
            sprite.PostShader = null;
    }
}
