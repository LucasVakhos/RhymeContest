using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.Services.Voting;

namespace RhymeContest.Module.Services.Live;

public class LiveVoteStreamService
{
    private readonly IObjectSpaceFactory objectSpaceFactory;
    private readonly DeltaLeaderboardCache deltaCache;

    public LiveVoteStreamService(
        IObjectSpaceFactory objectSpaceFactory,
        DeltaLeaderboardCache deltaCache)
    {
        this.objectSpaceFactory = objectSpaceFactory;
        this.deltaCache = deltaCache;
    }

    public int GetLiveScore(int entryId)
    {
        return deltaCache.GetScore(entryId);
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
                Score = deltaCache.GetScore(entry.ID)
            });
        }

        return rows
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.EntryId)
            .Take(take)
            .ToArray();
    }

    public void Invalidate(int entryId)
    {
        deltaCache.Invalidate(entryId);
    }
}
