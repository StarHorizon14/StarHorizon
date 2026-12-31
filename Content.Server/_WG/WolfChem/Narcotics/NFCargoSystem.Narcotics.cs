using Content.Server._NF.Cargo.Components;
using Content.Server._WG.WolfChem.Narcotics;
using Content.Server.Cargo.Components;
using Content.Shared._NF.Bank.Components;
using Content.Shared.Popups;
using Robust.Shared.Containers;
using Robust.Shared.Timing;

namespace Content.Server._NF.Cargo.Systems;

/// <summary>StarHorizon: Wolfgate hooks the base game's cargo pallets; the ones in use here are Frontier's.</summary>
public sealed partial class NFCargoSystem
{
    [Dependency] private WGNarcoticGoodsSystem _wgNarcoticGoods = default!;

    private (EntityUid Console, GameTick Tick) _wgNarcoticRefusal;

    /// <summary>What the sale just made holds back from its payout.</summary>
    private double _wgSaleCut;

    /// <summary>
    /// Whether a console on a grid with <see cref="WGRefusesNarcoticsComponent"/> turns this away because it, or
    /// anything packed inside it, holds narcotics. The buyer says so once per appraisal or sale.
    /// </summary>
    private bool WgRefusesNarcotics(EntityUid console, EntityUid grid, EntityUid ent)
    {
        if (!HasComp<WGRefusesNarcoticsComponent>(grid) || !WgHoldsNarcotics(ent))
            return false;

        if (_wgNarcoticRefusal != (console, _timing.CurTick))
        {
            _wgNarcoticRefusal = (console, _timing.CurTick);
            _popup.PopupEntity(Loc.GetString("wg-narcotics-buyer-refuses"), console, PopupType.MediumCaution);
        }

        return true;
    }

    private bool WgHoldsNarcotics(EntityUid ent)
    {
        foreach (var good in WgWithContents(new HashSet<EntityUid> { ent }))
        {
            if (_wgNarcoticGoods.StreetValue(good) > 0)
                return true;
        }

        return false;
    }

    /// <summary>Tells Wolfgate systems what a pallet sale holds; returns the credits they hold back from its payout.</summary>
    private double WgSaleCut(Entity<NFCargoPalletConsoleComponent> console, EntityUid grid, EntityUid seller, HashSet<EntityUid> goods)
    {
        var ev = new WGPalletSaleEvent(WgWithContents(goods), grid, console, seller, WgSaleModifier(console));
        RaiseLocalEvent(ref ev);
        return Math.Max(0, ev.Cut);
    }

    /// <summary>What a sale's handlers would hold back from this person if they sold now.</summary>
    private double WgAppraisalCut(Entity<NFCargoPalletConsoleComponent> console, EntityUid grid, EntityUid viewer, HashSet<EntityUid> goods)
    {
        if (goods.Count == 0)
            return 0;

        var ev = new WGPalletAppraisalEvent(WgWithContents(goods), grid, console, viewer, WgSaleModifier(console));
        RaiseLocalEvent(ref ev);
        return Math.Max(0, ev.Cut);
    }

    private double WgSaleModifier(EntityUid console)
    {
        return TryComp<MarketModifierComponent>(console, out var modifier) ? modifier.Mod : 1;
    }

    /// <summary>The goods and everything packed inside them.</summary>
    private HashSet<EntityUid> WgWithContents(HashSet<EntityUid> goods)
    {
        var all = new HashSet<EntityUid>();
        var open = new Stack<EntityUid>(goods);
        while (open.TryPop(out var uid))
        {
            if (!all.Add(uid) || !TryComp<ContainerManagerComponent>(uid, out var containers))
                continue;

            foreach (var container in containers.Containers.Values)
            {
                foreach (var contained in container.ContainedEntities)
                {
                    open.Push(contained);
                }
            }
        }

        return all;
    }
}
