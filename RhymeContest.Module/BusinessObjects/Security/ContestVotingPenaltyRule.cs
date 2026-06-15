namespace RhymeContest.Module.BusinessObjects.Security;

public sealed class ContestVotingPenaltyRule
{
    public int MaxScore { get; set; } = 5;

    public bool PoetMustVote { get; set; } = true;

    public bool PenalizeOnlyContestParticipants { get; set; } = true;
}
