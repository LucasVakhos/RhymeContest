using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Services.Voting;

public sealed class VoteRollbackServiceXaf
{
    private readonly IObjectSpaceFactory objectSpaceFactory;
    private readonly DeltaLeaderboardCache deltaCache;
    private readonly LiveRedditLeaderboardCache fallbackCache;

    public VoteRollbackServiceXaf(
        IObjectSpaceFactory objectSpaceFactory,
        DeltaLeaderboardCache deltaCache,
        LiveRedditLeaderboardCache fallbackCache)
    {
        this.objectSpaceFactory = objectSpaceFactory;
        this.deltaCache = deltaCache;
        this.fallbackCache = fallbackCache;
    }

    public VoteRollbackResult Rollback(VoteRollbackCommand command)
    {
        if (!command.EntryId.HasValue &&
            !command.VoterId.HasValue &&
            string.IsNullOrWhiteSpace(command.Fingerprint) &&
            string.IsNullOrWhiteSpace(command.IpAddress))
        {
            return Fail("Не задан критерий отката.");
        }

        var isBulk =
            command.VoterId.HasValue ||
            !string.IsNullOrWhiteSpace(command.Fingerprint) ||
            !string.IsNullOrWhiteSpace(command.IpAddress);

        if (isBulk && !command.AllowBulkRollback)
            return Fail("Массовый откат запрещён без AllowBulkRollback = true.");

        using var objectSpace = objectSpaceFactory.CreateObjectSpace(typeof(ContestRating));

        var ratings = FindRatings(objectSpace, command).ToList();

        if (ratings.Count == 0)
            return new VoteRollbackResult
            {
                Success = true,
                Message = "Подходящих голосов для отката не найдено.",
                AffectedVotes = 0,
                TotalDelta = 0
            };

        var deltas = new List<LeaderboardDelta>();
        var affected = 0;
        var totalDelta = 0;
        var now = DateTime.Now;

        foreach (var rating in ratings)
        {
            if (!rating.IsCounted || rating.IsPenalty)
                continue;

            var entry = rating.ContestEntry;
            if (entry == null)
                continue;

            var previousScore = rating.Score;
            var rollbackDelta = -previousScore;

            rating.IsCounted = false;
            rating.PenaltyReason = BuildReason(command, now);
            rating.RatedOn = now;

            var contestId = entry.Contest?.ID ?? 0;
            var delta = deltaCache.ApplyDelta(entry.ID, contestId, rollbackDelta);
            fallbackCache.MarkDirty(entry.ID);

            deltas.Add(delta);
            totalDelta += rollbackDelta;
            affected++;
        }

        objectSpace.CommitChanges();

        return new VoteRollbackResult
        {
            Success = true,
            Message = $"Откат выполнен. Голосов: {affected}.",
            AffectedVotes = affected,
            TotalDelta = totalDelta,
            Deltas = deltas
        };
    }

    public VoteRollbackResult RollbackSingle(int entryId, Guid voterId, string reason, Guid? moderatorId = null)
    {
        return Rollback(new VoteRollbackCommand
        {
            EntryId = entryId,
            VoterId = voterId,
            Reason = reason,
            ModeratorId = moderatorId,
            AllowBulkRollback = false
        });
    }

    public VoteRollbackResult RollbackByVoter(Guid voterId, string reason, Guid? moderatorId = null)
    {
        return Rollback(new VoteRollbackCommand
        {
            VoterId = voterId,
            Reason = reason,
            ModeratorId = moderatorId,
            AllowBulkRollback = true
        });
    }

    public VoteRollbackResult RollbackByFingerprint(string fingerprint, string reason, Guid? moderatorId = null)
    {
        return Rollback(new VoteRollbackCommand
        {
            Fingerprint = fingerprint,
            Reason = reason,
            ModeratorId = moderatorId,
            AllowBulkRollback = true
        });
    }

    public VoteRollbackResult RollbackByIp(string ipAddress, string reason, Guid? moderatorId = null)
    {
        return Rollback(new VoteRollbackCommand
        {
            IpAddress = ipAddress,
            Reason = reason,
            ModeratorId = moderatorId,
            AllowBulkRollback = true
        });
    }

    private static IEnumerable<ContestRating> FindRatings(IObjectSpace objectSpace, VoteRollbackCommand command)
    {
        var normalizedFingerprint = Normalize(command.Fingerprint);
        var normalizedIp = Normalize(command.IpAddress);

        foreach (var rating in objectSpace.GetObjects<ContestRating>())
        {
            if (rating == null || rating.IsPenalty)
                continue;

            if (command.EntryId.HasValue && rating.ContestEntryId != command.EntryId.Value)
                continue;

            if (command.VoterId.HasValue && rating.VoterId != command.VoterId.Value)
                continue;

            if (!string.IsNullOrWhiteSpace(normalizedFingerprint) &&
                Normalize(rating.VoteFingerprint) != normalizedFingerprint)
                continue;

            if (!string.IsNullOrWhiteSpace(normalizedIp) &&
                Normalize(rating.VoterIpAddress) != normalizedIp)
                continue;

            yield return rating;
        }
    }

    private static string BuildReason(VoteRollbackCommand command, DateTime now)
    {
        var reason = string.IsNullOrWhiteSpace(command.Reason)
            ? "Vote rollback"
            : command.Reason.Trim();

        var moderator = command.ModeratorId.HasValue
            ? $" Moderator={command.ModeratorId.Value:N}."
            : "";

        return $"Rollback: {reason}.{moderator} At={now:yyyy-MM-dd HH:mm:ss}.";
    }

    private static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? "" : value.Trim().ToLowerInvariant();

    private static VoteRollbackResult Fail(string message)
        => new() { Success = false, Message = message };
}
