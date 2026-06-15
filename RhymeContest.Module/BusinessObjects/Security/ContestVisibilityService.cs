namespace RhymeContest.Module.BusinessObjects.Security;

public interface IContestVisibilityService
{
    ContestVisibilityPhase GetPhase(Contest contest);

    bool CanSeeEntryAuthor(ApplicationUser? viewer, ContestEntry entry);

    bool CanSeeVoteAuthor(ApplicationUser? viewer, ContestRating rating);

    bool CanSeeScoreValue(ApplicationUser? viewer, ContestRating rating);

    bool CanSeeScoreComment(ApplicationUser? viewer, ContestRating rating);

    bool IsPrivilegedViewer(ApplicationUser? viewer);
}

public sealed class ContestVisibilityService : IContestVisibilityService
{
    private readonly ContestVisibilityPolicy policy;

    public ContestVisibilityService()
        : this(new ContestVisibilityPolicy())
    {
    }

    public ContestVisibilityService(ContestVisibilityPolicy policy)
    {
        this.policy = policy;
    }

    public ContestVisibilityPhase GetPhase(Contest contest)
    {
        // Подстрой под реальные поля Contest:
        // IsFinished / IsVotingClosed / VotingEndDate / EndDate.
        // Пока логика мягкая и безопасная.
        if (HasBool(contest, "IsFinished"))
            return GetBool(contest, "IsFinished")
                ? ContestVisibilityPhase.ContestFinished
                : ContestVisibilityPhase.VotingOpen;

        if (HasBool(contest, "IsClosed"))
            return GetBool(contest, "IsClosed")
                ? ContestVisibilityPhase.VotingClosed
                : ContestVisibilityPhase.VotingOpen;

        return ContestVisibilityPhase.VotingOpen;
    }

    public bool CanSeeEntryAuthor(ApplicationUser? viewer, ContestEntry entry)
    {
        if (IsPrivilegedViewer(viewer))
            return true;

        var contest = entry.Contest;
        if (contest == null)
            return false;

        if (!policy.HideAuthorsUntilContestFinished)
            return true;

        return GetPhase(contest) == ContestVisibilityPhase.ContestFinished;
    }

    public bool CanSeeVoteAuthor(ApplicationUser? viewer, ContestRating rating)
    {
        if (policy.HideVotesAuthorsForever)
            return IsPrivilegedViewer(viewer);

        return IsPrivilegedViewer(viewer);
    }

    public bool CanSeeScoreValue(ApplicationUser? viewer, ContestRating rating)
    {
        if (IsPrivilegedViewer(viewer))
            return true;

        var contest = rating.ContestEntry?.Contest;
        if (contest == null)
            return false;

        // По твоему правилу список оценок виден и до закрытия голосования.
        return policy.ShowScoreListBeforeVotingClosed;
    }

    public bool CanSeeScoreComment(ApplicationUser? viewer, ContestRating rating)
    {
        if (IsPrivilegedViewer(viewer))
            return true;

        var contest = rating.ContestEntry?.Contest;
        if (contest == null)
            return false;

        if (!policy.ShowScoreCommentsOnlyAfterContestFinished)
            return true;

        return GetPhase(contest) == ContestVisibilityPhase.ContestFinished;
    }

    public bool IsPrivilegedViewer(ApplicationUser? viewer)
    {
        if (viewer == null)
            return false;

        return viewer.SiteRoles.Any(x =>
            x.RoleType == SystemRole.Moderator ||
            x.RoleType == SystemRole.Administrator);
    }

    private static bool HasBool(object obj, string propertyName)
    {
        return obj.GetType().GetProperty(propertyName)?.PropertyType == typeof(bool);
    }

    private static bool GetBool(object obj, string propertyName)
    {
        var property = obj.GetType().GetProperty(propertyName);
        return property?.GetValue(obj) is bool value && value;
    }
}
