using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public sealed class BallotValidationResult
{
    public bool IsAccepted { get; init; }
    public string Message { get; init; } = string.Empty;
}

public sealed class RhymeContestBallotEngine
{
    public const int MinScore = 1;
    public const int MaxScore = 5;

    public BallotValidationResult ValidateUserBallot(IObjectSpace objectSpace, Contest contest, ApplicationUser? voter)
    {
        if (voter == null)
            return Reject("Пользователь не определён.");

        if (contest.Status != ContestStatus.Voting && contest.Status != ContestStatus.Closed && contest.Status != ContestStatus.Revealed)
            return Reject("Проверять бюллетень можно только во время голосования или после его закрытия.");

        var entries = contest.Entries
            .Where(entry => !entry.OutOfContest && !entry.IsClosed && entry.ModerationStatus == ContestEntryModerationStatus.Approved && entry.Author != voter)
            .ToList();

        var ratings = objectSpace.GetObjectsQuery<ContestRating>()
            .Where(rating => rating.Voter == voter && rating.ContestEntry != null && rating.ContestEntry.Contest == contest)
            .ToList();

        var missing = entries
            .Where(entry => ratings.All(rating => rating.ContestEntry != entry))
            .Select(entry => entry.EntryNumber > 0 ? $"№{entry.EntryNumber}" : entry.PoemTitle)
            .ToList();

        var duplicateEntries = ratings
            .Where(rating => rating.ContestEntry != null)
            .GroupBy(rating => rating.ContestEntry)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key!.EntryNumber > 0 ? $"№{group.Key.EntryNumber}" : group.Key.PoemTitle)
            .ToList();

        var invalidScores = ratings
            .Where(rating => rating.Score < MinScore || rating.Score > MaxScore)
            .Select(rating => rating.Score)
            .Distinct()
            .OrderBy(score => score)
            .ToList();

        var exceededLimits = ratings
            .GroupBy(rating => rating.Score)
            .Where(group => group.Key >= MinScore && group.Key <= MaxScore && group.Count() > 1)
            .Select(group => $"оценка {group.Key} использована {group.Count()} раза")
            .ToList();

        var selfVotes = ratings
            .Where(rating => rating.ContestEntry?.Author == voter)
            .Select(rating => rating.ContestEntry!.EntryNumber > 0 ? $"№{rating.ContestEntry.EntryNumber}" : rating.ContestEntry.PoemTitle)
            .ToList();

        var errors = new List<string>();
        if (missing.Count > 0)
            errors.Add("Не оценены работы: " + string.Join(", ", missing));
        if (duplicateEntries.Count > 0)
            errors.Add("Есть повторные оценки одной работы: " + string.Join(", ", duplicateEntries));
        if (invalidScores.Count > 0)
            errors.Add("Недопустимые оценки: " + string.Join(", ", invalidScores));
        if (exceededLimits.Count > 0)
            errors.Add("Нарушен лимит 5-1: " + string.Join("; ", exceededLimits));
        if (selfVotes.Count > 0)
            errors.Add("Нельзя голосовать за свои работы: " + string.Join(", ", selfVotes));

        if (errors.Count > 0)
            return Reject(string.Join(Environment.NewLine, errors));

        return Accept($"Бюллетень принят: {ratings.Count} оценок. Лимит 5-1 соблюдён.");
    }

    private static BallotValidationResult Accept(string message) => new() { IsAccepted = true, Message = message };
    private static BallotValidationResult Reject(string message) => new() { IsAccepted = false, Message = message };
}
