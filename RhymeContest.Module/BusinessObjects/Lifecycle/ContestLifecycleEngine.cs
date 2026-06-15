using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects.Reveal;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public sealed class ContestLifecycleTransitionResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public List<string> Warnings { get; } = new();

    public static ContestLifecycleTransitionResult Ok(string message, params string[] warnings)
    {
        var result = new ContestLifecycleTransitionResult { Success = true, Message = message };
        result.Warnings.AddRange(warnings.Where(x => !string.IsNullOrWhiteSpace(x)));
        return result;
    }

    public static ContestLifecycleTransitionResult Fail(string message) => new() { Success = false, Message = message };
}

public sealed class ContestLifecycleEngine
{
    public ContestLifecycleTransitionResult OpenSubmission(IObjectSpace objectSpace, Contest? contest, ApplicationUser? user, string note)
    {
        if (contest == null)
            return ContestLifecycleTransitionResult.Fail("Конкурс не выбран.");
        if (contest.Status != ContestStatus.Draft)
            return ContestLifecycleTransitionResult.Fail("Приём работ можно открыть только из черновика.");

        contest.Status = ContestStatus.AcceptingEntries;
        contest.IsOpened = true;
        contest.IsReceptionClosed = false;
        contest.IsVoteClosed = false;
        contest.IsClosed = false;
        contest.IsRevealed = false;
        contest.StartDate ??= DateTime.Now;
        objectSpace.CommitChanges();
        return ContestLifecycleTransitionResult.Ok("Приём работ открыт.");
    }

    public ContestLifecycleTransitionResult CloseSubmission(IObjectSpace objectSpace, Contest? contest, ApplicationUser? user, string note)
    {
        if (contest == null)
            return ContestLifecycleTransitionResult.Fail("Конкурс не выбран.");
        if (contest.Status != ContestStatus.AcceptingEntries)
            return ContestLifecycleTransitionResult.Fail("Приём работ можно закрыть только на этапе приёма.");

        contest.Status = ContestStatus.Moderation;
        contest.IsReceptionClosed = true;
        objectSpace.CommitChanges();
        return ContestLifecycleTransitionResult.Ok("Приём работ закрыт. Конкурс переведён на модерацию.");
    }

    public ContestLifecycleTransitionResult OpenVoting(IObjectSpace objectSpace, Contest? contest, ApplicationUser? user, string note)
    {
        if (contest == null)
            return ContestLifecycleTransitionResult.Fail("Конкурс не выбран.");
        if (contest.Status != ContestStatus.Moderation)
            return ContestLifecycleTransitionResult.Fail("Голосование можно открыть только после модерации.");

        AssignBlindNumbers(contest);

        var activeEntries = contest.Entries.Count(entry => !entry.OutOfContest && !entry.IsClosed && entry.ModerationStatus == ContestEntryModerationStatus.Approved);
        if (activeEntries == 0)
            return ContestLifecycleTransitionResult.Fail("Нельзя открыть голосование: нет активных работ.");

        contest.Status = ContestStatus.Voting;
        contest.VoteDate ??= DateTime.Now;
        contest.IsVoteClosed = false;
        objectSpace.CommitChanges();
        return ContestLifecycleTransitionResult.Ok("Голосование открыто.");
    }

    public ContestLifecycleTransitionResult CloseVoting(IObjectSpace objectSpace, Contest? contest, ApplicationUser? user, string note)
    {
        if (contest == null)
            return ContestLifecycleTransitionResult.Fail("Конкурс не выбран.");
        if (contest.Status != ContestStatus.Voting)
            return ContestLifecycleTransitionResult.Fail("Голосование можно закрыть только на этапе голосования.");

        CalculateResults(contest);
        contest.Status = ContestStatus.Closed;
        contest.IsVoteClosed = true;
        contest.EndDate ??= DateTime.Now;
        objectSpace.CommitChanges();
        return ContestLifecycleTransitionResult.Ok("Голосование закрыто. Итоги рассчитаны, авторы пока скрыты.");
    }

    public ContestLifecycleTransitionResult FinishAndReveal(IObjectSpace objectSpace, Contest? contest, ApplicationUser? user, string note)
    {
        if (contest == null)
            return ContestLifecycleTransitionResult.Fail("Конкурс не выбран.");
        if (contest.Status != ContestStatus.Closed || !contest.IsVoteClosed)
            return ContestLifecycleTransitionResult.Fail("Раскрытие доступно только после закрытия голосования.");

        CalculateResults(contest);
        var revealEngine = new ContestRevealEngine();
        revealEngine.CreateSnapshot(objectSpace, contest, user, note);

        contest.Status = ContestStatus.Revealed;
        contest.IsRevealed = true;
        contest.IsClosed = true;
        objectSpace.CommitChanges();
        return ContestLifecycleTransitionResult.Ok("Конкурс завершён. Авторы раскрыты, снимок итогов создан.");
    }

    public ContestLifecycleTransitionResult Archive(IObjectSpace objectSpace, Contest? contest, ApplicationUser? user, string note)
    {
        if (contest == null)
            return ContestLifecycleTransitionResult.Fail("Конкурс не выбран.");
        if (contest.Status != ContestStatus.Revealed && contest.Status != ContestStatus.Closed)
            return ContestLifecycleTransitionResult.Fail("Архивировать можно только закрытый или раскрытый конкурс.");

        contest.Status = ContestStatus.Archived;
        contest.IsClosed = true;
        objectSpace.CommitChanges();
        return ContestLifecycleTransitionResult.Ok("Конкурс отправлен в архив.");
    }

    public void AssignBlindNumbers(Contest contest)
    {
        var nextNumber = contest.Entries
            .Where(entry => entry.EntryNumber > 0)
            .Select(entry => entry.EntryNumber)
            .DefaultIfEmpty(0)
            .Max() + 1;

        foreach (var entry in contest.Entries
            .Where(entry => !entry.OutOfContest && !entry.IsClosed && entry.ModerationStatus == ContestEntryModerationStatus.Approved && entry.EntryNumber <= 0)
            .OrderBy(entry => entry.ID))
        {
            entry.EntryNumber = nextNumber++;
        }
    }

    public void CalculateResults(Contest contest)
    {
        var activeEntries = contest.Entries
            .Where(entry => !entry.OutOfContest && !entry.IsClosed && entry.ModerationStatus == ContestEntryModerationStatus.Approved)
            .ToList();

        foreach (var entry in activeEntries)
        {
            var countedRatings = entry.Ratings?.ToList() ?? new List<ContestRating>();
            entry.TotalScore = countedRatings.Sum(rating => rating.Score + rating.PenaltyScore);
            entry.VoteCount = countedRatings.Count;
            entry.AverageScore = entry.VoteCount == 0 ? 0 : Math.Round((decimal)entry.TotalScore / entry.VoteCount, 2);
            entry.Rank = 0;
            entry.IsWinner = false;
        }


        var ordered = activeEntries
            .OrderByDescending(entry => entry.TotalScore)
            .ThenBy(entry => entry.EntryNumber)
            .ThenBy(entry => entry.PoemTitle)
            .ToList();

        var rank = 0;
        int? previousScore = null;
        for (var index = 0; index < ordered.Count; index++)
        {
            var entry = ordered[index];
            if (previousScore != entry.TotalScore)
            {
                rank = index + 1;
                previousScore = entry.TotalScore;
            }

            entry.Rank = rank;
            entry.IsWinner = rank == 1;
        }
    }
}
