using System.Collections.Concurrent;

namespace RhymeContest.Module.Services.Voting;

public sealed class FraudDetector
{
    private readonly ConcurrentDictionary<string, DateTime> cache = new();

    public bool IsSuspicious(Guid userId, int entryId, string? fingerprint)
    {
        var fp = string.IsNullOrWhiteSpace(fingerprint) ? "NO-FP" : fingerprint.Trim();
        var key = $"{userId:N}:{entryId}:{fp}";
        var now = DateTime.UtcNow;

        if (cache.TryGetValue(key, out var last) && now - last < TimeSpan.FromSeconds(2))
            return true;

        cache[key] = now;
        return false;
    }
}
