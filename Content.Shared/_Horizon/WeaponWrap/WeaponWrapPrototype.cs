using Robust.Shared.Audio;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype.Array;
using Robust.Shared.Utility;

namespace Content.Shared._Horizon.WeaponWrap;

/// <summary>
/// Обёртка (скин) для оружия. Перекрашивает основной слой спрайта оружия шейдером WeaponWrap.
/// Может наследоваться от другой обёртки через parent: сначала берутся все поля родителя, потом свои поверх.
/// </summary>
[Prototype("weaponWrap")]
public sealed partial class WeaponWrapPrototype : IPrototype, IInheritingPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <inheritdoc />
    [ParentDataField(typeof(AbstractPrototypeIdArraySerializer<WeaponWrapPrototype>))]
    public string[]? Parents { get; private set; }

    /// <inheritdoc />
    [NeverPushInheritance]
    [AbstractDataField]
    public bool Abstract { get; private set; }

    /// <summary>
    /// Название обёртки (для осмотра и названий рулонов).
    /// </summary>
    [DataField(required: true)]
    public LocId Name;

    [DataField]
    public WeaponWrapPattern Pattern = WeaponWrapPattern.Solid;

    /// <summary>
    /// Основной цвет.
    /// </summary>
    [DataField]
    public Color Primary = Color.White;

    /// <summary>
    /// Второй цвет узора. Если не задан — равен основному.
    /// </summary>
    [DataField]
    public Color? Secondary;

    /// <summary>
    /// Третий цвет узора (камуфляж). Если не задан — равен второму.
    /// </summary>
    [DataField]
    public Color? Tertiary;

    /// <summary>
    /// Металлический блеск (усиленные блики).
    /// </summary>
    [DataField]
    public bool Metallic;

    /// <summary>
    /// Насколько сильно обёртка перекрывает исходный спрайт (0..1).
    /// </summary>
    [DataField]
    public float Strength = 0.92f;

    /// <summary>
    /// Высветление корпуса перед наложением цвета. Больше 1 — для очень тёмных спрайтов (оружие АнКо).
    /// </summary>
    [DataField]
    public float Brightness = 1f;

    /// <summary>
    /// Светящийся кант по светлым граням корпуса — стиль АнКо для обычного оружия.
    /// </summary>
    [DataField]
    public Color? Trim;

    /// <summary>
    /// Цвет деталей поверх узора (с лёгкой зернистостью). Какие детали красить — <see cref="PartsAreas"/>.
    /// </summary>
    [DataField]
    public Color? Parts;

    /// <summary>
    /// Второй и третий цвета деталей. Если заданы, детали переливаются по корпусу
    /// <see cref="Parts"/> → <see cref="Parts2"/> → <see cref="Parts3"/> → снова <see cref="Parts"/>.
    /// </summary>
    [DataField]
    public Color? Parts2;

    [DataField]
    public Color? Parts3;

    /// <summary>
    /// Зоны деталей для <see cref="Parts"/>. По умолчанию ствол, рукоять и полоски.
    /// Зоны определяются по месту в кадре спрайта, а не по настоящим деталям оружия.
    /// </summary>
    [DataField]
    public List<WeaponWrapPart> PartsAreas = new() { WeaponWrapPart.Barrel, WeaponWrapPart.Grip, WeaponWrapPart.Stripes };

    /// <summary>
    /// Для зоны <see cref="WeaponWrapPart.Dark"/>: пиксели спрайта темнее этой яркости (0..1) считаются тёмными деталями.
    /// </summary>
    [DataField]
    public float PartsThreshold = 0.22f;

    /// <summary>
    /// Цвет, в который корпус плавно переходит к стволу (слева направо по спрайту). null — без перехода.
    /// </summary>
    [DataField]
    public Color? Fade;

    /// <summary>
    /// Насколько сильно переходят в <see cref="Fade"/> светящиеся детали узора (швы, блики): 0 — остаются, 1 — как корпус.
    /// </summary>
    [DataField]
    public float FadeDetails = 1f;

    /// <summary>
    /// Куда идёт переход в <see cref="Fade"/>: к стволу (вправо) или к рукояти (вниз).
    /// </summary>
    [DataField]
    public WeaponWrapFadeAxis FadeAxis = WeaponWrapFadeAxis.Right;

    /// <summary>
    /// Разброс яркости ячеек узора Hex: 0 — все ячейки одного цвета, 0.3 — одни на 30% темнее, другие на 30% светлее.
    /// </summary>
    [DataField]
    public float CellShade;

    /// <summary>
    /// Цвет диодов и стекла (ярких насыщенных пикселей, например красных огней оружия АнКо).
    /// Если не задан — они перекрашиваются вместе с корпусом.
    /// </summary>
    [DataField]
    public Color? Accent;

    /// <summary>
    /// Замена цветов исходного спрайта, например серый → чёрный, зелёный → красный.
    /// Работает на всех слоях оружия, в том числе на диодах и свечении. Объём пикселя сохраняется.
    /// Чтобы менялись только эти цвета, а остальное оставалось как есть, задайте strength: 0.
    /// </summary>
    [DataField]
    public Dictionary<WeaponWrapColorSource, Color> Remap = new();

    /// <summary>
    /// Палитровый режим: 4 тона корпуса от тёмного к светлому. Вместе с <see cref="PaletteAccent"/>
    /// каждый пиксель оружия становится ровно одним из 8 цветов, как в ручной перекраске (стиль АнКо).
    /// </summary>
    [DataField]
    public List<Color>? PaletteBody;

    /// <summary>
    /// Палитровый режим: 4 тона диодов, стекла, узора и канта от тёмного к светлому.
    /// </summary>
    [DataField]
    public List<Color>? PaletteAccent;

    /// <summary>
    /// Рисованные спрайты обёртки: прототип оружия → RSI скина (путь от /Textures).
    /// В RSI скина те же имена состояний, что у оружия (base, icon, mag-0, inhand-left…), но может быть только часть.
    /// Состояние, которое есть в скине, рисуется из него; остальные — шейдером. Наследники прототипа берут скин родителя.
    /// </summary>
    [DataField]
    public Dictionary<EntProtoId, ResPath> Sprites = new();

    /// <summary>
    /// Превращение: RSI (путь от /Textures), который заменяет вид любого оружия целиком.
    /// Основной слой рисуется состоянием <see cref="TransformState"/>, остальные слои оружия скрываются;
    /// в руках и на теле берутся одноимённые состояния (inhand-left, wielded-inhand-right, equipped-BACKPACK…).
    /// </summary>
    [DataField]
    public ResPath? TransformSprite;

    [DataField]
    public string TransformState = "icon";

    /// <summary>
    /// Звук выстрела вместо родного звука оружия.
    /// </summary>
    [DataField]
    public SoundSpecifier? ShotSound;

    /// <summary>
    /// Музыка, которая играет по кругу, пока оружие держат двумя руками.
    /// Оружию без двуручного хвата он добавляется вместе с обёрткой.
    /// </summary>
    [DataField]
    public SoundSpecifier? WieldMusic;

    /// <summary>
    /// RSI снарядов (путь от /Textures): пули и прочие снаряды оружия рисуются этим спрайтом.
    /// </summary>
    [DataField]
    public ResPath? ProjectileSprite;

    [DataField]
    public string ProjectileState = "star";

    /// <summary>
    /// Если задан — каждый снаряд берёт случайное состояние из списка (например, конфеты разных цветов).
    /// </summary>
    [DataField]
    public List<string> ProjectileStates = new();

    /// <summary>
    /// RSI и состояние куска следа (путь от /Textures). Null — радуга по умолчанию.
    /// </summary>
    [DataField]
    public ResPath? TrailSprite;

    [DataField]
    public string TrailState = "trail";

    /// <summary>
    /// За снарядами тянется радужный след.
    /// </summary>
    [DataField]
    public bool RainbowTrail;

    /// <summary>
    /// Цвета, по кругу перебираемые кусками следа (неоновый перелив). Пусто — цвет спрайта следа.
    /// </summary>
    [DataField]
    public List<Color> TrailColors = new();

    /// <summary>
    /// Каждый N-й выстрел — особый: снаряд крупнее, состояние <see cref="SpecialState"/>, след длиннее. 0 — выключено.
    /// </summary>
    [DataField]
    public int SpecialEvery;

    [DataField]
    public string? SpecialState;

    [DataField]
    public float SpecialScale = 1.8f;

    /// <summary>
    /// Сколько секунд гаснет след особого выстрела.
    /// </summary>
    [DataField]
    public float SpecialTrailLifetime = 1.4f;

    /// <summary>
    /// Прозрачность обёрнутого оружия (голограмма, призрак): 1 — непрозрачно.
    /// </summary>
    [DataField]
    public float Alpha = 1f;

    /// <summary>
    /// Размер рисунка узора: 1 — как задумано, 0.5 — вдвое мельче, 2 — вдвое крупнее.
    /// </summary>
    [DataField]
    public float PatternScale = 1f;

    /// <summary>
    /// Пикселизация узора: сколько ячеек узора приходится на один пиксель спрайта.
    /// 1 — ровно по пикселям спрайта, 2–3 — тоньше пикселя (в игре мир рисуется в повышенном разрешении),
    /// 0.5 — крупные блоки 2×2.
    /// </summary>
    [DataField]
    public float Detail = 1f;

    /// <summary>
    /// Ровность покраски: 0 — цвет ложится поверх объёма спрайта (тёмные детали остаются тёмными),
    /// 1 — плёнка почти одного тона по всему корпусу, от спрайта остаётся лёгкая светотень.
    /// </summary>
    [DataField]
    public float Flatten;

    /// <summary>
    /// Снаряд вызывает у цели глитч-помехи на <see cref="HitGlitchTime"/> секунд.
    /// </summary>
    [DataField]
    public bool HitGlitch;

    [DataField]
    public float HitGlitchTime = 1f;

    /// <summary>
    /// Пока оружие в руках, за владельцем тянутся призрачные копии (GhostTrail).
    /// </summary>
    [DataField]
    public bool GhostTrail;

    [DataField]
    public Color? GhostTrailColor;

    /// <summary>
    /// Эффект, который появляется вокруг стрелка, пока оружие держат двумя руками (голографический прицел).
    /// </summary>
    [DataField]
    public EntProtoId? WieldEffect;

    /// <summary>
    /// Обёртка-трофей: считает убийства и по порогам сменяется следующей ступенью.
    /// У всех ступеней один и тот же список (обычно наследуется от первой).
    /// </summary>
    [DataField]
    public List<WeaponWrapTrophyTier> TrophyTiers = new();

    /// <summary>
    /// Может ли обёртка выпасть случайной заводской (RandomWeaponWrap). Особые обёртки — только вручную.
    /// </summary>
    [DataField]
    public bool RandomPick = true;

    /// <summary>
    /// Цвет обёртки «в руках» для каталога и превью. В игре спрайты в руках и на теле рисуются тем же шейдером, что оружие.
    /// </summary>
    [DataField]
    public Color? InhandColor;

    public bool HasPalette => PaletteBody is { Count: >= 4 } && PaletteAccent is { Count: >= 4 };
    public Color SecondaryColor => Secondary ?? Primary;
    public Color TertiaryColor => Tertiary ?? SecondaryColor;
}

