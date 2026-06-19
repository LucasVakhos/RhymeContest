namespace RhymeContest.Module.Services.Voting;

public sealed class VoteRollbackCommand
{
    public int? EntryId { get; init; }
    public Guid? VoterId { get; init; }
    public string? Fingerprint { get; init; }
    public string? IpAddress { get; init; }

    public string Reason { get; init; } = "Vote rollback";
    public Guid? ModeratorId { get; init; }

    // Защита от случайного массового отката.
    public bool AllowBulkRollback { get; init; }
}
