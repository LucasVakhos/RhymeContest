using System.Security.Cryptography;
using System.Text;

namespace RhymeContest.Module.BusinessObjects.Security;

public interface IRhymeContestVoteEngine
{
    VoteDecision CanSubmitVote(ApplicationUser? voter, ContestEntry entry, string? voterIpAddress);
    VoteDecision EvaluateAccounting(ApplicationUser? voter, ContestEntry entry);
    bool CanViewRatings(ApplicationUser? user, Contest? contest = null);
}

/// <summary>
/// Предметная логика голосования RhymeContest.
/// Важно: голос за себя принимается, но не учитывается в итоговой сумме,
/// чтобы автор не раскрывал себя самим фактом отказа от голосования.
/// </summary>
public sealed class RhymeContestVoteEngine : IRhymeContestVoteEngine
{
    public VoteDecision CanSubmitVote(ApplicationUser? voter, ContestEntry entry, string? voterIpAddress)
    {
        if (entry == null)
            return new VoteDecision(false, false, "Работа не указана.");

        if (entry.Contest == null)
            return new VoteDecision(false, false, "Конкурс не указан.");

        if (entry.Contest.Status != ContestStatus.Voting)
            return new VoteDecision(false, false, "Голосование сейчас закрыто.");

        if (entry.OutOfContest || entry.IsClosed)
            return new VoteDecision(false, false, "Нельзя оценивать снятую работу или работу вне конкурса.");

        if (entry.ModerationStatus != ContestEntryModerationStatus.Approved)
            return new VoteDecision(false, false, "Нельзя оценивать работу, не допущенную модератором.");

        if (string.IsNullOrWhiteSpace(voterIpAddress) && voter == null)
            return new VoteDecision(false, false, "Для гостевого голоса нужен IP или иной отпечаток посетителя.");

        if (HasAlreadyVoted(voter, entry, voterIpAddress))
            return new VoteDecision(false, false, "За эту работу уже был принят голос от этого пользователя или IP.");

        if (voter == null)
            return new VoteDecision(true, true);

        if (HasSiteRole(voter, SystemRole.Administrator))
            return new VoteDecision(true, true);

        if (IsJudgeInContest(voter, entry.Contest))
            return new VoteDecision(true, !IsSelfVote(voter, entry), null, SelfVoteReason(voter, entry));

        if (HasAnySiteRole(voter, SystemRole.Reader, SystemRole.Poet, SystemRole.Moderator))
            return new VoteDecision(true, !IsSelfVote(voter, entry), null, SelfVoteReason(voter, entry));

        return new VoteDecision(false, false, "У пользователя нет роли, разрешающей голосование.");
    }

    public VoteDecision EvaluateAccounting(ApplicationUser? voter, ContestEntry entry)
    {
        if (voter == null || entry == null)
            return new VoteDecision(true, true);

        if (IsSelfVote(voter, entry))
            return new VoteDecision(true, false, null, "Голос автора принят, но не учитывается в зачёте.");

        return new VoteDecision(true, true);
    }

    public bool CanViewRatings(ApplicationUser? user, Contest? contest = null)
    {
        if (user == null)
            return false;

        if (HasAnySiteRole(user, SystemRole.Administrator, SystemRole.Moderator))
            return true;

        if (contest != null && IsOrganizerInContest(user, contest))
            return true;

        return false;
    }

    public static string BuildVoteFingerprint(ApplicationUser? voter, string? voterIpAddress)
    {
        var raw = voter != null
            ? $"USER:{voter.ID}"
            : $"IP:{NormalizeIp(voterIpAddress)}";

        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }

    public static VoteDecision EvaluateAccountingFor(ApplicationUser? voter, ContestEntry entry)
    {
        return new RhymeContestVoteEngine().EvaluateAccounting(voter, entry);
    }

    private static bool HasAlreadyVoted(ApplicationUser? voter, ContestEntry entry, string? voterIpAddress)
    {
        if (entry.Ratings == null)
            return false;

        var fingerprint = BuildVoteFingerprint(voter, voterIpAddress);

        return entry.Ratings.Any(rating =>
            rating != null &&
            (
                (!string.IsNullOrWhiteSpace(rating.VoteFingerprint) && rating.VoteFingerprint == fingerprint) ||
                (voter != null && rating.Voter?.ID == voter.ID) ||
                (voter == null && !string.IsNullOrWhiteSpace(voterIpAddress) &&
                    string.Equals(NormalizeIp(rating.VoterIpAddress), NormalizeIp(voterIpAddress), StringComparison.OrdinalIgnoreCase))
            ));
    }

    private static string? SelfVoteReason(ApplicationUser voter, ContestEntry entry)
    {
        return IsSelfVote(voter, entry)
            ? "Голос автора принят, но не учитывается в зачёте."
            : null;
    }

    private static bool IsSelfVote(ApplicationUser voter, ContestEntry entry)
    {
        return entry.Author != null && entry.Author.ID == voter.ID;
    }

    private static bool IsJudgeInContest(ApplicationUser user, Contest contest)
    {
        return HasContestRole(user, contest, ContestRole.Judge);
    }

    private static bool IsOrganizerInContest(ApplicationUser user, Contest contest)
    {
        return HasContestRole(user, contest, ContestRole.Organizer);
    }

    private static bool HasContestRole(ApplicationUser user, Contest contest, ContestRole role)
    {
        return user.ContestMemberships.Any(x =>
            x.IsActive &&
            x.Role == role &&
            (x.Contest == contest || x.Contest?.ID == contest.ID));
    }

    private static bool HasAnySiteRole(ApplicationUser user, params SystemRole[] roles)
    {
        return roles.Any(role => HasSiteRole(user, role));
    }

    private static bool HasSiteRole(ApplicationUser user, SystemRole role)
    {
        foreach (var siteRole in user.SiteRoles)
        {
            var current = siteRole;
            while (current != null)
            {
                if (current.RoleType == role)
                    return true;

                current = current.ParentRole;
            }
        }

        return false;
    }

    private static string NormalizeIp(string? ip)
    {
        return string.IsNullOrWhiteSpace(ip)
            ? "UNKNOWN"
            : ip.Trim().ToLowerInvariant();
    }
}
