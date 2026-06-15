using System;
using System.Linq;
using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects.Lifecycle;
using RhymeContest.Module.BusinessObjects.Reveal;

namespace RhymeContest.Module.BusinessObjects.Workflow;

/// <summary>
/// Stage 20: единый безопасный движок живого конкурсного цикла.
/// Не меняет UI сам по себе, но даёт контроллерам и страницам одну точку правды:
/// приём работ -> модерация -> голосование -> закрытие -> reveal.
/// </summary>
public sealed class ContestStage20CycleEngine
{
    public bool CanSubmit(Contest? contest, ApplicationUser? author, ContestTopic? topic, string? title, string? text, out string message)
    {
        if (contest == null)
        {
            message = "Конкурс не найден.";
            return false;
        }

        if (author == null)
        {
            message = "Автор не определён. Войдите на сайт.";
            return false;
        }

        if (contest.Status != ContestStatus.AcceptingEntries && contest.LifecycleStatus != ContestLifecycleStatus.Submission)
        {
            message = "Сейчас приём работ в этом конкурсе закрыт.";
            return false;
        }

        if (contest.IsReceptionClosed)
        {
            message = "Приём работ закрыт ведущим.";
            return false;
        }

        if (contest.SubmissionEndsAt.HasValue && DateTime.Now > contest.SubmissionEndsAt.Value)
        {
            message = "Срок подачи работ истёк.";
            return false;
        }

        if (topic == null)
        {
            message = "Выберите тему конкурса.";
            return false;
        }

        if (topic.Contest != null && topic.Contest.ID != contest.ID)
        {
            message = "Выбранная тема относится к другому конкурсу.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            message = "Укажите название стиха.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            message = "Добавьте текст стиха.";
            return false;
        }

        var alreadyHasLiveEntryForTopic = contest.Entries != null && contest.Entries.Any(entry =>
            entry.Author != null && entry.Author.ID == author.ID &&
            entry.Topic != null && entry.Topic.ID == topic.ID &&
            !entry.IsClosed &&
            entry.ModerationStatus != ContestEntryModerationStatus.Rejected);

        if (alreadyHasLiveEntryForTopic)
        {
            message = "У вас уже есть работа по этой теме: она принята или находится на модерации.";
            return false;
        }

        message = "Работа может быть отправлена на модерацию.";
        return true;
    }

    public ContestEntry SubmitToModeration(IObjectSpace objectSpace, Contest contest, ApplicationUser author, ContestTopic topic, string title, string text, bool isPreviouslyPublished = false, string? sourceUrl = null)
    {
        if (!CanSubmit(contest, author, topic, title, text, out var message))
            throw new InvalidOperationException(message);

        var entry = objectSpace.CreateObject<ContestEntry>();
        entry.Contest = contest;
        entry.Author = author;
        entry.Topic = topic;
        entry.TopicName = topic.Text;
        entry.PoemTitle = title.Trim();
        entry.PoemText = text.Trim();
        entry.SourceUrl = sourceUrl;
        entry.IsPreviouslyPublished = isPreviouslyPublished;
        entry.ModerationStatus = ContestEntryModerationStatus.Pending;
        entry.ModeratedOn = null;
        entry.ModerationComment = "Работа получена и ожидает модерации.";
        entry.EntryNumber = 0;
        entry.OutOfContest = false;
        entry.IsClosed = false;
        return entry;
    }

    public void ApproveAndAssignNumber(ContestEntry entry)
    {
        if (entry.Contest == null)
            throw new InvalidOperationException("У работы не указан конкурс.");

        if (entry.ModerationStatus == ContestEntryModerationStatus.Rejected)
            throw new InvalidOperationException("Отклонённую работу нельзя допустить без повторной подачи.");

        entry.ModerationStatus = ContestEntryModerationStatus.Approved;
        entry.ModeratedOn = DateTime.Now;
        entry.IsClosed = false;
        entry.ModerationComment = "Работа допущена к конкурсу.";

        if (entry.EntryNumber <= 0)
            entry.EntryNumber = GetNextEntryNumber(entry.Contest);
    }

