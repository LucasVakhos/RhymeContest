namespace RhymeContest.Module.Services.Voting;

public sealed class LiveLeaderboardRow
{
    public int ContestId { get; init; }
    public int EntryId { get; init; }
    public string Title { get; init; } = "";
    public string AuthorName { get; init; } = "";
    public int Score { get; init; }
}
