using System.Linq;
using System.Numerics;
using Content.Client.Clothing;
using Content.Client.Items.Systems;
using Content.Client.Weapons.Ranged.Components;
using Content.Client.Weapons.Ranged.Systems;
using Content.Shared._Horizon.WeaponWrap;
using Content.Shared.Clothing;
using Content.Shared.Hands;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.Manager;
using Robust.Shared.Serialization.TypeSerializers.Implementations;
using Robust.Shared.Utility;
using static Robust.Client.GameObjects.SpriteComponent;

namespace Content.Client._Horizon.WeaponWrap;

/// <summary>
/// Показывает обёртку на оружии.
/// <list type="bullet">
/// <item>Если у обёртки есть рисованный скин для этого оружия (<see cref="WeaponWrapPrototype.Sprites"/>)
/// и в нём есть текущее состояние слоя — слой рисуется из скина.</item>
/// <item>Иначе на слой накладывается шейдер обёртки: корпус (<see cref="GunVisualLayers.Base"/>) целиком,
/// магазин и свечение — только диоды или, в палитровом режиме, целиком.</item>
/// </list>
/// Спрайты в руках и на теле берутся из скина, если в нём есть такое состояние, иначе на них ставится
/// тот же шейдер обёртки — после того, как система рук или одежды создала слои на владельце.
/// </summary>
public sealed class WeaponWrapSystem : SharedWeaponWrapSystem
{
    private static readonly ProtoId<ShaderPrototype> WrapShader = "WeaponWrap";
    private static readonly ProtoId<ShaderPrototype> WrapShaderUnshaded = "WeaponWrapUnshaded";

    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly IResourceCache _resourceCache = default!;
    [Dependency] private readonly ISerializationManager _serialization = default!;
    [Dependency] private readonly SpriteSystem _sprite = default!;
    [Dependency] private readonly ItemSystem _itemVisuals = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<WeaponWrapComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<WeaponWrapComponent, AfterAutoHandleStateEvent>(OnHandleState);
        SubscribeLocalEvent<WeaponWrapComponent, ComponentShutdown>(OnShutdown);
        // Оружие меняет состояния слоёв (mag-N, bolt-open) при смене внешнего вида — после этого
        // заново решаем, что рисуется из скина, а что шейдером. Откат до смены — WeaponWrapSpriteRestoreSystem.
        SubscribeLocalEvent<WeaponWrapComponent, AppearanceChangeEvent>(OnAppearanceChange,
            after: [typeof(GunSystem)]);

        SubscribeLocalEvent<WeaponWrapItemComponent, ComponentStartup>(OnItemStartup);

