using DevExpress.ExpressApp;

namespace RhymeContest.Module.Services.Voting;

// Совместимость со старым именем. Вся логика теперь в v3.5/v3.6.
public sealed class VoteServiceV3_4_Xaf : VoteServiceV3_5_Xaf
{
    public VoteServiceV3_4_Xaf(
        IObjectSpaceFactory objectSpaceFactory,
        FraudDetector fraudDetector,
        ReputationServiceXaf reputationService,
        AntiCollusionServiceXaf antiCollusionService,
        LiveRedditLeaderboardCache leaderboardCache,
        DeltaLeaderboardServiceXaf deltaLeaderboard)
        : base(
            objectSpaceFactory,
            fraudDetector,
            reputationService,
            antiCollusionService,
            leaderboardCache,
            deltaLeaderboard)
    {
    }
}
