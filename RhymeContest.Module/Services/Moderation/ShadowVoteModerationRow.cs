namespace RhymeContest.Module.Services.Moderation;

public sealed class ShadowVoteModerationRow
{
    public int RatingId { get; init; }
    public int EntryId { get; init; }
    public int ContestId { get; init; }
    public Guid VoterId { get; init; }
    public string VoterName { get; init; } = "Пользователь";
    public string AuthorName { get; init; } = "Автор";
    public int Score { get; init; }
    public bool IsCounted { get; init; }
    public bool IsPenalty { get; init; }
    public string? PenaltyReason { get; init; }
    public string? IpAddress { get; init; }
    public string? Fingerprint { get; init; }
    public DateTime RatedOn { get; init; }
    public int TrustScore { get; init; }
    public string TrustLevel { get; init; } = "";
    public int SuspicionScore { get; init; }
}
