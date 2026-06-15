using Microsoft.Extensions.Caching.Memory;

namespace RhymeContest.Blazor.Server.Services.Production;

public class LeaderboardCache
{
    private readonly IMemoryCache cache;

    public LeaderboardCache(IMemoryCache cache)
    {
        this.cache = cache;
    }

    public List<LeaderboardItem> GetOrCreate(int contestId, Func<List<LeaderboardItem>> factory)
    {
        return cache.GetOrCreate($"rc_live_leaderboard_{contestId}", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
            return factory();
        }) ?? new List<LeaderboardItem>();
    }

    public void Remove(int contestId)
    {
        cache.Remove($"rc_live_leaderboard_{contestId}");
    }
}
