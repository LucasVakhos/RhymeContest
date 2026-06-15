using System.Collections.Concurrent;

namespace RhymeContest.Blazor.Server.Services.Production;

public class VoteGuard
{
    private readonly ConcurrentDictionary<string, DateTime> lastVotes = new();

    public bool Allow(string userKey, TimeSpan? minInterval = null)
    {
        minInterval ??= TimeSpan.FromSeconds(2);
        var now = DateTime.UtcNow;
        var previous = lastVotes.GetOrAdd(userKey, now);

        if (previous != now && now - previous < minInterval.Value)
            return false;

        lastVotes[userKey] = now;
        return true;
    }
}
