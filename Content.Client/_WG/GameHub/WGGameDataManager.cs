using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Content.Shared._WG.GameHub;
using Robust.Shared.Asynchronous;
using Robust.Shared.ContentPack;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Client._WG.GameHub;

public enum WGGameDataStatus : byte
{
    Unknown,
    Missing,
    Downloading,
    Ready,
    Failed,
}

/// <summary>Receives game data from the server and keeps it in the player's user data between sessions.</summary>
public sealed partial class WGGameDataManager
{
    private static readonly ResPath Folder = new("/wolfgate_games");

    [Dependency] private ILogManager _log = default!;
    [Dependency] private IClientNetManager _net = default!;
    [Dependency] private IPrototypeManager _protos = default!;
    [Dependency] private IResourceManager _resources = default!;
    [Dependency] private ITaskManager _task = default!;

    private readonly Dictionary<string, Entry> _entries = new();
    private ISawmill _sawmill = default!;

    // The download coming in from the server: one at a time, its chunks put back in order.
    private Download? _download;
    private readonly Dictionary<int, byte[]> _early = new();
    private int _next;

    public void Initialize()
    {
        _sawmill = _log.GetSawmill("gamehub");
        _net.RegisterNetMessage<MsgWGGameChunk>(OnChunk);
        _net.RegisterNetMessage<MsgWGGameData>(OnMessage);
    }

    /// <summary>Asks the server what the current data for a game is.</summary>
    public void RequestManifest(string game)
    {
        _net.ClientSendMessage(new MsgWGGameData { Kind = WGGameDataMessage.ManifestRequest, Game = game });
    }

    /// <summary>Asks the server to stream a game's data.</summary>
    public void RequestDownload(string game)
    {
        BeginDownload(game);
        _net.ClientSendMessage(new MsgWGGameData { Kind = WGGameDataMessage.DownloadRequest, Game = game });
    }

    private void OnMessage(MsgWGGameData message)
    {
        switch (message.Kind)
        {
            case WGGameDataMessage.Manifest:
                SetManifest(message.Game, message.Size, message.Version);
                break;
            case WGGameDataMessage.DownloadFailed:
                SetFailed(message.Game);
                break;
        }
    }

    public WGGameDataStatus GetStatus(string game) => GetEntry(game).Status;

    public (long Received, long Total) GetProgress(string game)
    {
        var entry = GetEntry(game);
        return (Interlocked.Read(ref entry.Received), entry.Total);
    }

    /// <summary>The server said what the current data is; decides whether this client has it.</summary>
    public void SetManifest(string game, long size, string version)
    {
        var entry = GetEntry(game);
        entry.Total = size;
        entry.Version = version;

        if (entry.Status == WGGameDataStatus.Downloading)
            return;

        entry.Status = HasVersion(game, size, version) ? WGGameDataStatus.Ready : WGGameDataStatus.Missing;
    }

    public void BeginDownload(string game)
    {
        Abort();
        _resources.UserData.CreateDir(Folder);

        var entry = GetEntry(game);
        entry.Status = WGGameDataStatus.Downloading;
        Interlocked.Exchange(ref entry.Received, 0);
    }

    public void SetFailed(string game)
    {
        if (_download?.Game == game)
            Abort();

        GetEntry(game).Status = WGGameDataStatus.Failed;
    }

    /// <summary>Opens a downloaded game's data. Only call when its status is Ready.</summary>
    public Stream OpenData(string game)
    {
        return _resources.UserData.OpenRead(DataPath(game));
    }

    private Entry GetEntry(string game)
    {
        lock (_entries)
        {
            if (!_entries.TryGetValue(game, out var entry))
                _entries[game] = entry = new Entry();

            return entry;
        }
    }

    private ResPath DataPath(string game)
    {
        return Folder / _protos.Index<WGGamePrototype>(game).DataFile;
    }

    private bool HasVersion(string game, long size, string version)
    {
        var data = _resources.UserData;
        var path = DataPath(game);
        if (!data.Exists(path) || !data.TryReadAllText(VersionPath(path), out var stored))
            return false;

        using var file = data.OpenRead(path);
        return file.Length == size && stored == version;
    }

