namespace Content.Shared.Chat;

// StarHorizon: moved from Content.Server ChatSystem, Wolfmed picks the range from Shared.
/// <summary>
///     Controls transmission of chat.
/// </summary>
public enum ChatTransmitRange : byte
{
    /// Acts normal, ghosts can hear across the map, etc.
    Normal,
    /// Normal but ghosts are still range-limited.
    GhostRangeLimit,
    /// Hidden from the chat window.
    HideChat,
    /// Ghosts can't hear or see it at all. Regular players can if in-range.
    NoGhosts,
    /// Frontier: Normal, ghosts are still range-limited, and won't spam admins
    GhostRangeLimitNoAdminCheck,
}
