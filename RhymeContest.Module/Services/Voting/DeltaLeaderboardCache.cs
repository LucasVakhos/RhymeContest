using System.Collections.Concurrent;
using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Services.Voting;

public sealed class DeltaLeaderboardCache
{
    private readonly IObjectSpaceFactory objectSpaceFactory;
    private readonly ConcurrentDictionary<int, int> scores = new();
    private readonly ConcurrentDictionary<int, DateTime> touched = new();

    public DeltaLeaderboardCache(IObjectSpaceFactory objectSpaceFactory)
    {
        this.objectSpaceFactory = objectSpaceFactory;
    }

    public int GetScore(int entryId)
    {
        if (scores.TryGetValue(entryId, out var score))
            return score;

        var recalculated = RecalculateScore(entryId);
        scores[entryId] = recalculated;
        return recalculated;
    }

    public LeaderboardDelta ApplyDelta(int entryId, int contestId, int delta)
    {
        var oldScore = GetScore(entryId);
        var newScore = oldScore + delta;

        scores[entryId] = newScore;
        touched[entryId] = DateTime.UtcNow;

        return new LeaderboardDelta
        {
            EntryId = entryId,
            ContestId = contestId,
            OldScore = oldScore,
            NewScore = newScore,
            Delta = delta,
            ChangedAt = DateTime.UtcNow
        };
    }

    public void Invalidate(int entryId)
    {
        scores.TryRemove(entryId, out _);
        touched[entryId] = DateTime.UtcNow;
    }

    public IReadOnlyList<int> FlushTouched()
    {
        var keys = touched.Keys.ToArray();

        foreach (var key in keys)
            touched.TryRemove(key, out _);

        return keys;
    }

    private int RecalculateScore(int entryId)
    {
        using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(ContestEntry));

        var entry = objectSpace.GetObjectByKey<ContestEntry>(entryId);
        if (entry == null)
            return 0;

        var total = 0;

        foreach (var rating in entry.Ratings)
        {
            if (rating == null)
                continue;

            if (!rating.IsCounted || rating.IsPenalty)
                continue;

            total += rating.Score;
        }

        return total;
    }
}
