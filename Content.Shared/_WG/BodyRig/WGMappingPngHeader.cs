namespace Content.Shared._WG.BodyRig;

/// <summary>Reads a PNG's size from its IHDR chunk, so oversized images are refused before they are decoded.</summary>
public static class WGMappingPngHeader
{
    private static readonly byte[] Signature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    /// <summary>Width and height from the signature and the IHDR chunk that must follow it.</summary>
    public static bool TryReadSize(ReadOnlySpan<byte> data, out int width, out int height)
    {
        width = 0;
        height = 0;
        if (data.Length < 24)
            return false;

        for (var i = 0; i < Signature.Length; i++)
        {
            if (data[i] != Signature[i])
                return false;
        }

        if (ReadUInt32(data, 8) != 13 || data[12] != 'I' || data[13] != 'H' || data[14] != 'D' || data[15] != 'R')
            return false;

        var w = ReadUInt32(data, 16);
        var h = ReadUInt32(data, 20);
        if (w == 0 || h == 0 || w > int.MaxValue || h > int.MaxValue)
            return false;

        width = (int) w;
        height = (int) h;
        return true;
    }

    private static uint ReadUInt32(ReadOnlySpan<byte> data, int at)
    {
        return (uint) data[at] << 24 | (uint) data[at + 1] << 16 | (uint) data[at + 2] << 8 | data[at + 3];
    }
}
