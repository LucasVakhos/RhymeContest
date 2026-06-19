namespace RhymeContest.Module.Services.Moderation;

public sealed class ShadowModerationSummary
{
    public int TotalRatings { get; init; }
    public int CountedRatings { get; init; }
    public int ShadowBannedRatings { get; init; }
    public int RollbackRatings { get; init; }
    public int SameIpGroups { get; init; }
    public int SameFingerprintGroups { get; init; }
}
