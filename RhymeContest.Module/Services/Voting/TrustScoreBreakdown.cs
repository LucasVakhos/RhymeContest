namespace RhymeContest.Module.Services.Voting;

public sealed class TrustScoreBreakdown
{
    public Guid UserId { get; init; }
    public int Score { get; init; }
    public string Level { get; init; } = "Normal";

    public int PositivePoints { get; init; }
    public int PenaltyPoints { get; init; }

    public int ReputationPoints { get; init; }
    public int ActivityPoints { get; init; }
    public int ParticipationPoints { get; init; }
    public int ConsistencyPoints { get; init; }

    public int RollbackPenalty { get; init; }
    public int ShadowBanPenalty { get; init; }
    public int InactivePenalty { get; init; }

    public bool IsTrusted => Score >= 70;
    public bool IsLimited => Score < 35;
}
