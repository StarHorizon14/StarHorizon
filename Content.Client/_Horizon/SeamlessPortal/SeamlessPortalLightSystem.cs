using System.Numerics;
using Content.Shared._Horizon.SeamlessPortal;
using Robust.Client.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Serialization.Manager;
using Robust.Shared.Serialization.Markdown.Mapping;
using Robust.Shared.Timing;

namespace Content.Client._Horizon.SeamlessPortal;

/// <summary>
/// Lets light shine through seamless portals, both ways.
/// Every light near one opening gets a client-side copy sitting in the linked opening, where its light would come out
/// if both openings were one. The copy only shines away from the opening, with the radius left after reaching it,
/// so walls really standing behind the opening can't block it, while the walls framing the opening still do.
/// </summary>
/// <remarks>
/// The copies for light coming from the far side make the near side lit, the copies for light coming
/// from the near side make the near side visible lit through the portal view.
/// </remarks>
public sealed class SeamlessPortalLightSystem : EntitySystem
{
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly PointLightSystem _lights = default!;
    [Dependency] private readonly SeamlessPortalSystem _portal = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly ISerializationManager _serialization = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    /// <summary>
    /// Half-plane mask: the proxy only shines away from the opening it sits in.
    /// </summary>
    private const string HalfPlaneMask = "HorizonSeamlessPortalWedge90"; // light mask prototype id

    /// <summary>
    /// How far in front of the opening the proxy sits, so it isn't on the line itself.
    /// </summary>
    private const float ProxyInset = 0.1f;

    /// <summary>
    /// Proxies stay this far from the ends of the opening, which are usually inside of the walls framing it.
    /// </summary>
    private const float EndMargin = 0.5f;

    /// <summary>
    /// Proxies with a smaller radius than this are not worth it.
    /// </summary>
    private const float MinProxyRadius = 0.5f;

    /// <summary>
    /// Biggest light radius looked for around an opening.
    /// </summary>
    private const float MaxLightRadius = 15f;

    /// <summary>
    /// How often the lights around an opening are looked up again. Known lights are still followed every frame,
    /// only lights coming into range show up with this delay.
    /// </summary>
    private static readonly TimeSpan ScanInterval = TimeSpan.FromSeconds(0.25);

    private readonly Dictionary<(EntityUid From, EntityUid To, EntityUid Source), EntityUid> _proxies = new();
    private readonly HashSet<(EntityUid From, EntityUid To, EntityUid Source)> _alive = new();
    private readonly HashSet<Entity<PointLightComponent>> _found = new();
    private readonly Dictionary<(EntityUid From, EntityUid To), LightScan> _scans = new();
    private readonly HashSet<(EntityUid From, EntityUid To)> _pairs = new();
    private readonly List<(EntityUid From, EntityUid To, EntityUid Source)> _toRemove = new();
    private readonly List<(EntityUid From, EntityUid To)> _scansToRemove = new();

    public override void Initialize()
    {
        base.Initialize();

        UpdatesAfter.Add(typeof(SeamlessPortalSystem));
    }

    public override void Shutdown()
    {
        base.Shutdown();

        foreach (var proxy in _proxies.Values)
        {
            QueueDel(proxy);
        }

        _proxies.Clear();
        _scans.Clear();
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        _alive.Clear();
        _pairs.Clear();

        // Only openings close to the eye matter, even if they are just off screen their light can be on it.
        // Light goes both ways through them.
        foreach (var (portal, linked) in _portal.Nearby)
        {
            _pairs.Add((linked, portal));
            _pairs.Add((portal, linked));
        }

        foreach (var (from, to) in _pairs)
        {
            UpdatePair(from, to);
        }

        _scansToRemove.Clear();
        foreach (var key in _scans.Keys)
        {
            if (!_pairs.Contains(key))
                _scansToRemove.Add(key);
        }

        foreach (var key in _scansToRemove)
        {
            _scans.Remove(key);
        }

        _toRemove.Clear();
        foreach (var key in _proxies.Keys)
        {
            if (!_alive.Contains(key))
                _toRemove.Add(key);
        }

        foreach (var key in _toRemove)
        {
            if (_proxies.Remove(key, out var proxy))
                QueueDel(proxy);
        }
    }