/// <summary>
/// Ступень обёртки-трофея: с этого числа убийств оружие носит обёртку <see cref="Wrap"/>.
/// </summary>
[DataDefinition]
public sealed partial class WeaponWrapTrophyTier
{
    [DataField(required: true)]
    public int Kills;

    [DataField(required: true)]
    public ProtoId<WeaponWrapPrototype> Wrap;
}

public enum WeaponWrapPattern : byte
{
    Solid = 0,
    Camo = 1,
    Stripes = 2,
    Carbon = 3,
    Gradient = 4,
    Hologram = 5,
    Digital = 6,
    Waves = 7,
    Flames = 8,
    Marble = 9,
    Leopard = 10,
    Splatter = 11,
    Hazard = 12,
    Damascus = 13,
    Galaxy = 14,
    Circuit = 15,
    Checker = 16,
    Lava = 17,
    Split = 18,
    Hex = 19,
    Voronoi = 20,
    Ribs = 21,
    Diamond = 22,
    Smoke = 23,
    Scanner = 24,
    Pulse = 25,
    Glitch = 26,
    Scales = 27,
    Chevron = 28,
    Rain = 29,
    Zigzag = 30,
    Ripple = 31,
    Tartan = 32,
    Sparkle = 33,
    Starfall = 34,
    Garland = 35,
    Cosmos = 36,
    BlackHole = 37,
    Confetti = 38,
    Frost = 39,
    NeonGrid = 40,
    Scanlines = 41,
    Cups = 42,
    Speckle = 43,
    Tiles = 44,
    Equalizer = 45,
    ColorBars = 46,
    Opal = 47,
    Bubbles = 48,
    Swirl = 49,
    Psychedelic = 50,
    Facets = 51,
    Mesh = 52,
    Halftone = 53,
    Ink = 54,
    Crystal = 55,
    Synthwave = 56,
    Carpet = 57,
    Knots = 58,
    FlameIcons = 59,
    Studs = 60,
    Stars = 61,
    Ore = 62,
    Panels = 63,
    Shimmer = 64,
    Shards = 65,
    /// <summary>Разлом: чёрный фон, рваные вытянутые разрывы второго цвета с яркой кромкой и искрами третьего.</summary>
    Rift = 66,
    /// <summary>Пламя: изогнутые светлые и тёмные языки на ярком фоне, всё светится.</summary>
    Fire = 67,
    /// <summary>Магма: швы ячеек светятся третьим цветом, ячейка от первого цвета у края к второму в середине; детали — камень с той же сеткой.</summary>
    Magma = 68,
}

