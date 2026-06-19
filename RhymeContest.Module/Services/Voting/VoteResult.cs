namespace RhymeContest.Module.Services.Voting;

public sealed class VoteResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public int AppliedWeight { get; init; }
    public int EffectiveScore { get; init; }
    public bool SelfVoteBlocked { get; init; }

    // v3.5 Anti-Collusion
    public int SuspicionScore { get; init; }
    public bool ShadowBanned { get; init; }
    public string? ShadowBanReason { get; init; }

    // v3.6 Delta Leaderboard
    public LeaderboardDelta? LeaderboardDelta { get; init; }

    // v4.0 Trust Score
    public int TrustScore { get; init; }
    public string TrustLevel { get; init; } = "";
}
