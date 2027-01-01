using Content.Shared.Access.Components;
using Content.Shared.CartridgeLoader;
using Content.Shared.PDA;
using Robust.Shared.Containers;
using Robust.Shared.Timing;

namespace Content.Server.CartridgeLoader.Cartridges;

/// <summary>
/// Обновляет открытый манифест при смене ID-карты в КПК: от неё зависит, какие роли видны.
/// </summary>
public sealed partial class CrewManifestCartridgeSystem
{
    [Dependency] private IGameTiming _timing = default!;

    /// <summary>
    /// КПК хранит одно состояние интерфейса на всё. Сразу после смены карты он шлёт своё,
    /// и манифест, отправленный в тот же тик, затёр бы его.
    /// </summary>
    private static readonly TimeSpan RefreshDelay = TimeSpan.FromSeconds(0.25);

    private readonly Dictionary<EntityUid, TimeSpan> _refreshAt = new();
    private readonly List<EntityUid> _refreshDue = new();

    private void InitializeHorizon()
    {
        SubscribeLocalEvent<IdCardComponent, EntGotInsertedIntoContainerMessage>(OnIdInserted);
        SubscribeLocalEvent<IdCardComponent, EntGotRemovedFromContainerMessage>(OnIdRemoved);
    }

    private void OnIdInserted(Entity<IdCardComponent> ent, ref EntGotInsertedIntoContainerMessage args)
    {
        QueueRefresh(args.Container);
    }

    private void OnIdRemoved(Entity<IdCardComponent> ent, ref EntGotRemovedFromContainerMessage args)
    {
        QueueRefresh(args.Container);
    }

    private void QueueRefresh(BaseContainer container)
    {
        if (container.ID == PdaComponent.PdaIdSlotId)
            _refreshAt[container.Owner] = _timing.CurTime + RefreshDelay;
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_refreshAt.Count == 0)
            return;

        _refreshDue.Clear();
        foreach (var (loader, at) in _refreshAt)
        {
            if (_timing.CurTime >= at)
                _refreshDue.Add(loader);
        }

        foreach (var loader in _refreshDue)
        {
            _refreshAt.Remove(loader);

            if (TryComp<CartridgeLoaderComponent>(loader, out var comp)
                && TryComp<CrewManifestCartridgeComponent>(comp.ActiveProgram, out var cartridge))
            {
                UpdateUiState(comp.ActiveProgram.Value, loader, cartridge);
            }
        }
    }
}
