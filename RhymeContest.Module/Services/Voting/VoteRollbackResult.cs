namespace RhymeContest.Module.Services.Voting;

public sealed class VoteRollbackResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public int AffectedVotes { get; init; }
    public int TotalDelta { get; init; }
    public IReadOnlyList<LeaderboardDelta> Deltas { get; init; } = Array.Empty<LeaderboardDelta>();
}
