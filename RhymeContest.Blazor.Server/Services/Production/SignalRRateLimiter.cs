using System.Collections.Concurrent;

namespace RhymeContest.Blazor.Server.Services.Production;

public class SignalRRateLimiter
{
    private sealed class Bucket
    {
        public DateTime WindowStart { get; set; } = DateTime.UtcNow;
        public int Count { get; set; }
    }

    private readonly ConcurrentDictionary<string, Bucket> buckets = new();

    public bool Allow(string connectionId, int maxCalls = 60, int windowSeconds = 30)
    {
        var now = DateTime.UtcNow;
        var bucket = buckets.GetOrAdd(connectionId, _ => new Bucket());
        lock (bucket)
        {
            if (now - bucket.WindowStart > TimeSpan.FromSeconds(windowSeconds))
            {
                bucket.WindowStart = now;
                bucket.Count = 0;
            }
            bucket.Count++;
            return bucket.Count <= maxCalls;
        }
    }
}
