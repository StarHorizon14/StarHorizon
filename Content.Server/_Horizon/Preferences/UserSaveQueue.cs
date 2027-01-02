using System.Linq;
using System.Threading.Tasks;
using Robust.Shared.Network;

namespace Content.Server._Horizon.Preferences;

/// <summary>
/// Runs database saves of the same user strictly one after another. Overlapping saves of one profile delete and
/// re-insert the same rows, which breaks unique indexes and loses the save.
/// </summary>
/// <remarks>
/// Not thread safe, must only be used from the main thread.
/// </remarks>
public sealed class UserSaveQueue
{
    // The last queued save of each user. These tasks never fault, errors only reach whoever queued the save.
    private readonly Dictionary<NetUserId, Task> _last = new();

    /// <summary>
    /// Runs the save after every save already queued for this user. Starts immediately if there are none.
    /// </summary>
    public async Task Enqueue(NetUserId userId, Func<Task> save)
    {
        var previous = WaitPending(userId);
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _last[userId] = done.Task;

        try
        {
            await previous;
            await save();
        }
        finally
        {
            if (_last.TryGetValue(userId, out var last) && last == done.Task)
                _last.Remove(userId);

            done.SetResult();
        }
    }

    /// <summary>
    /// Completes once all the saves queued so far for this user have finished, successfully or not.
    /// </summary>
    public Task WaitPending(NetUserId userId)
    {
        return _last.GetValueOrDefault(userId, Task.CompletedTask);
    }

    /// <summary>
    /// Completes once all the saves queued so far have finished, successfully or not.
    /// </summary>
    public Task WaitAllPending()
    {
        return Task.WhenAll(_last.Values.ToArray());
    }
}
