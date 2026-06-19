using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Services.Voting;

public class VoteServiceV3_5_Xaf
{
    private readonly IObjectSpaceFactory objectSpaceFactory;
    private readonly FraudDetector fraudDetector;
    private readonly ReputationServiceXaf reputationService;
    private readonly AntiCollusionServiceXaf antiCollusionService;
    private readonly LiveRedditLeaderboardCache leaderboardCache;
    private readonly DeltaLeaderboardServiceXaf deltaLeaderboard;

    public VoteServiceV3_5_Xaf(
        IObjectSpaceFactory objectSpaceFactory,
        FraudDetector fraudDetector,
        ReputationServiceXaf reputationService,
        AntiCollusionServiceXaf antiCollusionService,
        LiveRedditLeaderboardCache leaderboardCache,
        DeltaLeaderboardServiceXaf deltaLeaderboard)
    {
        this.objectSpaceFactory = objectSpaceFactory;
        this.fraudDetector = fraudDetector;
        this.reputationService = reputationService;
        this.antiCollusionService = antiCollusionService;
        this.leaderboardCache = leaderboardCache;
        this.deltaLeaderboard = deltaLeaderboard;
    }

    public bool CanShowVotePanel(ApplicationUser? user, ContestEntry? entry)
    {
        if (user == null || entry == null)
            return false;

        if (entry.Author != null && entry.Author.ID == user.ID)
            return false;

        var contest = entry.Contest;
        if (contest == null)
            return false;

        if (contest.Status != ContestStatus.Voting)
            return false;

        if (contest.IsVoteClosed || contest.IsClosed)
            return false;

        if (entry.OutOfContest || entry.IsClosed)
            return false;

        if (entry.ModerationStatus != ContestEntryModerationStatus.Approved)
            return false;

        return true;
    }

    public VoteResult Vote(VoteCommand command)
    {
        if (command.Score < 1 || command.Score > 5)
            return Fail("Оценка должна быть от 1 до 5.");

        using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(ContestEntry));

        var entry = objectSpace.GetObjectByKey<ContestEntry>(command.EntryId);
        var voter = objectSpace.GetObjectByKey<ApplicationUser>(command.UserId);

        if (entry == null || voter == null)
            return Fail("Работа или пользователь не найдены.");

        if (entry.Author != null && entry.Author.ID == voter.ID)
        {
            return new VoteResult
            {
                Success = false,
                Message = "Автор не может голосовать за свою работу.",
                SelfVoteBlocked = true
            };
        }

        if (!CanShowVotePanel(voter, entry))
            return Fail("Голосование для этой работы недоступно.");

        if (fraudDetector.IsSuspicious(voter.ID, entry.ID, command.Fingerprint))
            return Fail("Слишком частая попытка голосования. Повторите позже.");

        var antiCollusion = antiCollusionService.Evaluate(
            voter,
            entry,
            command.Fingerprint,
            command.IpAddress);

        ContestRating? existing = FindExistingRating(objectSpace, entry.ID, voter.ID);

        var trust = reputationService.GetTrust(voter);
        var weight = reputationService.GetWeight(voter);
        var effectiveScore = command.Score * weight;

        var counted = !antiCollusion.ShouldShadowBan && weight > 0;
        var shadowReason = antiCollusion.ShouldShadowBan
            ? $"Anti-collusion shadow ban. Score={antiCollusion.SuspicionScore}. {antiCollusion.Reason}"
            : null;

        if (weight <= 0)
            shadowReason = "Trust score too low. Vote accepted but not counted.";

        var delta = deltaLeaderboard.ApplyRatingChange(
            entry,
            existing,
            command.Score,
            counted);

        if (existing != null)
        {
            existing.Score = command.Score;
            existing.IsCounted = counted;
            existing.RatedOn = DateTime.Now;
            existing.VoterIpAddress = command.IpAddress;
            existing.VoteFingerprint = command.Fingerprint;
            existing.PenaltyReason = shadowReason;
        }
        else
        {
            var rating = objectSpace.CreateObject<ContestRating>();
            rating.ContestEntry = entry;
            rating.ContestEntryId = entry.ID;
            rating.Voter = voter;
            rating.VoterId = voter.ID;
            rating.Score = command.Score;
            rating.IsCounted = counted;
            rating.RatedOn = DateTime.Now;
            rating.CreatedOn = DateTime.Now;
            rating.VoterIpAddress = command.IpAddress;
            rating.VoteFingerprint = command.Fingerprint;
            rating.PenaltyReason = shadowReason;
        }

        objectSpace.CommitChanges();
        leaderboardCache.MarkDirty(entry.ID);

        return new VoteResult
        {
            Success = true,
            Message = "Голос принят.",
            AppliedWeight = counted ? weight : 0,
            EffectiveScore = counted ? effectiveScore : 0,
            SuspicionScore = antiCollusion.SuspicionScore,
            ShadowBanned = antiCollusion.ShouldShadowBan || weight <= 0,
            ShadowBanReason = shadowReason,
            LeaderboardDelta = delta,
            TrustScore = trust.Score,
            TrustLevel = trust.Level
        };
    }

    private static ContestRating? FindExistingRating(IObjectSpace objectSpace, int entryId, Guid voterId)
    {
        foreach (var rating in objectSpace.GetObjects<ContestRating>())
        {
            if (rating.ContestEntryId == entryId &&
                rating.VoterId == voterId &&
                !rating.IsPenalty)
            {
                return rating;
            }
        }

        return null;
    }

    private static VoteResult Fail(string message)
        => new() { Success = false, Message = message };
}