        SubscribeLocalEvent<WeaponWrapComponent, GetInhandVisualsEvent>(OnGetInhandVisuals,
            after: [typeof(ItemSystem)]);
        SubscribeLocalEvent<WeaponWrapComponent, GetEquipmentVisualsEvent>(OnGetEquipmentVisuals,
            after: [typeof(ClientClothingSystem)]);
        SubscribeLocalEvent<WeaponWrapComponent, HeldVisualsUpdatedEvent>(OnHeldVisualsUpdated);
        SubscribeLocalEvent<WeaponWrapComponent, EquipmentVisualsUpdatedEvent>(OnEquipmentVisualsUpdated);
        SubscribeLocalEvent<WeaponWrapComponent, EntityTerminatingEvent>(OnTerminating);
    }

    /// <summary>
    /// Слои в руках и на теле, которым после обновления нужен шейдер обёртки: предмет → ключ слоя → неосвещаемый ли слой.
    /// Шейдер с параметрами нельзя передать через данные слоя, поэтому он ставится после того,
    /// как система рук или одежды создала слои на спрайте владельца.
    /// </summary>
    private readonly Dictionary<EntityUid, Dictionary<string, bool>> _shadedWorn = new();

    private void OnTerminating(Entity<WeaponWrapComponent> ent, ref EntityTerminatingEvent args)
    {
        _shadedWorn.Remove(ent);
    }

    private void OnHeldVisualsUpdated(EntityUid uid, WeaponWrapComponent comp, HeldVisualsUpdatedEvent args)
    {
        ApplyWornShaders((uid, comp), args.User, args.RevealedLayers);
    }

    private void OnEquipmentVisualsUpdated(EntityUid uid, WeaponWrapComponent comp, EquipmentVisualsUpdatedEvent args)
    {
        ApplyWornShaders((uid, comp), args.Equipee, args.RevealedLayers);
    }

    private void ApplyWornShaders(Entity<WeaponWrapComponent> ent, EntityUid owner, HashSet<string> revealed)
    {
        if (revealed.Count == 0 || !_shadedWorn.TryGetValue(ent, out var keys) ||
            !_proto.Resolve(ent.Comp.Wrap, out var wrap) || !TryComp<SpriteComponent>(owner, out var sprite))
            return;

        foreach (var (key, unshaded) in keys)
        {
            // Только свои слои: слои смещения (displacement) тоже в списке, у них свой шейдер.
            if (!revealed.Contains(key) || !_sprite.LayerMapTryGet((owner, sprite), key, out var index, false))
                continue;

            sprite.LayerSetShader(index, unshaded
                ? CreateShader(wrap, accentOnly: !wrap.HasPalette, unshaded: true)
                : CreateShader(wrap));
        }
    }

    private void OnStartup(Entity<WeaponWrapComponent> ent, ref ComponentStartup args)
    {
        UpdateSprite(ent);
        // Обёртка могла прийти, когда оружие уже в руках или на теле — перерисовываем и там.
        _itemVisuals.VisualsChanged(ent);
    }

    /// <summary>
    /// Рулон показывает свой узор на слое "film".
    /// </summary>
    private void OnItemStartup(Entity<WeaponWrapItemComponent> ent, ref ComponentStartup args)
    {
        if (!TryComp<SpriteComponent>(ent, out var sprite) ||
            !_sprite.LayerMapTryGet((ent, sprite), WeaponWrapItemComponent.FilmLayer, out var layer, false) ||
            !_proto.Resolve(ent.Comp.Wrap, out var wrap))
            return;

        sprite.LayerSetShader(layer, CreateShader(wrap));
    }

    private void OnHandleState(Entity<WeaponWrapComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        UpdateSprite(ent);
        _itemVisuals.VisualsChanged(ent);
    }

    private void OnAppearanceChange(Entity<WeaponWrapComponent> ent, ref AppearanceChangeEvent args)
    {
        UpdateSprite(ent);
    }

    private void OnShutdown(Entity<WeaponWrapComponent> ent, ref ComponentShutdown args)
    {
        if (TerminatingOrDeleted(ent) || !TryComp<SpriteComponent>(ent, out var sprite))
            return;

        RestoreSkinLayers((ent, sprite));
        RemCompDeferred<WeaponWrapSkinComponent>(ent);

        if (TryGetWrapLayer((ent, sprite), out var layer))
            sprite.LayerSetShader(layer, (ShaderInstance?) null);

        if (_sprite.LayerMapTryGet((ent, sprite), GunVisualLayers.Mag, out var mag, false))
            sprite.LayerSetShader(mag, (ShaderInstance?) null);

        if (_sprite.LayerMapTryGet((ent, sprite), GunVisualLayers.MagUnshaded, out var magUnshaded, false))
            sprite.LayerSetShader(magUnshaded, SpriteSystem.UnshadedId.Id);
    }

    /// <summary>
    /// Индекс слоя, который перекрашивается: <see cref="GunVisualLayers.Base"/>, иначе самый нижний.
    /// </summary>
    public bool TryGetWrapLayer(Entity<SpriteComponent> ent, out int layer)
    {
        if (_sprite.LayerMapTryGet(ent.AsNullable(), GunVisualLayers.Base, out layer, false))
            return true;

        layer = 0;
        return ent.Comp.AllLayers.Any();
    }

    /// <summary>
    /// RSI рисованного скина обёртки для этого оружия (по прототипу или его родителям), если он есть.
    /// </summary>
    public bool TryGetSkin(EntityUid uid, WeaponWrapPrototype wrap, out RSI rsi, out ResPath path)
    {
        rsi = default!;
        path = default;

        // Превращение: один RSI для любого оружия.
        if (wrap.TransformSprite is { } transform)
        {
            path = transform;
            if (!_resourceCache.TryGetResource<RSIResource>(SpriteSpecifierSerializer.TextureRoot / transform, out var t))
            {
                Log.Error($"Weapon wrap {wrap.ID}: unable to load transform RSI '{transform}'");
                return false;
            }

            rsi = t.RSI;
            return true;
        }

        if (wrap.Sprites.Count == 0 || MetaData(uid).EntityPrototype is not { } proto)
            return false;

        foreach (var p in _proto.EnumerateParents(proto, includeSelf: true))
        {
            if (!wrap.Sprites.TryGetValue(p.ID, out path))
                continue;

            if (!_resourceCache.TryGetResource<RSIResource>(SpriteSpecifierSerializer.TextureRoot / path, out var res))
            {
                Log.Error($"Weapon wrap {wrap.ID}: unable to load skin RSI '{path}' for {ToPrettyString(uid)}");
                return false;
            }

            rsi = res.RSI;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Возвращает слоям, переключённым на скин, их исходный RSI.
    /// Вызывается перед тем, как оружие поменяет состояния слоёв: в скине нужного состояния может не быть.
    /// </summary>
    public void RestoreSkinLayers(Entity<SpriteComponent> ent)
    {
        if (!TryComp<WeaponWrapSkinComponent>(ent, out var skin))
            return;

        foreach (var (index, original) in skin.Swapped)
        {
            if (!_sprite.TryGetLayer(ent.AsNullable(), index, out var layer, false))
                continue;

            _sprite.LayerSetRsi(layer, original.Rsi);
            if (original.State is { } state)
                _sprite.LayerSetRsiState(layer, state);
            _sprite.LayerSetVisible(layer, original.Visible);
        }

        skin.Swapped.Clear();
    }

    /// <summary>
    /// Создаёт экземпляр шейдера с параметрами обёртки.
    /// </summary>
    public ShaderInstance CreateShader(WeaponWrapPrototype wrap, bool accentOnly = false, bool unshaded = false)
    {
        var shader = _proto.Index(unshaded ? WrapShaderUnshaded : WrapShader).InstanceUnique();
        shader.SetParameter("primary", ToVec3(wrap.Primary));
        shader.SetParameter("secondary", ToVec3(wrap.SecondaryColor));
        shader.SetParameter("tertiary", ToVec3(wrap.TertiaryColor));
        shader.SetParameter("pattern", (float) wrap.Pattern);
        shader.SetParameter("metallic", wrap.Metallic ? 1f : 0f);
        // accentOnly: корпус не трогаем, меняются только диоды и заменяемые цвета (слои магазина и свечения).
        shader.SetParameter("strength", accentOnly ? 0f : wrap.Strength);
        shader.SetParameter("brightness", wrap.Brightness);
        shader.SetParameter("alpha", wrap.Alpha);
        shader.SetParameter("patternScale", wrap.PatternScale);
        shader.SetParameter("detail", wrap.Detail);
        shader.SetParameter("flatten", accentOnly ? 0f : wrap.Flatten);
        shader.SetParameter("trim", ToVec3(wrap.Trim ?? Color.White));
        shader.SetParameter("trimMode", wrap.Trim != null && !accentOnly ? 1f : 0f);
        var parts = wrap.Parts ?? Color.White;
        var parts2 = wrap.Parts2 ?? parts;
        shader.SetParameter("parts", ToVec3(parts));
        shader.SetParameter("parts2", ToVec3(parts2));
        shader.SetParameter("parts3", ToVec3(wrap.Parts3 ?? parts2));
        shader.SetParameter("partsMode", wrap.Parts != null && !accentOnly ? 1f : 0f);
        var partsMask = 0;
        foreach (var part in wrap.PartsAreas)
            partsMask |= (int) part;
        shader.SetParameter("partsAreas", (float) partsMask);
        shader.SetParameter("partsThreshold", wrap.PartsThreshold);
        shader.SetParameter("fade", ToVec3(wrap.Fade ?? Color.Black));
        shader.SetParameter("fadeMode", wrap.Fade != null ? 1f : 0f);
        shader.SetParameter("fadeDetails", wrap.FadeDetails);
        shader.SetParameter("fadeAxis", (float) wrap.FadeAxis);
        shader.SetParameter("cellShade", wrap.CellShade);
        shader.SetParameter("accent", ToVec3(wrap.Accent ?? Color.White));
        shader.SetParameter("accentMode", wrap.Accent != null ? 1f : 0f);
        foreach (var source in Enum.GetValues<WeaponWrapColorSource>())
        {
            var on = wrap.Remap.TryGetValue(source, out var color);
            shader.SetParameter($"remap{source}", new Vector4(color.R, color.G, color.B, on ? 1f : 0f));
        }

        shader.SetParameter("paletteMode", wrap.HasPalette ? 1f : 0f);
        for (var i = 0; i < 4; i++)
        {
            shader.SetParameter($"paletteBody{i}", ToVec3(wrap.HasPalette ? wrap.PaletteBody![i] : Color.Black));
            shader.SetParameter($"paletteAccent{i}", ToVec3(wrap.HasPalette ? wrap.PaletteAccent![i] : Color.Black));
        }

        return shader;
    }

    private void UpdateSprite(Entity<WeaponWrapComponent> ent)
    {
        if (!TryComp<SpriteComponent>(ent, out var sprite))
            return;

        Entity<SpriteComponent> spriteEnt = (ent, sprite);
        RestoreSkinLayers(spriteEnt);
        _proto.Resolve(ent.Comp.Wrap, out var wrap);

        var hasSkin = false;
        RSI? skin = null;
        if (wrap != null && TryGetSkin(ent, wrap, out var skinRsi, out _))
        {
            hasSkin = true;
            skin = skinRsi;
        }

        var baseIndex = TryGetWrapLayer(spriteEnt, out var b) ? b : -1;

        if (wrap?.TransformSprite != null)
        {
            if (hasSkin)
                TransformLayers(spriteEnt, baseIndex, wrap, skin!);
            return;
        }

        var magIndex = _sprite.LayerMapTryGet((ent, sprite), GunVisualLayers.Mag, out var m, false) ? m : -1;
        var magUnshadedIndex = _sprite.LayerMapTryGet((ent, sprite), GunVisualLayers.MagUnshaded, out var mu, false) ? mu : -1;

        // Слои магазина и свечения: в палитровом режиме красятся целиком,
        // при accent или замене цветов — только диоды и заменяемые цвета, иначе не трогаются.
        var extra = wrap != null && (wrap.HasPalette || wrap.Accent != null || wrap.Remap.Count > 0) ? wrap : null;
        var extraAccentOnly = extra is { HasPalette: false };

        var baseRsi = sprite.BaseRSI;
        var count = sprite.AllLayers.Count();
        for (var i = 0; i < count; i++)
        {
            if (!_sprite.TryGetLayer(spriteEnt.AsNullable(), i, out var layer, false))
                continue;

            var skinned = hasSkin && UsesGunRsi(layer, baseRsi) && SwapToSkin(ent, i, layer, skin!);

            if (i == baseIndex)
                sprite.LayerSetShader(i, wrap == null || skinned ? (ShaderInstance?) null : CreateShader(wrap));
            else if (i == magIndex)
                sprite.LayerSetShader(i, extra == null || skinned ? (ShaderInstance?) null : CreateShader(extra, extraAccentOnly));
            else if (i == magUnshadedIndex)
            {
                if (extra == null || skinned)
                    sprite.LayerSetShader(i, SpriteSystem.UnshadedId.Id);
                else
                    sprite.LayerSetShader(i, CreateShader(extra, extraAccentOnly, unshaded: true));
            }
        }
    }

    /// <summary>
    /// Превращение: основной слой рисуется состоянием из RSI обёртки, остальные слои скрываются.
    /// </summary>
    private void TransformLayers(Entity<SpriteComponent> ent, int baseIndex, WeaponWrapPrototype wrap, RSI skin)
    {
        var swapped = EnsureComp<WeaponWrapSkinComponent>(ent).Swapped;
        var count = ent.Comp.AllLayers.Count();
        for (var i = 0; i < count; i++)
        {
            if (!_sprite.TryGetLayer(ent.AsNullable(), i, out var layer, false))
                continue;

            if (i == baseIndex)
            {
                ent.Comp.LayerSetShader(i, (ShaderInstance?) null);
                swapped.TryAdd(i, new SwappedLayer(layer.RSI, layer.State, layer.Visible));
                _sprite.LayerSetRsi(layer, skin, wrap.TransformState);
                _sprite.LayerSetVisible(layer, true);
            }
            else
            {
                swapped.TryAdd(i, new SwappedLayer(layer.RSI, null, layer.Visible));
                _sprite.LayerSetVisible(layer, false);
            }
        }
    }

    /// <summary>
    /// Слой рисуется из RSI самого оружия (а не, например, из RSI насадки).
    /// </summary>
    private static bool UsesGunRsi(Layer layer, RSI? baseRsi)
    {
        return baseRsi != null && layer.ActualRsi == baseRsi;
    }

    /// <summary>
    /// Переключает слой на RSI скина, если в скине есть его текущее состояние.
    /// </summary>
    private bool SwapToSkin(EntityUid uid, int index, Layer layer, RSI skin)
    {
        if (!layer.State.IsValid || !skin.TryGetState(layer.State, out _))
            return false;

        EnsureComp<WeaponWrapSkinComponent>(uid).Swapped.TryAdd(index, new SwappedLayer(layer.RSI, null, layer.Visible));
        _sprite.LayerSetRsi(layer, skin);
        return true;
    }

    private void OnGetInhandVisuals(Entity<WeaponWrapComponent> ent, ref GetInhandVisualsEvent args)
    {
        ApplyToWornLayers(ent, args.Layers);
    }

    private void OnGetEquipmentVisuals(Entity<WeaponWrapComponent> ent, ref GetEquipmentVisualsEvent args)
    {
        ApplyToWornLayers(ent, args.Layers);
    }

    /// <summary>
    /// Спрайты в руках и на теле: состояние из скина, если оно там есть, иначе тот же шейдер, что на оружии
    /// (ставится в <see cref="ApplyWornShaders"/>, когда слои уже созданы на владельце).
    /// </summary>
    private void ApplyToWornLayers(Entity<WeaponWrapComponent> ent, List<(string, PrototypeLayerData)> layers)
    {
        _shadedWorn.Remove(ent);
        if (!_proto.Resolve(ent.Comp.Wrap, out var wrap))
            return;

        var hasSkin = TryGetSkin(ent, wrap, out var skin, out var skinPath);
        Dictionary<string, bool>? keys = null;
        for (var i = 0; i < layers.Count; i++)
        {
            var (key, data) = layers[i];
            // Данные слоёв могут быть общими для всех экземпляров прототипа — не меняем оригинал.
            var copy = _serialization.CreateCopy(data, notNullableOverride: true);
            if (hasSkin && copy.State != null && skin.TryGetState(copy.State, out _))
            {
                copy.RsiPath = skinPath.ToString();
            }
            else
            {
                keys ??= new Dictionary<string, bool>();
                keys[key] = copy.Shader == SpriteSystem.UnshadedId.Id;
            }

            layers[i] = (key, copy);
        }

        if (keys != null)
            _shadedWorn[ent] = keys;
    }

    private static Vector3 ToVec3(Color c) => new(c.R, c.G, c.B);
}

/// <summary>
/// Перед тем как оружие поменяет состояния слоёв, возвращает им исходный RSI:
/// в рисованном скине обёртки нового состояния может не быть.
/// </summary>
public sealed class WeaponWrapSpriteRestoreSystem : EntitySystem
{
    [Dependency] private readonly WeaponWrapSystem _wrap = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<WeaponWrapSkinComponent, AppearanceChangeEvent>(OnAppearanceChange,
            before: [typeof(GunSystem)]);
    }

    private void OnAppearanceChange(Entity<WeaponWrapSkinComponent> ent, ref AppearanceChangeEvent args)
    {
        if (args.Sprite != null)
            _wrap.RestoreSkinLayers((ent, args.Sprite));
    }
}

/// <summary>
/// Клиентская метка: у оружия часть слоёв переключена на рисованный скин обёртки.
/// </summary>
[RegisterComponent]
public sealed partial class WeaponWrapSkinComponent : Component
{
    /// <summary>
    /// Индекс слоя → его вид до подмены.
    /// </summary>
    [ViewVariables]
    public Dictionary<int, SwappedLayer> Swapped = new();
}

/// <summary>
/// Вид слоя до подмены: свой RSI (null — RSI спрайта), состояние (null — не менялось) и видимость.
/// </summary>
public readonly record struct SwappedLayer(RSI? Rsi, RSI.StateId? State, bool Visible);
