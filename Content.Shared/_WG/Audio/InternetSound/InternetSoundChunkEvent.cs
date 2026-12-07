using Robust.Shared.Serialization;

namespace Content.Shared._WG.Audio.InternetSound;

/// <summary>
/// StarHorizon: one piece of an internet sound on its way to a client. Wolfgate streams the payload through the
/// engine's ITransferManager, which this engine version doesn't have, so the server sends it as ordered network
/// events instead: the same bytes, header first, cut into pieces. <see cref="End"/> closes the transfer, and
/// <see cref="Complete"/> says whether every byte was sent or the server gave up part way.
/// </summary>
[Serializable, NetSerializable]
public sealed class InternetSoundChunkEvent(int transfer, byte[] data, bool end, bool complete) : EntityEventArgs
{
    public readonly int Transfer = transfer;
    public readonly byte[] Data = data;
    public readonly bool End = end;
    public readonly bool Complete = complete;
}
