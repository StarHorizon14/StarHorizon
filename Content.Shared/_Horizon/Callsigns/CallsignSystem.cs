using Content.Shared.Administration.Logs;
using Content.Shared.Chat;
using Content.Shared.Database;
using Content.Shared.IdentityManagement;
using Content.Shared.Popups;
using Content.Shared.Verbs;

namespace Content.Shared._Horizon.Callsigns;

/// <summary>
/// Lets a player switch what others read when examining or hearing them between their name and their callsign. The
/// entity name, its identity, the ID card and records all keep the real name.
/// </summary>
public sealed partial class CallsignSystem : EntitySystem
{
    [Dependency] private ISharedAdminLogManager _adminLog = default!;
    [Dependency] private SharedPopupSystem _popup = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<CallsignComponent, GetVerbsEvent<Verb>>(OnGetVerbs);
        SubscribeLocalEvent<CallsignComponent, TransformSpeakerNameEvent>(OnSpeakerName);
    }

    /// <summary>Gives a character their callsign, hidden until they choose to show it. An empty one removes it.</summary>
    public void SetCallsign(EntityUid uid, string callsign)
    {
        if (string.IsNullOrWhiteSpace(callsign))
        {
            RemComp<CallsignComponent>(uid);
            return;
        }

        var comp = EnsureComp<CallsignComponent>(uid);
        comp.Callsign = callsign;
        comp.Shown = false;
        Dirty(uid, comp);
    }

    public void SetShown(Entity<CallsignComponent> ent, bool shown)
    {
        if (ent.Comp.Shown == shown)
            return;

        ent.Comp.Shown = shown;
        Dirty(ent);

        _adminLog.Add(LogType.Identity,
            LogImpact.Low,
            $"{ToPrettyString(ent.Owner):player} now shows their {(shown ? "callsign" : "name")} when examined and in chat (callsign: {ent.Comp.Callsign})");
    }

    /// <summary>
    /// The name to show someone examining this entity. A hidden face hides the callsign too, and viewers who see
    /// through identities get the real name next to it.
    /// </summary>
    public string ExamineName(EntityUid target, EntityUid viewer)
    {
        var name = Identity.Name(target, EntityManager, viewer);

        if (VisibleCallsign(target) is not { } callsign)
            return name;

        return Identity.CanSeeThroughIdentity(target, viewer, EntityManager)
            ? $"{name} ({callsign})"
            : callsign;
    }

    /// <summary>The name for chat messages that go by looks rather than voice, such as emotes.</summary>
    public string ChatName(EntityUid uid)
    {
        return VisibleCallsign(uid) ?? Identity.Name(uid, EntityManager);
    }

    /// <summary>The callsign as others read it, or null if it isn't shown or the face is hidden.</summary>
    private string? VisibleCallsign(EntityUid uid)
    {
        return TryComp<CallsignComponent>(uid, out var comp) && comp.Shown
            && Identity.Name(uid, EntityManager) == Name(uid)
            ? Format(comp)
            : null;
    }

    private string Format(CallsignComponent comp)
    {
        return Loc.GetString("horizon-callsign-examine", ("callsign", comp.Callsign));
    }

    private void OnSpeakerName(Entity<CallsignComponent> ent, ref TransformSpeakerNameEvent args)
    {
        // A voice already changed by a voice mask or the like stays changed, whichever handler runs first.
        if (ent.Comp.Shown && args.VoiceName == Name(ent))
            args.VoiceName = Format(ent.Comp);
    }

    private void OnGetVerbs(Entity<CallsignComponent> ent, ref GetVerbsEvent<Verb> args)
    {
        if (args.User != ent.Owner || !args.CanInteract)
            return;

        var show = !ent.Comp.Shown;
        args.Verbs.Add(new Verb
        {
            Text = Loc.GetString(show ? "horizon-callsign-verb-show" : "horizon-callsign-verb-hide"),
            Message = Loc.GetString(show ? "horizon-callsign-verb-show-message" : "horizon-callsign-verb-hide-message",
                ("callsign", ent.Comp.Callsign)),
            Act = () =>
            {
                SetShown(ent, show);
                _popup.PopupClient(
                    Loc.GetString(show ? "horizon-callsign-popup-shown" : "horizon-callsign-popup-hidden",
                        ("callsign", ent.Comp.Callsign)),
                    ent,
                    ent);
            },
            Priority = -1,
        });
    }
}