/// <summary>
/// Зона деталей для <see cref="WeaponWrapPrototype.Parts"/>. Значение — бит в маске шейдера.
/// </summary>
public enum WeaponWrapPart : byte
{
    /// <summary>Ствол: правая часть кадра.</summary>
    Barrel = 1,
    /// <summary>Рукоять и низ корпуса: нижняя часть кадра.</summary>
    Grip = 2,
    /// <summary>Тонкие горизонтальные полоски на корпусе, между прикладом и стволом.</summary>
    Stripes = 4,
    /// <summary>Торец приклада: левый край кадра.</summary>
    Butt = 8,
    /// <summary>Тёмные детали самого спрайта: прорези, углубления, тёмные части (см. PartsThreshold).</summary>
    Dark = 16,
}

/// <summary>
/// Какие пиксели исходного спрайта заменяет правило <see cref="WeaponWrapPrototype.Remap"/>.
/// </summary>
public enum WeaponWrapColorSource : byte
{
    /// <summary>Ненасыщенные пиксели средней яркости (корпус, металл), кроме контура.</summary>
    Gray,
    /// <summary>Ненасыщенные очень светлые пиксели (белые детали, блики).</summary>
    White,
    Red,
    Yellow,
    /// <summary>Зелёные и салатовые пиксели (диоды, стекло, индикаторы).</summary>
    Green,
    /// <summary>Синие и голубые пиксели.</summary>
    Blue,
}

/// <summary>
/// Направление перехода корпуса в цвет <see cref="WeaponWrapPrototype.Fade"/>.
/// </summary>
public enum WeaponWrapFadeAxis : byte
{
    /// <summary>Слева направо — к стволу.</summary>
    Right = 0,

    /// <summary>Сверху вниз — к рукояти и магазину.</summary>
    Down = 1,
}
