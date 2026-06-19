using DevExpress.ExpressApp;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RhymeContest.Module.BusinessObjects.Audit;

namespace RhymeContest.Module.BusinessObjects.Security;

public interface IRhymeContestVotingService
{
    VoteSubmitResult SubmitVote(
        IObjectSpace objectSpace,
        ContestEntry entry,
        ApplicationUser? voter,
        int score,
        string? comment = null,
        string? voterIpAddress = null);
}

/// <summary>
/// Единая точка записи голоса.
/// UI, API и SignalR должны идти сюда, а не создавать ContestRating вручную.
/// </summary>
public sealed class RhymeContestVotingService : IRhymeContestVotingService
{
    private readonly IRhymeContestVoteEngine voteEngine;
    private readonly IRhymeContestScoreLimitEngine scoreLimitEngine;

    public RhymeContestVotingService()
        : this(new RhymeContestVoteEngine(), new RhymeContestScoreLimitEngine())
    {
    }

    public RhymeContestVotingService(
        IRhymeContestVoteEngine voteEngine,
        IRhymeContestScoreLimitEngine scoreLimitEngine)
    {
        this.voteEngine = voteEngine;
        this.scoreLimitEngine = scoreLimitEngine;
    }

    public VoteSubmitResult SubmitVote(
        IObjectSpace objectSpace,
        ContestEntry entry,
        ApplicationUser? voter,
        int score,
        string? comment = null,
        string? voterIpAddress = null)
    {
        if (objectSpace == null)
            return VoteSubmitResult.Rejected("ObjectSpace не указан.", score);

        if (entry == null)
            return VoteSubmitResult.Rejected("Работа не указана.", score);

        if (score < 1 || score > 5)
            return VoteSubmitResult.Rejected("Оценка должна быть от 1 до 5.", score);

        var safeEntry = objectSpace.GetObject(entry);
        var safeVoter = voter == null ? null : objectSpace.GetObject(voter);
        var contest = safeEntry.Contest;

        if (contest == null)
            return VoteSubmitResult.Rejected("Конкурс не указан.", score);

        var duplicateMessage = FindDuplicateVoteMessage(objectSpace, safeEntry, safeVoter, voterIpAddress);
        if (duplicateMessage != null)
            return VoteSubmitResult.Rejected(duplicateMessage, score);

        var decision = voteEngine.CanSubmitVote(safeVoter, safeEntry, voterIpAddress);
        if (!decision.CanVote)
            return VoteSubmitResult.Rejected(decision.RejectReason ?? "Голос отклонён.", score);

        var rating = objectSpace.CreateObject<ContestRating>();
        rating.ContestEntry = safeEntry;
        rating.Voter = safeVoter;
        rating.Score = score;
        rating.Comment = NormalizeComment(comment);
        rating.RatedOn = DateTime.Now;
        rating.CreatedOn = DateTime.Now;
        rating.VoterIpAddress = NormalizeIp(voterIpAddress);
        rating.VoteFingerprint = RhymeContestVoteEngine.BuildVoteFingerprint(safeVoter, voterIpAddress);
        rating.IsCounted = decision.IsCounted;

        var message = decision.NotCountedReason;

        if (rating.IsCounted)
        {
            var limit = scoreLimitEngine.Evaluate(objectSpace, rating);
            if (limit.EffectiveScore != rating.Score)
            {
                rating.Score = limit.EffectiveScore;
                message = limit.Message;
            }
        }

        try
        {
            CreateAudit(objectSpace, rating, score, comment);
            objectSpace.CommitChanges();
            return new VoteSubmitResult(true, rating, message, rating.IsCounted, rating.Score, score);
        }
        catch (Exception ex) when (IsUniqueVoteViolation(ex))
        {
            objectSpace.Rollback();
            return VoteSubmitResult.Rejected("Этот голос уже был принят. Повторная оценка не сохранена.", score);
        }
    }

    private static string? FindDuplicateVoteMessage(
        IObjectSpace objectSpace,
        ContestEntry entry,
        ApplicationUser? voter,
        string? voterIpAddress)
    {
        var entryId = entry.ID;
        var fingerprint = RhymeContestVoteEngine.BuildVoteFingerprint(voter, voterIpAddress);
        var normalizedIp = NormalizeIp(voterIpAddress);

        var query = objectSpace.GetObjectsQuery<ContestRating>()
            .Where(x =>
                x.ContestEntry != null &&
                x.ContestEntry.ID == entryId &&
                !x.IsPenalty);

        if (voter != null)
        {
            var voterId = voter.ID;
            if (query.Any(x => x.Voter != null && x.Voter.ID == voterId))
                return "Вы уже оценивали эту работу.";
        }

        if (!string.IsNullOrWhiteSpace(fingerprint) && query.Any(x => x.VoteFingerprint == fingerprint))
            return "С этого пользователя или устройства голос за работу уже принят.";

        if (voter == null && !string.IsNullOrWhiteSpace(normalizedIp) && query.Any(x => x.VoterIpAddress == normalizedIp))
            return "С этого IP голос за работу уже принят.";

        return null;
    }

    private static void CreateAudit(IObjectSpace objectSpace, ContestRating rating, int requestedScore, string? comment)
    {
        var audit = objectSpace.CreateObject<VoteAuditTrail>();
        audit.Rating = rating;
        audit.Score = requestedScore;
        audit.CommentSnapshot = NormalizeComment(comment);
        audit.CreatedAtUtc = DateTime.UtcNow;
        audit.IsVisibleAfterReveal = true;
    }

    private static string? NormalizeComment(string? comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
            return null;

        comment = comment.Trim();
        return comment.Length <= 2000 ? comment : comment[..2000];
    }

    private static string? NormalizeIp(string? ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
            return null;

        return ip.Trim().ToLowerInvariant();
    }

    private static bool IsUniqueVoteViolation(Exception ex)
    {
        for (var current = ex; current != null; current = current.InnerException!)
        {
            if (current is DbUpdateException)
                continue;

            if (current is SqlException sql && sql.Number is 2601 or 2627)
                return true;
        }

        return false;
    }
}
