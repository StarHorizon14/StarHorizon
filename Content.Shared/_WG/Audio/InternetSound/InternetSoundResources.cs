using Robust.Shared.ContentPack;
using Robust.Shared.Utility;

namespace Content.Shared._WG.Audio.InternetSound;

/// <summary>
/// In-memory store of the active internet sounds on the server and clients. Each downloaded track has
/// an ordinary resource path, usable by positional PA playback and by replay recordings.
/// </summary>
/// <remarks>
/// The client sandbox forbids content from implementing <see cref="IContentRoot"/> or calling
/// <see cref="IResourceManager.AddRoot"/>, so this never mounts itself. The server mounts <see cref="Root"/>,
/// and the client puts decoded audio in its resource cache whenever <see cref="Stored"/> is raised.
/// There is one store per resource manager; the static registry only holds weak references.
/// </remarks>
public sealed class InternetSoundResources
{
    /// <summary>
    /// Where the sounds appear to live. Nothing ships under this path, so it can't shadow a real resource.
    /// </summary>
    public static readonly ResPath Prefix = ResPath.Root / "WGInternetSound";

    private static readonly List<WeakReference<InternetSoundResources>> Registry = new();

    private readonly WeakReference<IResourceManager> _owner;

    private readonly MemoryContentRoot _root = new();

    /// <summary>The files themselves, for the server to mount at <see cref="Prefix"/>.</summary>
    public MemoryContentRoot Root => _root;

    /// <summary>Set by the server once <see cref="Root"/> is mounted, since roots can't be removed again.</summary>
    public bool Mounted;

    private InternetSoundResources(IResourceManager resources)
    {
        _owner = new WeakReference<IResourceManager>(resources);
    }

    /// <summary>
    /// The store for this resource manager, created on first use.
    /// </summary>
    public static InternetSoundResources For(IResourceManager resources)
    {
        lock (Registry)
        {
            for (var i = Registry.Count - 1; i >= 0; i--)
            {
                if (!Registry[i].TryGetTarget(out var existing) || !existing._owner.TryGetTarget(out var owner))
                {
                    Registry.RemoveAt(i);
                    continue;
                }

                if (ReferenceEquals(owner, resources))
                    return existing;
            }

            var created = new InternetSoundResources(resources);
            Registry.Add(new WeakReference<InternetSoundResources>(created));
            return created;
        }
    }

    /// <summary>
    /// Full path of the sound with this id. Ids are never reused, because the server caches audio length
    /// by filename forever and would hand a later track the wrong duration.
    /// </summary>
    public static string PathFor(int id)
    {
        return (Prefix / $"{id}.ogg").ToString();
    }

    private static ResPath RelativeFor(int id)
    {
        return new ResPath($"{id}.ogg");
    }

    /// <summary>Raised with a track's id and bytes as it is stored.</summary>
    public event Action<int, byte[]>? Stored;

    public IEnumerable<InternetSoundReplayAsset> ReplayAssets()
    {
        foreach (var (path, bytes) in _root.GetAllFiles())
        {
            if (int.TryParse(path.FilenameWithoutExtension, out var id))
                yield return new InternetSoundReplayAsset(id, bytes);
        }
    }

    public void Store(int id, byte[] audio)
    {
        _root.AddOrUpdateFile(RelativeFor(id), audio);
        Stored?.Invoke(id, audio);
    }

    public bool Has(int id)
    {
        return _root.FileExists(RelativeFor(id));
    }

    /// <summary>
    /// True if this path can be played: either a stored internet sound or an ordinary content file.
    /// </summary>
    public bool FileExists(IResourceManager resources, ResPath path)
    {
        return path.TryRelativeTo(Prefix, out var relative)
            ? _root.FileExists(relative.Value)
            : resources.ContentFileExists(path);
    }

    public void Remove(int id)
    {
        _root.RemoveFile(RelativeFor(id));
    }

    public IEnumerable<int> StoredIds()
    {
        foreach (var path in _root.GetAllFiles())
        {
            if (int.TryParse(path.relPath.FilenameWithoutExtension, out var id))
                yield return id;
        }
    }

    public void Clear()
    {
        _root.Clear();
    }
}
