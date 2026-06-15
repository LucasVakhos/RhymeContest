namespace RhymeContest.Module.BusinessObjects.Security;

public sealed class VotePenaltyResult
{
    public int PenalizedUsersCount { get; set; }

    public int CreatedPenaltyRatingsCount { get; set; }

    public IList<string> Messages { get; set; } = new List<string>();
}
