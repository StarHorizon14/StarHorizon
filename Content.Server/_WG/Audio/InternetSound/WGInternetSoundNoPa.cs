using Robust.Shared.Audio;

namespace Content.Server._WG.Audio.InternetSound;

/// <summary>
/// StarHorizon: stands in for Wolfgate's ShipPa systems, which this fork doesn't have. No ship has PA speakers, so
/// a play over a ship's PA is refused with the "no speakers" message and nothing is ever started on one.
/// </summary>
public sealed class WGInternetSoundNoPa
{
    /// <summary>How far ahead of now a track is scheduled to start, as ShipPa's playback policy has it.</summary>
    public const float StartLeadSeconds = 0.5f;

    public (int Online, int Total, bool Fallback) CountSpeakers(EntityUid grid) => (0, 0, false);

    public string GetShipName(EntityUid grid) => grid.ToString();

    public bool StartTrack(EntityUid grid, string key, SoundSpecifier sound, AudioParams? audioParams = null, string? message = null, Color? color = null) => false;

    public void StopAlarm(EntityUid grid, string key)
    {
    }

    public float GetMaximumSpeakerRange(EntityUid grid) => 0f;

    public void ClearAll()
    {
    }
}
