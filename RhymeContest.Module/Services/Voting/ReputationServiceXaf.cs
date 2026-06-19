using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Services.Voting;

public sealed class ReputationServiceXaf
{
    private readonly TrustScoreServiceXaf trustScoreService;

    public ReputationServiceXaf(TrustScoreServiceXaf trustScoreService)
    {
        this.trustScoreService = trustScoreService;
    }

    public int GetWeight(ApplicationUser user)
    {
        // v4.0: вес голоса теперь зависит не только от "кармы",
        // но и от доверия: rollback, shadow-ban, активность, участие.
        return trustScoreService.GetVoteWeight(user);
    }

    public TrustScoreBreakdown GetTrust(ApplicationUser user)
    {
        return trustScoreService.Calculate(user);
    }
}
