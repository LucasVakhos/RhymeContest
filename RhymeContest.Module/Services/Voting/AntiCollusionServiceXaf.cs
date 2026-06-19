using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Services.Voting;

public sealed class AntiCollusionServiceXaf
{
    private readonly IObjectSpaceFactory objectSpaceFactory;

    public AntiCollusionServiceXaf(IObjectSpaceFactory objectSpaceFactory)
    {
        this.objectSpaceFactory = objectSpaceFactory;
    }

    public AntiCollusionDecision Evaluate(
        ApplicationUser voter,
        ContestEntry entry,
        string? fingerprint,
        string? ipAddress)
    {
        var entryAuthor = entry.Author;

        if (entryAuthor == null)
            return Ok();

        using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(ContestRating));

        var suspicion = 0;
        var reasons = new List<string>();

        var normalizedFingerprint = Normalize(fingerprint);
        var normalizedIp = Normalize(ipAddress);

        foreach (var rating in objectSpace.GetObjects<ContestRating>())
        {
            if (rating == null || rating.IsPenalty)
                continue;

            var ratedEntry = rating.ContestEntry;
            var ratingVoter = rating.Voter;

            if (ratedEntry == null || ratingVoter == null)
                continue;

            var ratedAuthor = ratedEntry.Author;
            if (ratedAuthor == null)
                continue;

            if (ratingVoter.ID == entryAuthor.ID &&
                ratedAuthor.ID == voter.ID &&
                rating.IsCounted)
            {
                suspicion += 3;
                AddReason(reasons, "взаимное голосование");
            }

            if (!string.IsNullOrWhiteSpace(normalizedFingerprint) &&
                Normalize(rating.VoteFingerprint) == normalizedFingerprint &&
                ratedAuthor.ID == entryAuthor.ID &&
                ratingVoter.ID != voter.ID)
            {
                suspicion += 5;
                AddReason(reasons, "совпадение отпечатка");
            }

            if (!string.IsNullOrWhiteSpace(normalizedIp) &&
                Normalize(rating.VoterIpAddress) == normalizedIp &&
                ratedAuthor.ID == entryAuthor.ID &&
                ratingVoter.ID != voter.ID)
            {
                suspicion += 4;
                AddReason(reasons, "совпадение IP");
            }

            if (ratedAuthor.ID == entryAuthor.ID &&
                rating.RatedOn >= DateTime.Now.AddMinutes(-3) &&
                ratingVoter.ID != voter.ID &&
                rating.IsCounted)
            {
                suspicion += 2;
                AddReason(reasons, "быстрая цепочка голосов");
            }
        }

        var shouldShadowBan = suspicion >= 7;
        var reason = reasons.Count == 0 ? "" : string.Join(", ", reasons);

        return new AntiCollusionDecision
        {
            SuspicionScore = suspicion,
            ShouldShadowBan = shouldShadowBan,
            Reason = reason
        };
    }

    private static AntiCollusionDecision Ok()
        => new() { SuspicionScore = 0, ShouldShadowBan = false, Reason = "" };

    private static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? "" : value.Trim().ToLowerInvariant();

    private static void AddReason(List<string> reasons, string reason)
    {
        if (!reasons.Contains(reason))
            reasons.Add(reason);
    }
}
