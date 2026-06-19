using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Services.Voting;

public sealed class TrustScoreServiceXaf
{
    private readonly IObjectSpaceFactory objectSpaceFactory;

    public TrustScoreServiceXaf(IObjectSpaceFactory objectSpaceFactory)
    {
        this.objectSpaceFactory = objectSpaceFactory;
    }

    public TrustScoreBreakdown Calculate(ApplicationUser user)
    {
        using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(ApplicationUser));

        var dbUser = objectSpace.GetObjectByKey<ApplicationUser>(user.ID) ?? user;

        var reputationPoints = CalculateReputationPoints(dbUser);
        var activityPoints = CalculateActivityPoints(dbUser);
        var participationPoints = CalculateParticipationPoints(dbUser);
        var consistencyPoints = CalculateConsistencyPoints(dbUser);

        var rollbackPenalty = 0;
        var shadowBanPenalty = 0;

        foreach (var rating in objectSpace.GetObjects<ContestRating>())
        {
            if (rating == null)
                continue;

            if (rating.VoterId != dbUser.ID)
                continue;

            var reason = rating.PenaltyReason ?? "";

            if (!rating.IsCounted && reason.Contains("Rollback", StringComparison.OrdinalIgnoreCase))
                rollbackPenalty += 8;

            if (!rating.IsCounted && reason.Contains("Anti-collusion", StringComparison.OrdinalIgnoreCase))
                shadowBanPenalty += 12;
        }

        var inactivePenalty = CalculateInactivePenalty(dbUser);

        var positive = reputationPoints + activityPoints + participationPoints + consistencyPoints;
        var penalty = rollbackPenalty + shadowBanPenalty + inactivePenalty;

        var score = Clamp(50 + positive - penalty, 0, 100);

        return new TrustScoreBreakdown
        {
            UserId = dbUser.ID,
            Score = score,
            Level = GetLevel(score),
            PositivePoints = positive,
            PenaltyPoints = penalty,
            ReputationPoints = reputationPoints,
            ActivityPoints = activityPoints,
            ParticipationPoints = participationPoints,
            ConsistencyPoints = consistencyPoints,
            RollbackPenalty = rollbackPenalty,
            ShadowBanPenalty = shadowBanPenalty,
            InactivePenalty = inactivePenalty
        };
    }

    public int GetTrustScore(ApplicationUser user)
        => Calculate(user).Score;

    public int GetVoteWeight(ApplicationUser user)
    {
        var trust = Calculate(user);

        return trust.Score switch
        {
            < 20 => 0,
            < 35 => 1,
            < 70 => 1,
            < 90 => 2,
            _ => 3
        };
    }

    private static int CalculateReputationPoints(ApplicationUser user)
    {
        var reputation = user.ReputationScore;

        return reputation switch
        {
            < 50 => 0,
            < 250 => 5,
            < 1000 => 10,
            < 5000 => 15,
            _ => 20
        };
    }

    private static int CalculateActivityPoints(ApplicationUser user)
    {
        var xp = user.Xp;
        var streak = Math.Max(user.CurrentStreak, user.BestStreak);

        var xpPoints = xp switch
        {
            < 100 => 0,
            < 500 => 4,
            < 1500 => 8,
            < 5000 => 12,
            _ => 15
        };

        var streakPoints = streak switch
        {
            < 3 => 0,
            < 7 => 2,
            < 30 => 5,
            _ => 8
        };

        return xpPoints + streakPoints;
    }

    private static int CalculateParticipationPoints(ApplicationUser user)
    {
        var entries = user.ContestEntriesCount;
        var ratings = user.RatingsGivenCount;
        var comments = user.CommentsCount;

        var points = 0;

        if (entries >= 1) points += 3;
        if (entries >= 5) points += 5;
        if (ratings >= 10) points += 4;
        if (ratings >= 50) points += 6;
        if (comments >= 10) points += 3;

        return points;
    }

    private static int CalculateConsistencyPoints(ApplicationUser user)
    {
        var counted = 0;
        var notCounted = 0;

        foreach (var rating in user.Ratings)
        {
            if (rating == null || rating.IsPenalty)
                continue;

            if (rating.IsCounted)
                counted++;
            else
                notCounted++;
        }

        var total = counted + notCounted;
        if (total < 5)
            return 0;

        var countedRatio = (double)counted / total;

        if (countedRatio >= 0.95)
            return 10;

        if (countedRatio >= 0.85)
            return 6;

        if (countedRatio >= 0.70)
            return 2;

        return -5;
    }

    private static int CalculateInactivePenalty(ApplicationUser user)
    {
        if (user.LastActiveOn == null)
            return 0;

        var days = (DateTime.Now - user.LastActiveOn.Value).TotalDays;

        if (days > 180)
            return 10;

        if (days > 90)
            return 5;

        return 0;
    }

    private static string GetLevel(int score)
    {
        return score switch
        {
            < 20 => "Blocked",
            < 35 => "Limited",
            < 70 => "Normal",
            < 90 => "Trusted",
            _ => "Elite"
        };
    }

    private static int Clamp(int value, int min, int max)
    {
        if (value < min)
            return min;

        if (value > max)
            return max;

        return value;
    }
}
