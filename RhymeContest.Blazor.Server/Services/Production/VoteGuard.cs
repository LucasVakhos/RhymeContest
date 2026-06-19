using System.Collections.Concurrent;

namespace RhymeContest.Blazor.Server.Services.Production;

/// <summary>
/// Лёгкая защита от повторного клика/спама. Это не источник истины,
/// а только быстрый pre-flight guard. Истина — уникальные индексы БД + RhymeContestVotingService.
/// </summary>
public sealed class VoteGuard
{
    private readonly ConcurrentDictionary<string, DateTime> lastVotes = new();

    public bool Allow(string? userKey, TimeSpan? minInterval = null)
    {
        if (string.IsNullOrWhiteSpace(userKey))
            return false;

        minInterval ??= TimeSpan.FromSeconds(2);
        var now = DateTime.UtcNow;
        var accepted = false;

        lastVotes.AddOrUpdate(
            userKey,
            _ =>
            {
                accepted = true;
                return now;
            },
            (_, previous) =>
            {
                if (now - previous < minInterval.Value)
                {
                    accepted = false;
                    return previous;
                }

                accepted = true;
                return now;
            });

        return accepted;
    }
}
