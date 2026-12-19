using Content.Shared.Interaction;
using Content.Shared.Popups;
using Content.Shared.Storage.Components;
using Content.Shared.Tools.Components;

namespace Content.Shared._WG.Lathe;

/// <summary>Every way into a silo; only what the whitelist accepts goes in.</summary>
public abstract partial class SharedFabricationSiloSystem
{
    [Dependency] private SharedPopupSystem _popups = default!;

    private void InitializeFilling()
    {
        SubscribeLocalEvent<FabricationSiloComponent, InteractUsingEvent>(OnInteractUsing);
        SubscribeLocalEvent<FabricationSiloComponent, GetDumpableVerbEvent>(OnGetDumpableVerb);
        SubscribeLocalEvent<FabricationSiloComponent, DumpEvent>(OnDump);
    }

    /// <summary>
    /// Refreshes every machine linked to a silo.
    /// </summary>
    protected void RefreshClients(FabricationSiloComponent comp)
    {
        foreach (var uid in comp.Clients)
        {
            RefreshClient(uid);
        }
    }

    private void OnInteractUsing(Entity<FabricationSiloComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = TryInsertPart(ent, args.User, args.Used);
    }

    /// <summary>
    /// Stores an accepted part used on a parts silo.
    /// </summary>
    private bool TryInsertPart(Entity<FabricationSiloComponent> ent, EntityUid user, EntityUid used)
    {
        // Tools work the machine itself.
        if (ent.Comp.Parts is not { } parts || HasComp<ToolComponent>(used))
            return false;

        if (!IsAcceptedPart(used))
        {
            // Storages load through the dump verb instead.
            if (!HasComp<DumpableComponent>(used))
                _popups.PopupClient(Loc.GetString("fabrication-silo-part-rejected"), ent, user);
            return false;
        }

        if (parts.ContainedEntities.Count >= ent.Comp.MaxParts)
        {
            _popups.PopupClient(Loc.GetString("fabrication-silo-full"), ent, user);
            return true;
        }

        if (!_container.Insert(used, parts))
        {
            _popups.PopupClient(Loc.GetString("fabrication-silo-insertion-failed"), ent, user);
            return false;
        }

        RefreshClients(ent.Comp);
        return true;
    }

    private void OnGetDumpableVerb(Entity<FabricationSiloComponent> ent, ref GetDumpableVerbEvent args)
    {
        if (ent.Comp.Kind == FabricationSiloKind.Parts)
            args.Verb = Loc.GetString("fabrication-silo-dump-verb", ("silo", ent.Owner));
    }

    /// <summary>
    /// Loads the accepted parts from a dumped storage; everything else stays in it.
    /// </summary>
    private void OnDump(Entity<FabricationSiloComponent> ent, ref DumpEvent args)
    {
        if (args.Handled || ent.Comp.Parts is not { } parts)
            return;

        args.Handled = true;
        var inserted = false;
        var refused = false;
        var full = false;
        foreach (var item in args.DumpQueue)
        {
            if (!IsAcceptedPart(item))
            {
                refused = true;
                continue;
            }

            if (parts.ContainedEntities.Count >= ent.Comp.MaxParts)
            {
                full = true;
                break;
            }

            inserted |= _container.Insert(item, parts);
        }

        if (inserted)
        {
            args.PlaySound = true;
            RefreshClients(ent.Comp);
        }

        if (full)
            _popups.PopupClient(Loc.GetString("fabrication-silo-full"), ent, args.User);
        else if (refused)
            _popups.PopupClient(Loc.GetString("fabrication-silo-parts-left"), ent, args.User);
    }
}