    private static ResPath VersionPath(ResPath data) => data.WithName(string.Concat(data.Filename, ".version"));

    private void OnChunk(MsgWGGameChunk message)
    {
        // Left over from a download that was given up on.
        if (GetEntry(message.Game).Status != WGGameDataStatus.Downloading || message.Index < _next)
            return;

        _early[message.Index] = message.Data;
        try
        {
            while (_early.Remove(_next, out var data))
            {
                if (_next++ == 0)
                {
                    if (data.Length is <= 4 or > WGGameHubProtocol.MaxHeaderBytes + 4)
                        throw new IOException("Bad game data header.");

                    _download = Open(data.AsSpan(4).ToArray());
                    continue;
                }

                if (_download is not { } download || !Write(download, data))
                    continue;

                Abort(); // closes the file before it is renamed
                Finish(download.Game, download.Part, download.Target, download.Version, download.Size);
                return;
            }
        }
        catch (Exception e)
        {
            _sawmill.Warning($"Game data download failed: {e.Message}");
            SetFailed(message.Game);
            Abort();
        }
    }

    // Closes the part file and forgets the chunk order.
    private void Abort()
    {
        _download?.File.Dispose();
        _download = null;
        _early.Clear();
        _next = 0;
    }

    private Download Open(byte[] header)
    {
        using var reader = new BinaryReader(new MemoryStream(header));
        var game = reader.ReadString();
        var size = reader.ReadInt64();
        var version = reader.ReadString();

        var entry = GetEntry(game);
        var target = DataPath(game);
        entry.Total = size;
        Interlocked.Exchange(ref entry.Received, 0);

        var part = target.WithName(string.Concat(target.Filename, ".part"));
        return new Download(game, size, version, part, target, _resources.UserData.OpenWrite(part));
    }

    /// <summary>Appends a piece of the file; true once all of it has arrived.</summary>
    private bool Write(Download download, ReadOnlySpan<byte> data)
    {
        var entry = GetEntry(download.Game);
        var received = Interlocked.Read(ref entry.Received) + data.Length;
        if (received > download.Size)
            throw new IOException("Game data is larger than the server said.");

        download.File.Write(data);
        Interlocked.Exchange(ref entry.Received, received);
        return received == download.Size;
    }

    /// <summary>Reads one game data stream through to the player's game folder.</summary>
    public async Task Receive(Stream source)
    {
        string? game = null;
        try
        {
            await using var stream = source;

            var lengthBytes = new byte[4];
            await stream.ReadExactlyAsync(lengthBytes);
            var headerLength = BitConverter.ToInt32(lengthBytes, 0);
            if (headerLength is <= 0 or > WGGameHubProtocol.MaxHeaderBytes)
                throw new IOException("Bad game data header.");

            var headerBytes = new byte[headerLength];
            await stream.ReadExactlyAsync(headerBytes);

            var download = Open(headerBytes);
            game = download.Game;
            var complete = false;
            await using (download.File)
            {
                var chunk = new byte[81920];
                int read;
                while ((read = await stream.ReadAsync(chunk)) > 0)
                {
                    complete = Write(download, chunk.AsSpan(0, read));
                }
            }

            if (!complete)
                throw new IOException("Game data ended early.");

            _task.RunOnMainThread(() => Finish(download.Game, download.Part, download.Target, download.Version, download.Size));
        }
        catch (Exception e)
        {
            var failed = game;
            _task.RunOnMainThread(() =>
            {
                _sawmill.Warning($"Game data download failed: {e.Message}");
                if (failed != null)
                    SetFailed(failed);
            });
        }
    }

    private void Finish(string game, ResPath part, ResPath target, string version, long size)
    {
        var data = _resources.UserData;
        if (data.Exists(target))
            data.Delete(target);

        data.Rename(part, target);
        data.WriteAllText(VersionPath(target), version);
        SetManifest(game, size, version);
        GetEntry(game).Status = WGGameDataStatus.Ready;
    }

    private sealed record Download(string Game, long Size, string Version, ResPath Part, ResPath Target, Stream File);

    private sealed class Entry
    {
        public WGGameDataStatus Status;
        public long Received;
        public long Total;
        public string? Version;
    }
}
