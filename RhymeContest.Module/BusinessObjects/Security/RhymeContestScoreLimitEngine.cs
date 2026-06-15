using DevExpress.ExpressApp;

namespace RhymeContest.Module.BusinessObjects.Security;

public interface IRhymeContestScoreLimitEngine
{
    ScoreLimitDecision Evaluate(
        IObjectSpace objectSpace,
        ContestRating rating);
}

public sealed class RhymeContestScoreLimitEngine : IRhymeContestScoreLimitEngine
{
    public ScoreLimitDecision Evaluate(IObjectSpace objectSpace, ContestRating rating)
    {
        if (rating.ContestEntry?.Contest == null)
            return ScoreLimitDecision.Accepted(rating.Score);

        var contest = rating.ContestEntry.Contest;
        var rules = GetRules(objectSpace, contest).ToList();

        if (rules.Count == 0)
            rules = GetClassicDefaultRules(contest).ToList();

        var defaultScore = rules.FirstOrDefault(x => x.IsDefaultWhenLimitExceeded)?.Score ?? 3;
        var requestedRule = rules.FirstOrDefault(x => x.Score == rating.Score);

        if (requestedRule == null)
            return ScoreLimitDecision.ChangedToDefault(
                rating.Score,
                defaultScore,
                $"Оценка {rating.Score} не разрешена правилами конкурса. Автоматически поставлена {defaultScore}.");

        if (requestedRule.IsUnlimited)
            return ScoreLimitDecision.Accepted(rating.Score);

        if (requestedRule.Limit <= 0)
            return ScoreLimitDecision.ChangedToDefault(
                rating.Score,
                defaultScore,
                $"Оценка {rating.Score} запрещена правилами конкурса. Автоматически поставлена {defaultScore}.");

        var usedCount = CountAlreadyUsedScores(objectSpace, rating, requestedRule.Score);

        if (usedCount >= requestedRule.Limit)
        {
            return ScoreLimitDecision.ChangedToDefault(
                rating.Score,
                defaultScore,
                $"Лимит оценки {rating.Score} исчерпан ({requestedRule.Limit}). Автоматически поставлена {defaultScore}.");
        }

        return ScoreLimitDecision.Accepted(rating.Score);
    }

    public static void EnsureClassicDefaultRules(IObjectSpace objectSpace, Contest contest)
    {
        EnsureRule(objectSpace, contest, score: 5, limit: 1, isUnlimited: false, isDefault: false);
        EnsureRule(objectSpace, contest, score: 4, limit: 2, isUnlimited: false, isDefault: false);
        EnsureRule(objectSpace, contest, score: 3, limit: 0, isUnlimited: true,  isDefault: true);
        EnsureRule(objectSpace, contest, score: 2, limit: 2, isUnlimited: false, isDefault: false);
        EnsureRule(objectSpace, contest, score: 1, limit: 1, isUnlimited: false, isDefault: false);
    }

    public static void EnsureRule(
        IObjectSpace objectSpace,
        Contest contest,
        int score,
        int limit,
        bool isUnlimited,
        bool isDefault)
    {
        var rule = objectSpace.GetObjectsQuery<ContestScoreLimitRule>()
            .FirstOrDefault(x => x.Contest == contest && x.Score == score);

        if (rule == null)
        {
            rule = objectSpace.CreateObject<ContestScoreLimitRule>();
            rule.Contest = contest;
            rule.Score = score;
        }

        rule.Limit = limit;
        rule.IsUnlimited = isUnlimited;
        rule.IsDefaultWhenLimitExceeded = isDefault;
    }

    private static IEnumerable<ContestScoreLimitRule> GetRules(IObjectSpace objectSpace, Contest contest)
    {
        return objectSpace.GetObjectsQuery<ContestScoreLimitRule>()
            .Where(x => x.Contest == contest)
            .OrderByDescending(x => x.Score);
    }

    private static IEnumerable<ContestScoreLimitRule> GetClassicDefaultRules(Contest contest)
    {
        return new[]
        {
            new ContestScoreLimitRule { Contest = contest, Score = 5, Limit = 1, IsUnlimited = false, IsDefaultWhenLimitExceeded = false },
            new ContestScoreLimitRule { Contest = contest, Score = 4, Limit = 2, IsUnlimited = false, IsDefaultWhenLimitExceeded = false },
            new ContestScoreLimitRule { Contest = contest, Score = 3, Limit = 0, IsUnlimited = true,  IsDefaultWhenLimitExceeded = true },
            new ContestScoreLimitRule { Contest = contest, Score = 2, Limit = 2, IsUnlimited = false, IsDefaultWhenLimitExceeded = false },
            new ContestScoreLimitRule { Contest = contest, Score = 1, Limit = 1, IsUnlimited = false, IsDefaultWhenLimitExceeded = false }
        };
    }

    private static int CountAlreadyUsedScores(IObjectSpace objectSpace, ContestRating rating, int score)
    {
        var contest = rating.ContestEntry?.Contest;
        if (contest == null)
            return 0;

        var fingerprint = rating.VoteFingerprint;

        var query = objectSpace.GetObjectsQuery<ContestRating>()
            .Where(x =>
                x.ContestEntry != null &&
                x.ContestEntry.Contest == contest &&
                x.Score == score &&
                !x.IsPenalty);

        if (rating.ID != 0)
            query = query.Where(x => x.ID != rating.ID);

        if (rating.Voter != null)
        {
            var voterId = rating.Voter.ID;
            query = query.Where(x => x.Voter != null && x.Voter.ID == voterId);
        }
        else if (!string.IsNullOrWhiteSpace(fingerprint))
        {
            query = query.Where(x => x.VoteFingerprint == fingerprint);
        }
        else if (!string.IsNullOrWhiteSpace(rating.VoterIpAddress))
        {
            var ip = rating.VoterIpAddress;
            query = query.Where(x => x.VoterIpAddress == ip);
        }
        else
        {
            return 0;
        }

        return query.Count();
    }
}