    /// <summary>
    /// Copies lights around <paramref name="from"/> to behind <paramref name="to"/>.
    /// </summary>
    private void UpdatePair(EntityUid from, EntityUid to)
    {
        if (!TryComp<SeamlessPortalComponent>(from, out var fromPortal)
            || !TryComp<SeamlessPortalComponent>(to, out var toPortal)
            || TerminatingOrDeleted(from)
            || TerminatingOrDeleted(to))
            return;

        var fromXform = Transform(from);
        var toXform = Transform(to);
        if (fromXform.MapID == MapId.Nullspace || toXform.MapID == MapId.Nullspace)
            return;

        var (matrix, delta) = _portal.GetPortalTransform(from, to);
        var (toPos, toRot) = _transform.GetWorldPositionRotation(toXform);

        var scan = GetSources((from, fromPortal, fromXform), to);

        foreach (var sourceUid in scan.Sources)
        {
            if (!TryComp<PointLightComponent>(sourceUid, out var light)
                || !TryComp(sourceUid, out TransformComponent? sourceXform)
                || sourceXform.MapID != fromXform.MapID)
                continue;

            var source = new Entity<PointLightComponent>(sourceUid, light);
            if (!light.Enabled
                || light.ContainerOccluded
                || light.Radius <= 0f
                || HasComp<SeamlessPortalLightProxyComponent>(source))
                continue;

            var (srcPos, srcRot) = _transform.GetWorldPositionRotation(sourceXform);
            var center = srcPos + srcRot.RotateVec(light.Offset);

            // Where the light would be behind the other opening if both were one, in the frame of that opening.
            var virtualCenter = Vector2.Transform(center, matrix);
            var local = (-toRot).RotateVec(virtualCenter - toPos);

            // Lights right on the line don't shine through it.
            if (MathF.Abs(local.Y) < 0.05f)
                continue;

            // The proxy sits in the opening itself, where the light comes out of it, so walls really standing
            // behind the opening can't block it. Its radius is what is left of the light after reaching the opening.
            var hw = toPortal.HalfWidth;
            var margin = MathF.Min(EndMargin, hw);
            var exitSide = -MathF.Sign(local.Y);
            var onLine = new Vector2(Math.Clamp(local.X, -hw + margin, hw - margin), 0f);
            var radius = light.Radius - (local - onLine).Length();
            if (radius < MinProxyRadius)
                continue;

            var proxyLocal = onLine + new Vector2(0f, exitSide * ProxyInset);
            var proxyPos = toPos + toRot.RotateVec(proxyLocal);

            var key = (from, to, source.Owner);
            _alive.Add(key);

            if (!_proxies.TryGetValue(key, out var proxy) || TerminatingOrDeleted(proxy) || Transform(proxy).MapID != toXform.MapID)
            {
                if (proxy != default)
                    QueueDel(proxy);

                proxy = Spawn(null, new MapCoordinates(proxyPos, toXform.MapID));
                EnsureComp<SeamlessPortalLightProxyComponent>(proxy);
                _proxies[key] = proxy;
            }

            // The mask turns with the proxy, so the entity rotation is the mask rotation.
            var (mask, rotation) = GetMask(light, srcRot + delta, delta, exitSide, toRot);
            var proxyXform = Transform(proxy);
            var (oldPos, oldRot) = _transform.GetWorldPositionRotation(proxyXform);
            if (!oldPos.EqualsApprox(proxyPos, 0.0001) || !oldRot.EqualsApprox(rotation, 0.0001))
                _transform.SetWorldPositionRotation(proxy, proxyPos, rotation, proxyXform);

            CopyLight(proxy, light, mask, radius);
        }
    }

    /// <summary>
    /// Lights around <paramref name="from"/>, looked up again every <see cref="ScanInterval"/>.
    /// </summary>
    private LightScan GetSources(Entity<SeamlessPortalComponent, TransformComponent> from, EntityUid to)
    {
        var key = (from.Owner, to);
        if (!_scans.TryGetValue(key, out var scan))
        {
            scan = new LightScan();
            _scans[key] = scan;
        }

        var now = _timing.RealTime;
        if (now < scan.NextScan)
            return scan;

        scan.NextScan = now + ScanInterval;
        scan.Sources.Clear();

        _found.Clear();
        _lookup.GetEntitiesInRange(
            from.Comp2.MapID,
            _transform.GetWorldPosition(from.Comp2),
            from.Comp1.HalfWidth + MaxLightRadius,
            _found,
            LookupFlags.Dynamic | LookupFlags.Static | LookupFlags.Sundries | LookupFlags.Approximate);

        foreach (var light in _found)
        {
            scan.Sources.Add(light.Owner);
        }

        return scan;
    }

    private sealed class LightScan
    {
        public readonly List<EntityUid> Sources = new();
        public TimeSpan NextScan;
    }

    /// <summary>
    /// Picks the mask of a proxy light and its world rotation.
    /// </summary>
    private static (string Mask, Angle Rotation) GetMask(PointLightComponent source, Angle proxyRot, Angle delta, float exitSide, Angle portalRot)
    {
        if (source.LightMask is { } sourceMask)
        {
            // Keep the shape of masked lights like flashlights, turned the same way as the source.
            return (sourceMask.Id, source.MaskAutoRotate ? source.Rotation + proxyRot : source.Rotation + delta);
        }

        // Masks point down at no rotation, like the flashlight cone.
        var worldDir = portalRot.RotateVec(new Vector2(0f, exitSide));
        return (HalfPlaneMask, new Angle(MathF.Atan2(worldDir.Y, worldDir.X) + MathF.PI / 2f));
    }

    private void CopyLight(EntityUid proxy, PointLightComponent source, string mask, float radius)
    {
        var proxyComp = EnsureComp<SeamlessPortalLightProxyComponent>(proxy);

        // The mask can only be set through data fields, so the light gets replaced when it changes.
        if (proxyComp.Mask != mask || !HasComp<PointLightComponent>(proxy))
        {
            var node = new MappingDataNode
            {
                { "lightMask", mask },
                { "autoRot", "true" },
            };

            var comp = _serialization.Read<PointLightComponent>(node, notNullableOverride: true);
            AddComp(proxy, comp, overwrite: true);
            proxyComp.Mask = mask;
        }

        var light = Comp<PointLightComponent>(proxy);
        _lights.SetEnabled(proxy, true, light);
        _lights.SetColor(proxy, source.Color, light);
        _lights.SetEnergy(proxy, source.Energy, light);
        _lights.SetRadius(proxy, radius, light);
        _lights.SetSoftness(proxy, source.Softness, light);
        _lights.SetFalloff(proxy, source.Falloff, light);
        _lights.SetCurveFactor(proxy, source.CurveFactor, light);
        _lights.SetCastShadows(proxy, source.CastShadows, light);
    }
}

/// <summary>
/// Marks client-side copies of lights shining through a seamless portal, so they are not copied again.
/// </summary>
[RegisterComponent]
public sealed partial class SeamlessPortalLightProxyComponent : Component
{
    /// <summary>
    /// Mask the proxy light currently uses.
    /// </summary>
    [ViewVariables]
    public string? Mask;
}
