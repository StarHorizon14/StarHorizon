using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Content.Shared._WG.Audio.InternetSound;
using Robust.Shared.Network;

namespace Content.Server._WG.Audio.InternetSound;

/// <summary>
/// StarHorizon: a write-only stream that sends what is written to one client as <see cref="InternetSoundChunkEvent"/>s,
/// in place of the engine transfer stream Wolfgate uses. Writes may come from a worker thread; the events are raised on
/// the main thread, in order. Disposing it closes the transfer, as complete only if <see cref="MarkComplete"/> was called.
/// </summary>
internal sealed class InternetSoundChunkStream(Action<Action> onMainThread, Action<InternetSoundChunkEvent> send, int transfer) : Stream
{
    private bool _complete;
    private int _closed;

    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    /// <summary>Every byte has been written; the client may use the audio.</summary>
    public void MarkComplete() => _complete = true;

    public override void Write(byte[] buffer, int offset, int count)
    {
        if (count <= 0)
            return;

        var data = buffer.AsSpan(offset, count).ToArray();
        onMainThread(() => send(new InternetSoundChunkEvent(transfer, data, false, false)));
    }

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Write(buffer, offset, count);
        return Task.CompletedTask;
    }

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (buffer.Length > 0)
        {
            var data = buffer.ToArray();
            onMainThread(() => send(new InternetSoundChunkEvent(transfer, data, false, false)));
        }

        return ValueTask.CompletedTask;
    }

    protected override void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _closed, 1) == 0)
        {
            var complete = _complete;
            onMainThread(() => send(new InternetSoundChunkEvent(transfer, Array.Empty<byte>(), true, complete)));
        }

        base.Dispose(disposing);
    }

    public override void Flush()
    {
    }

    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
}
