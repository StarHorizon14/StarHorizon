using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Content.Server._Horizon.Preferences;
using NUnit.Framework;
using Robust.Shared.Network;

namespace Content.Tests.Server._Horizon;

[TestFixture, TestOf(typeof(UserSaveQueue))]
public sealed class UserSaveQueueTest
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    [Test]
    public async Task SavesOfOneUserDontOverlap()
    {
        var queue = new UserSaveQueue();
        var user = new NetUserId(Guid.NewGuid());
        var order = new List<int>();
        var gate = new TaskCompletionSource();

        var first = queue.Enqueue(user, async () =>
        {
            await gate.Task;
            order.Add(1);
        });
        var second = queue.Enqueue(user, () =>
        {
            order.Add(2);
            return Task.CompletedTask;
        });

        Assert.That(order, Is.Empty);
        Assert.That(queue.WaitAllPending().IsCompleted, Is.False);

        // Another user doesn't wait for them.
        Assert.That(queue.Enqueue(new NetUserId(Guid.NewGuid()), () => Task.CompletedTask).IsCompletedSuccessfully);

        gate.SetResult();
        await Task.WhenAll(first, second).WaitAsync(Timeout);

        Assert.That(order, Is.EqualTo(new[] { 1, 2 }));
        Assert.That(queue.WaitPending(user).IsCompleted);
    }

    [Test]
    public async Task FailedSaveDoesntBlockTheNext()
    {
        var queue = new UserSaveQueue();
        var user = new NetUserId(Guid.NewGuid());
        var gate = new TaskCompletionSource();
        var saved = false;

        var first = queue.Enqueue(user, () => gate.Task);
        var second = queue.Enqueue(user, () =>
        {
            saved = true;
            return Task.CompletedTask;
        });

        gate.SetException(new InvalidOperationException());

        Assert.ThrowsAsync<InvalidOperationException>(() => first.WaitAsync(Timeout));
        await second.WaitAsync(Timeout);
        Assert.That(saved);
    }
}
