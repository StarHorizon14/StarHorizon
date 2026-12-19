using Content.Server.Power.EntitySystems;
using Content.Shared._Horizon._Fractions.AnCo.Cryptominer;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.DeviceLinking;
using Content.Shared.Examine;

namespace Content.Server._Horizon._Fractions.AnCo.Cryptominer;

/// <summary>
/// Handles the cryptominer hub: accepts credits from linked miners and writes them
/// onto the disk inserted into the hub.
/// </summary>
public sealed class CryptominerHubSystem : EntitySystem
{
    [Dependency] private readonly PowerReceiverSystem _power = default!;
    [Dependency] private readonly ItemSlotsSystem _itemSlots = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<CryptominerHubComponent, ExaminedEvent>(OnExamined);
    }

    /// <summary>
    /// Tries to write <paramref name="amount"/> credits onto the hub's disk.
    /// Returns how many credits were actually accepted.
    /// </summary>
    public int TryDeposit(EntityUid hub, int amount)
    {
        if (amount <= 0 || !HasComp<CryptominerHubComponent>(hub))
            return 0;

        if (!_power.IsPowered(hub))
            return 0;

        var disk = _itemSlots.GetItemOrNull(hub, CryptominerHubComponent.DiskSlot);
        if (disk == null || !TryComp<CryptominerDiskComponent>(disk, out var diskComp))
            return 0;

        var accepted = Math.Min(amount, Math.Max(0, diskComp.MaxCredits - diskComp.StoredCredits));
        if (accepted <= 0)
            return 0;

        diskComp.StoredCredits += accepted;
        Dirty(disk.Value, diskComp);
        return accepted;
    }

    private void OnExamined(EntityUid uid, CryptominerHubComponent hub, ExaminedEvent args)
    {
        if (!args.IsInDetailsRange)
            return;

        var miners = 0;
        if (TryComp<DeviceLinkSinkComponent>(uid, out var sink))
        {
            foreach (var source in sink.LinkedSources)
            {
                if (HasComp<AnCoCryptominerComponent>(source))
                    miners++;
            }
        }

        args.PushMarkup(Loc.GetString("cryptominer-hub-examine-miners", ("count", miners)));

        var disk = _itemSlots.GetItemOrNull(uid, CryptominerHubComponent.DiskSlot);
        if (disk == null || !TryComp<CryptominerDiskComponent>(disk, out var diskComp))
        {
            args.PushMarkup(Loc.GetString("cryptominer-hub-examine-no-disk"));
            return;
        }

        args.PushMarkup(Loc.GetString("cryptominer-hub-examine-disk",
            ("stored", diskComp.StoredCredits),
            ("max", diskComp.MaxCredits)));
    }
}
