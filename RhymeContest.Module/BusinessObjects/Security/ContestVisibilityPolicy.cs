namespace RhymeContest.Module.BusinessObjects.Security;

public sealed class ContestVisibilityPolicy
{
    public bool HideAuthorsUntilContestFinished { get; set; } = true;

    public bool HideVotesAuthorsForever { get; set; } = true;

    public bool HideModeratorsAndAdministratorsForPublic { get; set; } = true;

    public bool ShowScoreListBeforeVotingClosed { get; set; } = true;

    public bool ShowScoreCommentsOnlyAfterContestFinished { get; set; } = true;

    public bool ModeratorsCanSeeVoteAuthors { get; set; } = true;

    public bool AdministratorsCanSeeVoteAuthors { get; set; } = true;
}
