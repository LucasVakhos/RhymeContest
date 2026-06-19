namespace RhymeContest.Module.Services.Voting;

public sealed class LeaderboardDelta
{
    public int EntryId { get; init; }
    public int ContestId { get; init; }
    public int OldScore { get; init; }
    public int NewScore { get; init; }
    public int Delta { get; init; }
    public DateTime ChangedAt { get; init; } = DateTime.UtcNow;
}
