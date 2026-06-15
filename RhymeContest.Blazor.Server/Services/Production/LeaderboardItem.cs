namespace RhymeContest.Blazor.Server.Services.Production;

public class LeaderboardItem
{
    public int EntryId { get; set; }
    public string EntryNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Score { get; set; }
    public int VoteCount { get; set; }
    public int Place { get; set; }
}
