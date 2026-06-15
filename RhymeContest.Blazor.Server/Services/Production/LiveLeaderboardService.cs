using System.Collections.Concurrent;

namespace RhymeContest.Blazor.Server.Services.Production;

public class LiveLeaderboardService
{
    private readonly ConcurrentDictionary<int, ConcurrentDictionary<int, LeaderboardItem>> boards = new();
    private readonly LeaderboardCache cache;

    public LiveLeaderboardService(LeaderboardCache cache)
    {
        this.cache = cache;
    }

    public List<LeaderboardItem> GetBoard(int contestId)
    {
        return cache.GetOrCreate(contestId, () => Snapshot(contestId));
    }

    public List<LeaderboardItem> ApplyVote(int contestId, int entryId, int score, string? entryNumber = null, string? title = null)
    {
        var board = boards.GetOrAdd(contestId, _ => new ConcurrentDictionary<int, LeaderboardItem>());
        var item = board.GetOrAdd(entryId, id => new LeaderboardItem
        {
            EntryId = id,
            EntryNumber = entryNumber ?? id.ToString("000"),
            Title = title ?? $"Работа {id:000}"
        });

        lock (item)
        {
            item.Score += score;
            item.VoteCount += 1;
            if (!string.IsNullOrWhiteSpace(entryNumber)) item.EntryNumber = entryNumber;
            if (!string.IsNullOrWhiteSpace(title)) item.Title = title;
        }

        cache.Remove(contestId);
        return Snapshot(contestId);
    }

    private List<LeaderboardItem> Snapshot(int contestId)
    {
        if (!boards.TryGetValue(contestId, out var board))
            return new List<LeaderboardItem>();

        var list = board.Values
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.EntryNumber)
            .Select((x, i) => new LeaderboardItem
            {
                EntryId = x.EntryId,
                EntryNumber = x.EntryNumber,
                Title = x.Title,
                Score = x.Score,
                VoteCount = x.VoteCount,
                Place = i + 1
            })
            .ToList();
        return list;
    }
}
