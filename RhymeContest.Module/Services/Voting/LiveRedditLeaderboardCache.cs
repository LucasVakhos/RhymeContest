using System.Collections.Concurrent;

namespace RhymeContest.Module.Services.Voting;

public sealed class LiveRedditLeaderboardCache
{
    private readonly ConcurrentDictionary<int, DateTime> dirtyEntries = new();

    public void MarkDirty(int entryId)
    {
        dirtyEntries[entryId] = DateTime.UtcNow;
    }

    public IReadOnlyList<int> FlushDirty()
    {
        var keys = dirtyEntries.Keys.ToArray();

        foreach (var key in keys)
            dirtyEntries.TryRemove(key, out _);

        return keys;
    }
}
