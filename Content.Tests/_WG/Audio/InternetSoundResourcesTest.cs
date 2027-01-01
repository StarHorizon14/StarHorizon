using System;
using System.Runtime.CompilerServices;
using System.IO;
using Robust.Shared.Utility;
using Content.Shared._WG.Audio.InternetSound;
using Moq;
using NUnit.Framework;
using Robust.Shared.ContentPack;

namespace Content.Tests._WG.Audio;

[TestFixture]
public sealed class InternetSoundResourcesTest
{
    [Test]
    public void RegistryDoesNotKeepDiscardedResourceManagersAlive()
    {
        var manager = new Mock<IResourceManager>().Object;
        var mounted = InternetSoundResources.For(manager);
        var reused = InternetSoundResources.For(manager);
        Assert.That(reused, Is.SameAs(mounted),
            "A live manager must keep a single store.");
        var discarded = CreateDiscardedManager();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.That(discarded.IsAlive, Is.False, "The static registry must not retain discarded test instances.");
        GC.KeepAlive(manager);
    }

    [Test]
    public void StoreNeverMountsItselfAndServesFiles()
    {
        var manager = new Mock<IResourceManager>();
        var root = InternetSoundResources.For(manager.Object);
        root.Store(123, new byte[] { 1, 2, 3 });
        manager.Verify(x => x.AddRoot(It.IsAny<ResPath>(), It.IsAny<IContentRoot>()), Times.Never,
            "The client sandbox rejects content that mounts roots; only the server may.");
        Assert.That(typeof(IContentRoot).IsAssignableFrom(typeof(InternetSoundResources)), Is.False,
            "The client sandbox rejects content that implements IContentRoot.");
        Assert.That(root.FileExists(manager.Object, new ResPath(InternetSoundResources.PathFor(123))), Is.True);
        Assert.That(root.FileExists(manager.Object, new ResPath(InternetSoundResources.PathFor(124))), Is.False);
        IContentRoot mounted = root.Root;
        var path = new ResPath("123.ogg");
        Assert.That(mounted.FileExists(path), Is.True);
        Assert.That(mounted.FindFiles(ResPath.Self), Does.Contain(path));
        Assert.That(mounted.GetRelativeFilePaths(), Does.Contain("123.ogg"));
        Assert.That(mounted.TryGetFile(path, out var stream), Is.True);
        using (stream)
        using (var output = new MemoryStream())
        {
            stream.CopyTo(output);
            Assert.That(output.ToArray(), Is.EqualTo(new byte[] { 1, 2, 3 }));
        }
        root.Clear();
        Assert.That(mounted.FileExists(path), Is.False);
        GC.KeepAlive(manager);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference CreateDiscardedManager()
    {
        var manager = new Mock<IResourceManager>().Object;
        InternetSoundResources.For(manager);
        return new WeakReference(manager);
    }
}
