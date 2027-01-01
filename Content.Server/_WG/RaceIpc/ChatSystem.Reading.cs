using Content.Shared.Chat;
using Content.Shared.Database;
using Robust.Shared.Utility;

namespace Content.Server.Chat.Systems;

public sealed partial class ChatSystem
{
    /// <summary>
    /// Says a machine's own line to everyone in earshot, in any language they know. It is wrapped with an icon tag,
    /// which typed text never keeps, so no player can write one. It isn't speech: radios, recorders and lines don't
    /// pick it up, and an accent doesn't touch it.
    /// </summary>
    public void WgSayReading(EntityUid source, string text)
    {
        var nameEv = new TransformSpeakerNameEvent(source, Name(source));
        RaiseLocalEvent(source, nameEv);

        var wrapped = Loc.GetString("wg-ipc-reading-wrap",
            ("name", FormattedMessage.EscapeText(nameEv.VoiceName)),
            ("text", FormattedMessage.EscapeText(text)));

        foreach (var (session, data) in GetRecipients(source, VoiceRange))
        {
            if (session.AttachedEntity is not { Valid: true })
                continue;

            var hide = MessageRangeCheck(session, data, ChatTransmitRange.GhostRangeLimit) != MessageRangeCheckResult.Full;
            _chatManager.ChatMessageToOne(ChatChannel.Local, text, wrapped, source, hide, session.Channel);
        }

        _replay.RecordServerMessage(new ChatMessage(ChatChannel.Local, text, wrapped, GetNetEntity(source), null));
        _adminLogger.Add(LogType.Chat, LogImpact.Low, $"Machine reading from {ToPrettyString(source):user}: {text}");
    }
}
