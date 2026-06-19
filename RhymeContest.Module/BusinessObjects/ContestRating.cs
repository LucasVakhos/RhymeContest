using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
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

        ValidateRatingInvariant();
    }

    private void ValidateRatingInvariant()
    {
        if (IsPenalty)
            return;

        if (Score < 1 || Score > 5)
            throw new InvalidOperationException("Оценка должна быть от 1 до 5.");

        if (ContestEntry == null)
            throw new InvalidOperationException("Для оценки не указана работа.");

        var contest = ContestEntry.Contest;
        if (contest == null)
            throw new InvalidOperationException("Для оценки не указан конкурс.");

        if (contest.Status != ContestStatus.Voting)
            throw new InvalidOperationException("Оценивать работы можно только на этапе голосования.");

        if (ContestEntry.OutOfContest || ContestEntry.IsClosed)
            throw new InvalidOperationException("Нельзя оценивать снятую работу или работу вне конкурса.");

        if (ContestEntry.ModerationStatus != ContestEntryModerationStatus.Approved)
            throw new InvalidOperationException("Нельзя оценивать работу, не допущенную модератором.");

        // Self-vote разрешён предметной логикой: голос сохраняется, но IsCounted=false.
        // Это важно, чтобы автор не раскрывал себя отказом от голосования за свою работу.
        if (Voter != null && ContestEntry.Author != null && ContestEntry.Author.ID == Voter.ID)
            IsCounted = false;

        EnsureNoDuplicateVoteInObjectSpace();
    }

    private void EnsureNoDuplicateVoteInObjectSpace()
    {
        var objectSpace = ((IObjectSpaceLink)this).ObjectSpace;
        if (objectSpace == null || ContestEntry == null)
            return;

        var entryId = ContestEntry.ID;
        var query = objectSpace.GetObjectsQuery<ContestRating>()
            .Where(x =>
                x.ContestEntry != null &&
                x.ContestEntry.ID == entryId &&
                !x.IsPenalty);

        if (ID != 0)
            query = query.Where(x => x.ID != ID);

        if (Voter != null)
        {
            var voterId = Voter.ID;
            if (query.Any(x => x.Voter != null && x.Voter.ID == voterId))
                throw new InvalidOperationException("Одна работа может получить только одну оценку от одного голосующего.");
        }

        if (!string.IsNullOrWhiteSpace(VoteFingerprint))
        {
            var fingerprint = VoteFingerprint;
            if (query.Any(x => x.VoteFingerprint == fingerprint))
                throw new InvalidOperationException("За эту работу уже был принят голос с таким отпечатком.");
        }
    }
}
