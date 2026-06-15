namespace RhymeContest.Module.BusinessObjects.Security;

public sealed record VoteDecision(
    bool CanVote,
    bool IsCounted,
    string? RejectReason = null,
    string? NotCountedReason = null);
