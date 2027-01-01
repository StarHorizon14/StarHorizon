using Content.Server._Horizon.Language;
using Content.Shared._Horizon.Language;
using Content.Shared.Chat;
using Robust.Shared.Utility;

namespace Content.Server.Chat.Systems;

public sealed partial class ChatSystem
{
    /// <summary>
    /// Plays someone's words from a speaker as a whisper, as they were said. The speaker's own accent doesn't touch them,
    /// and it isn't speech: no microphone, recorder or radio picks it up, so a played line can't be sent on.
    /// </summary>
    public void WgPlayLine(EntityUid speaker, string name, string words, LanguagePrototype language)
    {
        name = FormattedMessage.EscapeText(name);
        var spoken = language.LanguageType as Generic;
        var foreign = spoken == null ? words : _language.ObfuscateMessage(speaker, words, spoken.Replacement, spoken.ObfuscateSyllables);
        foreach (var (session, data) in GetRecipients(speaker, WhisperMuffledRange))
        {
            if (session.AttachedEntity is not { Valid: true } listener
                || MessageRangeCheck(session, data, ChatTransmitRange.GhostRangeLimitNoAdminCheck) != MessageRangeCheckResult.Full)
                continue;

            var heard = _language.CanUnderstand(listener, language.ID) ? words : foreign;
            var clear = data.Range <= WhisperClearRange;
            if (!clear)
                heard = ObfuscateMessageReadability(heard, 0.2f);

            var said = FormattedMessage.EscapeText(heard);
            if (spoken?.Color is { } color)
                said = $"[color={color.ToHex()}]{said}[/color]";

            var wrapped = clear || _examineSystem.InRangeUnOccluded(speaker, listener, WhisperMuffledRange)
                ? Loc.GetString("chat-manager-entity-whisper-wrap-message", ("entityName", name), ("message", said))
                : Loc.GetString("chat-manager-entity-whisper-unknown-wrap-message", ("message", said));
            _chatManager.ChatMessageToOne(ChatChannel.Whisper, heard, wrapped, speaker, false, session.Channel);
        }
    }
}
