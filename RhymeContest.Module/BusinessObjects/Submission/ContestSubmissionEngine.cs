using System;
using System.Linq;
using DevExpress.ExpressApp;
using RhymeContest.Module.BusinessObjects.Lifecycle;

namespace RhymeContest.Module.BusinessObjects.Submission;

public sealed class ContestSubmissionEngine
{
    public ContestSubmissionDecision CanAccept(ContestSubmissionRequest request)
    {
        if (request.Contest == null)
            return ContestSubmissionDecision.Deny("Не указан конкурс.");

        if (request.Author == null)
            return ContestSubmissionDecision.Deny("Не указан автор.");

        if (request.Topic == null)
            return ContestSubmissionDecision.Deny("Не указана тема.");

        if (request.Contest.LifecycleStatus != ContestLifecycleStatus.Submission)
            return ContestSubmissionDecision.Deny("Сейчас не идёт приём работ.");

        if (request.Contest.IsReceptionClosed)
            return ContestSubmissionDecision.Deny("Приём работ закрыт.");

        if (request.Contest.SubmissionEndsAt.HasValue && DateTime.Now > request.Contest.SubmissionEndsAt.Value)
            return ContestSubmissionDecision.Deny("Срок приёма работ истёк.");

        if (request.Topic.Contest != request.Contest && request.Topic.Contest?.ID != request.Contest.ID)
            return ContestSubmissionDecision.Deny("Тема относится к другому конкурсу.");

        if (request.IsPreviouslyPublished && !request.Topic.AllowsPreviouslyPublished)
            return ContestSubmissionDecision.Deny("Ранее опубликованные стихи разрешены только для бонусной темы.");

        if (request.Topic.IsBonus && request.Topic.RequiresMainEntryBeforeBonus && !HasAcceptedMainEntry(request.Contest, request.Author))
            return ContestSubmissionDecision.Deny("Бонусная работа принимается только после принятой работы автора на основную тему.");

        if (HasAlreadyAcceptedEntryForTopic(request.Contest, request.Author, request.Topic))
            return ContestSubmissionDecision.Deny("У автора уже есть принятая работа на эту тему.");

        return ContestSubmissionDecision.Allow();
    }

    public ContestEntry Accept(IObjectSpace objectSpace, ContestSubmissionRequest request, int? entryNumber = null)
    {
        var decision = CanAccept(request);
        if (!decision.IsAllowed)
            throw new InvalidOperationException(decision.Message);

        var entry = objectSpace.CreateObject<ContestEntry>();
        entry.Contest = request.Contest;
        entry.Author = request.Author;
        entry.Topic = request.Topic;
        entry.TopicName = request.Topic?.Text ?? string.Empty;
        entry.PoemTitle = request.PoemTitle;
        entry.PoemText = request.PoemText;
        entry.SourceUrl = request.SourceUrl;
        entry.IsPreviouslyPublished = request.IsPreviouslyPublished;
        entry.OutOfContest = request.OutOfContest;
        entry.EntryNumber = entryNumber ?? GetNextEntryNumber(request.Contest!);

        request.AcceptedEntry = entry;
        request.Status = ContestSubmissionStatus.Accepted;
        return entry;
    }

    public void Reject(ContestSubmissionRequest request, string reason)
    {
        request.Status = ContestSubmissionStatus.Rejected;
        request.HostComment = reason;
    }

    public void RequestClarification(ContestSubmissionRequest request, string comment)
    {
        request.Status = ContestSubmissionStatus.NeedsClarification;
        request.HostComment = comment;
    }

    private static bool HasAcceptedMainEntry(Contest contest, ApplicationUser author)
    {
        return contest.Entries != null && contest.Entries.Any(entry =>
            entry.Author != null &&
            (entry.Author == author || entry.Author.ID == author.ID) &&
            entry.Topic != null &&
            !entry.Topic.IsBonus &&
            !entry.OutOfContest &&
            !entry.IsClosed);
    }

    private static bool HasAlreadyAcceptedEntryForTopic(Contest contest, ApplicationUser author, ContestTopic topic)
    {
        return contest.Entries != null && contest.Entries.Any(entry =>
            entry.Author != null &&
            (entry.Author == author || entry.Author.ID == author.ID) &&
            entry.Topic != null &&
            (entry.Topic == topic || entry.Topic.ID == topic.ID) &&
            !entry.IsClosed);
    }

    private static int GetNextEntryNumber(Contest contest)
    {
        if (contest.Entries == null || contest.Entries.Count == 0)
            return 1;

        return contest.Entries.Max(x => x.EntryNumber) + 1;
    }
}
