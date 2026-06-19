namespace RhymeContest.Module.Services.Voting;

public sealed class VoteCommand
{
    public Guid UserId { get; init; }
    public int EntryId { get; init; }

    // Текущая модель ContestRating.Score: 1..5.
    // Reddit-вес применяется для live-score и анти-сговорной логики,
    // но не ломает существующую таблицу оценок.
    public int Score { get; init; }

    public string? Fingerprint { get; init; }
    public string? IpAddress { get; init; }

    public string IdempotencyKey { get; init; } = Guid.NewGuid().ToString("N");
}
