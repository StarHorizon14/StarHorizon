namespace Content.Client._WG.Audio.InternetSound;

/// <summary>
/// StarHorizon: stands in for Wolfgate's ShipPaMeshSystem, which this fork doesn't have. Nothing plays over a PA, so
/// there are no PA voices to reset or audio paths to release.
/// </summary>
public sealed class WGInternetSoundNoPaMesh
{
    public void ResetReplayPosition()
    {
    }

    public void ReleasePath(string path)
    {
    }
}