    public void RejectWithReason(ContestEntry entry, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidOperationException("Для отказа нужна мотивировка: автор должен увидеть причину.");

        if (entry.Contest != null && entry.Contest.Status >= ContestStatus.Voting)
            throw new InvalidOperationException("После начала голосования отклонять работы нельзя.");

        entry.ModerationStatus = ContestEntryModerationStatus.Rejected;
        entry.ModeratedOn = DateTime.Now;
        entry.ModerationComment = reason.Trim();
        entry.IsClosed = true;
        entry.EntryNumber = 0;
    }

    public void OpenSubmission(Contest contest)
    {
        contest.Status = ContestStatus.AcceptingEntries;
        contest.LifecycleStatus = ContestLifecycleStatus.Submission;
        contest.IsOpened = true;
        contest.IsReceptionClosed = false;
        contest.IsVoteClosed = false;
        contest.IsClosed = false;
    }

    public void CloseSubmissionAndStartModeration(Contest contest)
    {
        contest.Status = ContestStatus.Moderation;
        contest.LifecycleStatus = ContestLifecycleStatus.Submission;
        contest.IsReceptionClosed = true;
    }

    public void StartVoting(Contest contest)
    {
        if (contest.Entries == null || !contest.Entries.Any(e => e.ModerationStatus == ContestEntryModerationStatus.Approved && !e.IsClosed && !e.OutOfContest))
            throw new InvalidOperationException("Нельзя открыть голосование без допущенных работ.");

        foreach (var entry in contest.Entries.Where(e => e.ModerationStatus == ContestEntryModerationStatus.Approved && !e.IsClosed && !e.OutOfContest))
        {
            if (entry.EntryNumber <= 0)
                entry.EntryNumber = GetNextEntryNumber(contest);
        }

        contest.Status = ContestStatus.Voting;
        contest.LifecycleStatus = ContestLifecycleStatus.Voting;
        contest.IsReceptionClosed = true;
        contest.IsVoteClosed = false;
        contest.VoteDate ??= DateTime.Now;
    }

    public void CloseVotingAndCalculateResults(Contest contest)
    {
        RecalculateResults(contest);
        contest.Status = ContestStatus.Closed;
        contest.LifecycleStatus = ContestLifecycleStatus.Reveal;
        contest.IsVoteClosed = true;
        contest.IsClosed = true;
        contest.EndDate ??= DateTime.Now;
    }

    public ContestRevealSnapshot Reveal(IObjectSpace objectSpace, Contest contest, ApplicationUser? user, string? note = null)
    {
        RecalculateResults(contest);
        contest.IsRevealed = true;
        contest.Status = ContestStatus.Revealed;
        contest.LifecycleStatus = ContestLifecycleStatus.Reveal;

        var revealEngine = new ContestRevealEngine();
        return revealEngine.CreateSnapshot(objectSpace, contest, user, note ?? "Stage 20 reveal");
    }

    public void RecalculateResults(Contest contest)
    {
        var entries = contest.Entries?
            .Where(entry => entry.ModerationStatus == ContestEntryModerationStatus.Approved && !entry.IsClosed && !entry.OutOfContest)
            .ToList() ?? new();

        foreach (var entry in entries)
        {
            var countedRatings = entry.Ratings?
                .Where(rating => rating.IsCounted && !rating.IsPenalty)
                .ToList() ?? new();

            entry.TotalScore = countedRatings.Sum(rating => rating.Score + rating.PenaltyScore);
            entry.VoteCount = countedRatings.Count;
            entry.AverageScore = countedRatings.Count == 0 ? 0 : Math.Round((decimal)entry.TotalScore / countedRatings.Count, 2);
            entry.Rank = 0;
            entry.IsWinner = false;
        }

        var ordered = entries
            .OrderByDescending(entry => entry.TotalScore)
            .ThenByDescending(entry => entry.AverageScore)
            .ThenBy(entry => entry.EntryNumber <= 0 ? int.MaxValue : entry.EntryNumber)
            .ToList();

        var place = 1;
        foreach (var entry in ordered)
        {
            entry.Rank = place++;
            entry.IsWinner = entry.Rank == 1 && entry.TotalScore > 0;
        }
    }

    private static int GetNextEntryNumber(Contest contest)
    {
        var max = contest.Entries?
            .Where(entry => entry.EntryNumber > 0)
            .Select(entry => entry.EntryNumber)
            .DefaultIfEmpty(0)
            .Max() ?? 0;

        return max + 1;
    }
}
