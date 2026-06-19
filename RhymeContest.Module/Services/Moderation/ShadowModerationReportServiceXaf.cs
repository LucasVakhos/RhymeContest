using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.Services.Voting;

namespace RhymeContest.Module.Services.Moderation;

public sealed class ShadowModerationReportServiceXaf
{
    private readonly IObjectSpaceFactory objectSpaceFactory;
    private readonly TrustScoreServiceXaf trustScoreService;

    public ShadowModerationReportServiceXaf(
        IObjectSpaceFactory objectSpaceFactory,
        TrustScoreServiceXaf trustScoreService)
    {
        this.objectSpaceFactory = objectSpaceFactory;
        this.trustScoreService = trustScoreService;
    }

    public ShadowModerationReport BuildReport(int? contestId = null, int take = 100)
    {
        using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(ContestRating));

        var allRows = new List<ShadowVoteModerationRow>();

        foreach (var rating in objectSpace.GetObjects<ContestRating>())
        {
            if (rating == null)
                continue;

            var entry = rating.ContestEntry;
            var voter = rating.Voter;

            if (entry == null || voter == null)
                continue;

            var contest = entry.Contest;
            var currentContestId = contest?.ID ?? 0;

            if (contestId.HasValue && currentContestId != contestId.Value)
                continue;

            var trust = trustScoreService.Calculate(voter);

            allRows.Add(new ShadowVoteModerationRow
            {
                RatingId = rating.ID,
                EntryId = entry.ID,
                ContestId = currentContestId,
                VoterId = voter.ID,
                VoterName = voter.UserName ?? "Пользователь",
                AuthorName = entry.Author?.UserName ?? "Автор",
                Score = rating.Score,
                IsCounted = rating.IsCounted,
                IsPenalty = rating.IsPenalty,
                PenaltyReason = rating.PenaltyReason,
                IpAddress = rating.VoterIpAddress,
                Fingerprint = rating.VoteFingerprint,
                RatedOn = rating.RatedOn,
                TrustScore = trust.Score,
                TrustLevel = trust.Level,
                SuspicionScore = CalculateSuspicion(rating, trust.Score)
            });
        }

        var sameIpGroups = allRows
            .Where(x => !string.IsNullOrWhiteSpace(x.IpAddress))
            .GroupBy(x => Normalize(x.IpAddress))
            .Count(g => g.Count() > 1);

        var sameFingerprintGroups = allRows
            .Where(x => !string.IsNullOrWhiteSpace(x.Fingerprint))
            .GroupBy(x => Normalize(x.Fingerprint))
            .Count(g => g.Count() > 1);

        var shadowRows = allRows
            .Where(x => !x.IsCounted && Contains(x.PenaltyReason, "Anti-collusion"))
            .OrderByDescending(x => x.RatedOn)
            .Take(take)
            .ToArray();

        var rollbackRows = allRows
            .Where(x => !x.IsCounted && Contains(x.PenaltyReason, "Rollback"))
            .OrderByDescending(x => x.RatedOn)
            .Take(take)
            .ToArray();

        var suspiciousRows = allRows
            .Where(x => x.SuspicionScore >= 5 || !x.IsCounted || x.TrustScore < 35)
            .OrderByDescending(x => x.SuspicionScore)
            .ThenByDescending(x => x.RatedOn)
            .Take(take)
            .ToArray();

        return new ShadowModerationReport
        {
            Summary = new ShadowModerationSummary
            {
                TotalRatings = allRows.Count,
                CountedRatings = allRows.Count(x => x.IsCounted),
                ShadowBannedRatings = shadowRows.Length,
                RollbackRatings = rollbackRows.Length,
                SameIpGroups = sameIpGroups,
                SameFingerprintGroups = sameFingerprintGroups
            },
            SuspiciousVotes = suspiciousRows,
            ShadowBannedVotes = shadowRows,
            RollbackVotes = rollbackRows
        };
    }

    private static int CalculateSuspicion(ContestRating rating, int trustScore)
    {
        var score = 0;
        var reason = rating.PenaltyReason ?? "";

        if (!rating.IsCounted) score += 3;
        if (reason.Contains("Anti-collusion", StringComparison.OrdinalIgnoreCase)) score += 7;
        if (reason.Contains("Rollback", StringComparison.OrdinalIgnoreCase)) score += 6;
        if (trustScore < 35) score += 5;
        if (!string.IsNullOrWhiteSpace(rating.VoteFingerprint)) score += 1;
        if (!string.IsNullOrWhiteSpace(rating.VoterIpAddress)) score += 1;

        return score;
    }

    private static bool Contains(string? value, string pattern)
        => !string.IsNullOrWhiteSpace(value)
           && value.Contains(pattern, StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? "" : value.Trim().ToLowerInvariant();
}
