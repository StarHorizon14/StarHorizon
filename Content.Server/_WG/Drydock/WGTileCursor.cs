using System.Diagnostics.CodeAnalysis;
using Robust.Shared.Map;

namespace Content.Server._WG.Drydock;

/// <summary>
/// StarHorizon: engine v268's GetAllTiles is an IEnumerable where Wolfgate's is an enumerator with MoveNext(out tile),
/// so Drydock's loops walk this wrapper unchanged.
/// </summary>
public struct WGTileCursor(IEnumerable<TileRef> tiles)
{
    private IEnumerator<TileRef>? _enumerator = tiles.GetEnumerator();

    public bool MoveNext([NotNullWhen(true)] out TileRef? tile)
    {
        if (_enumerator != null && _enumerator.MoveNext())
        {
            tile = _enumerator.Current;
            return true;
        }

        tile = null;
        return false;
    }
}
