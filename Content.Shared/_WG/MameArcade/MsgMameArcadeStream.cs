using Lidgren.Network;
using Robust.Shared.Network;
using Robust.Shared.Serialization;

namespace Content.Shared._WG.MameArcade;

public enum MameArcadeStreamKind : byte
{
    /// <summary>The game's sound, for players near the cabinet.</summary>
    Audio,

    /// <summary>The game's screen, for players watching it.</summary>
    Video,
}

/// <summary>
/// A packet of the cabinet's sound or picture, from the player whose game it is, through the server to the people
/// near it or watching. The server only checks the sender and the rate; the packets are opaque to it.
/// </summary>
public sealed class MsgMameArcadeStream : NetMessage
{
    // WG-PORT(Engine): this engine has no per-message sequence channel, so everything here shares one ordered
    // channel and a large picture can hold up inputs.

    public override MsgGroups MsgGroup => MsgGroups.Command;
    public override NetDeliveryMethod DeliveryMethod => NetDeliveryMethod.ReliableOrdered;

    public NetEntity Cabinet;
    public MameArcadeStreamKind Kind;
    public byte[] Data = Array.Empty<byte>();

    public override void ReadFromBuffer(NetIncomingMessage buffer, IRobustSerializer serializer)
    {
        Cabinet = new NetEntity(buffer.ReadInt32());
        Kind = (MameArcadeStreamKind) buffer.ReadByte();
        var length = buffer.ReadInt32();
        if (length is < 0 or > MameArcadeProtocol.MaxStreamPacket)
        {
            Data = Array.Empty<byte>();
            return;
        }

        Data = buffer.ReadBytes(length);
    }

    public override void WriteToBuffer(NetOutgoingMessage buffer, IRobustSerializer serializer)
    {
        buffer.Write(Cabinet.Id);
        buffer.Write((byte) Kind);
        buffer.Write(Data.Length);
        buffer.Write(Data);
    }
}
