using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Services.Voting;

public sealed class DeltaLeaderboardServiceXaf
{
    private readonly IObjectSpaceFactory objectSpaceFactory;
    private readonly DeltaLeaderboardCache cache;

    public DeltaLeaderboardServiceXaf(
        IObjectSpaceFactory objectSpaceFactory,
        DeltaLeaderboardCache cache)
    {
        this.objectSpaceFactory = objectSpaceFactory;
        this.cache = cache;
    }

    public LeaderboardDelta ApplyRatingChange(
        ContestEntry entry,
        ContestRating? previousRating,
        int newScore,
        bool newIsCounted)
    {
        var previousScore = 0;

        if (previousRating != null && previousRating.IsCounted && !previousRating.IsPenalty)
            previousScore = previousRating.Score;

        var nextScore = newIsCounted ? newScore : 0;
        var delta = nextScore - previousScore;

        var contestId = entry.Contest?.ID ?? 0;

        if (delta == 0)
        {
            var current = cache.GetScore(entry.ID);
            cache.Invalidate(entry.ID);

            return new LeaderboardDelta
            {
                EntryId = entry.ID,
                ContestId = contestId,
                OldScore = current,
                NewScore = current,
                Delta = 0
            };
        }

        return cache.ApplyDelta(entry.ID, contestId, delta);
    }

    public IReadOnlyList<LiveLeaderboardRow> GetTop(int contestId, int take = 20)
    {
        using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(ContestEntry));

        var rows = new List<LiveLeaderboardRow>();

        foreach (var entry in objectSpace.GetObjects<ContestEntry>())
        {
            if (entry == null || entry.Contest == null)
                continue;

            if (entry.Contest.ID != contestId)
                continue;

            rows.Add(new LiveLeaderboardRow
            {
                EntryId = entry.ID,
                ContestId = contestId,
                Title = $"Работа #{entry.ID}",
                AuthorName = entry.Author?.UserName ?? "Автор",
                Score = cache.GetScore(entry.ID)
            });
        }

        return rows
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.EntryId)
            .Take(take)
            .ToArray();
    }
}
