namespace RhymeContest.Module.Services.Moderation;

public sealed class ShadowModerationReport
{
    public ShadowModerationSummary Summary { get; init; } = new();
    public IReadOnlyList<ShadowVoteModerationRow> SuspiciousVotes { get; init; } = Array.Empty<ShadowVoteModerationRow>();
    public IReadOnlyList<ShadowVoteModerationRow> ShadowBannedVotes { get; init; } = Array.Empty<ShadowVoteModerationRow>();
    public IReadOnlyList<ShadowVoteModerationRow> RollbackVotes { get; init; } = Array.Empty<ShadowVoteModerationRow>();
}
