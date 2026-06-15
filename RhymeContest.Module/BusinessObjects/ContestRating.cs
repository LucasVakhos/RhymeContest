using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects;

[DefaultProperty(nameof(Score))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Оценка")]
[Appearance("ContestRating.HideVoterAlwaysForReaders",
    TargetItems = nameof(Voter),
    Criteria = "Not IsCurrentUserInRole('Administrators') And Not IsCurrentUserInRole('Administrator') And Not IsCurrentUserInRole('Moderator')",
    Visibility = ViewItemVisibility.Hide)]
[Appearance("ContestRating.HideCommentBeforeClosed",
    TargetItems = nameof(Comment),
    Criteria = "ContestEntry.Contest.Status < 4 And Not IsCurrentUserInRole('Administrators') And Not IsCurrentUserInRole('Administrator') And Not IsCurrentUserInRole('Moderator')",
    Visibility = ViewItemVisibility.Hide)]
public class ContestRating : IntBaseObject
{
    public ContestRating()
    {
        Score = 3;
        RatedOn = DateTime.Now;
        CreatedOn = DateTime.Now;
        IsCounted = true;
    }

    public virtual int? ContestEntryId { get; set; }

    [ForeignKey(nameof(ContestEntryId))]
    [XafDisplayName("Работа")]
    public virtual ContestEntry? ContestEntry { get; set; }

    public virtual Guid? VoterId { get; set; }

    [ForeignKey(nameof(VoterId))]
    [XafDisplayName("Пользователь")]
    public virtual ApplicationUser? Voter { get; set; }

    [NotMapped]
    [XafDisplayName("Голосующий для читателей")]
    public virtual string PublicVoterName => "Голосующий скрыт";

    [NotMapped]
    [XafDisplayName("Комментарий для читателей")]
    public virtual string? PublicComment
    {
        get
        {
            var contest = ContestEntry?.Contest;
            if (contest == null || contest.Status < ContestStatus.Closed)
                return null;

            return Comment;
        }
    }

    [RuleRange(DefaultContexts.Save, 1, 5, CustomMessageTemplate = "Оценка должна быть от 1 до 5.")]
    [XafDisplayName("Оценка")]
    public virtual int Score { get; set; }

    [XafDisplayName("Комментарий")]
    public virtual string? Comment { get; set; }

    [XafDisplayName("Дата оценки")]
    public virtual DateTime RatedOn { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; }

    [XafDisplayName("Учитывается")]
    public virtual bool IsCounted { get; set; } = true;

    [XafDisplayName("Штраф")]
    public virtual bool IsPenalty { get; set; }

    [XafDisplayName("Причина штрафа")]
    public virtual string? PenaltyReason { get; set; }

    [XafDisplayName("IP голосующего")]
    public virtual string? VoterIpAddress { get; set; }

    [XafDisplayName("Отпечаток голоса")]
    public virtual string? VoteFingerprint { get; set; }

    [XafDisplayName("Firebird V_ID")]
    public virtual int? OldFirebirdVoteId { get; set; }

    [XafDisplayName("Firebird CV_ID")]
    public virtual int? OldFirebirdVoteSheetId { get; set; }

    [XafDisplayName("Штрафная оценка")]
    public virtual int PenaltyScore { get; set; }

    public override void OnSaving()
    {
        base.OnSaving();

        if (OldFirebirdVoteId.HasValue)
            return;

        SetAutoScoreIfLimitsExceeded();
    }

    private void SetAutoScoreIfLimitsExceeded()
    {
        if (ContestEntry == null || Voter == null)
            return;

        if (Score < 1 || Score > 5)
            throw new InvalidOperationException("Оценка должна быть от 1 до 5.");

        var contest = ContestEntry.Contest;
        if (contest == null)
            return;

        if (contest.Status != ContestStatus.Voting)
            throw new InvalidOperationException("Оценивать работы можно только на этапе голосования.");

        if (ContestEntry.Author == Voter)
            throw new InvalidOperationException("Автор не может оценивать собственную работу.");

        if (ContestEntry.OutOfContest || ContestEntry.IsClosed)
            throw new InvalidOperationException("Нельзя оценивать снятую работу или работу вне конкурса.");

        if (ContestEntry.ModerationStatus != ContestEntryModerationStatus.Approved)
            throw new InvalidOperationException("Нельзя оценивать работу, не допущенную модератором.");

        var objectSpace = ((IObjectSpaceLink)this).ObjectSpace;
        if (objectSpace == null)
            return;

        var existingRatings = objectSpace.GetObjects<ContestRating>(
            CriteriaOperator.Parse("Voter = ? AND ContestEntry.Contest = ?", Voter, contest));

        var sameEntryCount = 0;
        var sameScoreCount = 0;

        foreach (ContestRating rating in existingRatings)
        {
            if (ReferenceEquals(rating, this))
                continue;

            if (rating.ContestEntry == ContestEntry)
                sameEntryCount++;

            if (rating.Score == Score)
                sameScoreCount++;
        }

        if (sameEntryCount > 0)
            throw new InvalidOperationException("Одна работа может получить только одну оценку от одного голосующего.");

        if (sameScoreCount > 0)
            throw new InvalidOperationException("Лимит 5-1 нарушен: каждую оценку от 5 до 1 можно использовать только один раз.");
    }
}
