using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using RhymeContest.Module.BusinessObjects.Social;
using RhymeContest.Module.BusinessObjects.Lifecycle;


namespace RhymeContest.Module.BusinessObjects;

public enum ContestEntryModerationStatus
{
    [XafDisplayName("Ожидает модерации")]
    Pending = 0,

    [XafDisplayName("Допущено")]
    Approved = 1,

    [XafDisplayName("Отклонено")]
    Rejected = 2
}

[DefaultProperty(nameof(PoemTitle))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Стих")]
[Appearance("ContestEntry.HideAuthorBeforeReveal",
    TargetItems = nameof(Author),
    Criteria = "Contest.IsRevealed = False And Not IsCurrentUserInRole('Administrators') And Not IsCurrentUserInRole('Administrator') And Not IsCurrentUserInRole('Moderator')",
    Visibility = ViewItemVisibility.Hide)]
[Appearance("ContestEntry.LockAfterVotingStarted",
    TargetItems = "TopicName;PoemTitle;PoemText;Picture;Author;OutOfContest;IsClosed;SourceUrl",
    Criteria = "Contest.Status >= 3",
    Enabled = false)]
public class ContestEntry : IntBaseObject
{
    public ContestEntry()
    {
        Ratings = new ObservableCollection<ContestRating>();
        Comments = new ObservableCollection<ContestComment>();
        Notifications = new ObservableCollection<ContestNotification>();
        Favorites = new ObservableCollection<ContestFavorite>();
        ActivityItems = new ObservableCollection<ContestActivityItem>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название темы")]
    public virtual string TopicName { get; set; } = "";

    [XafDisplayName("Тема конкурса")]
    public virtual ContestTopic? Topic { get; set; }


    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название стиха")]
    public virtual string PoemTitle { get; set; } = "";

    [XafDisplayName("Текст стиха")]
    public virtual string? PoemText { get; set; }

    [XafDisplayName("Статус модерации")]
    public virtual ContestEntryModerationStatus ModerationStatus { get; set; } = ContestEntryModerationStatus.Pending;

    [XafDisplayName("Дата модерации")]
    public virtual DateTime? ModeratedOn { get; set; }

    [XafDisplayName("Комментарий модератора")]
    public virtual string? ModerationComment { get; set; }

    [XafDisplayName("Картинка")]
    public virtual byte[]? Picture { get; set; }

    [InverseProperty(nameof(Contest.Entries))]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [InverseProperty(nameof(ApplicationUser.ContestEntries))]
    [XafDisplayName("Автор")]
    public virtual ApplicationUser? Author { get; set; }

    [InverseProperty(nameof(ContestRating.ContestEntry))]
    [XafDisplayName("Оценки")]
    public virtual IList<ContestRating> Ratings { get; set; }

    [InverseProperty(nameof(ContestComment.Entry))]
    [XafDisplayName("Комментарии")]
    public virtual IList<ContestComment> Comments { get; set; }

    [InverseProperty(nameof(ContestNotification.Entry))]
    [XafDisplayName("Уведомления")]
    public virtual IList<ContestNotification> Notifications { get; set; }

    [InverseProperty(nameof(ContestFavorite.Entry))]
    [XafDisplayName("В избранном")]
    public virtual IList<ContestFavorite> Favorites { get; set; }

    [InverseProperty(nameof(ContestActivityItem.Entry))]
    [XafDisplayName("Лента событий")]
    public virtual IList<ContestActivityItem> ActivityItems { get; set; }

    [Browsable(false)]
    public virtual int ScoreSum
    {
        get
        {
            if (Ratings == null)
                return 0;

            return Ratings.Where(rating => rating.IsCounted).Sum(rating => rating.Score);
        }
    }

    [NotMapped]
    [XafDisplayName("Публичный номер")]
    public virtual string PublicNumber => EntryNumber > 0 ? EntryNumber.ToString("000") : "---";

    [NotMapped]
    [XafDisplayName("Автор для читателей")]
    public virtual string PublicAuthorName
    {
        get
        {
            if (Contest == null || !Contest.IsRevealed && Contest.Status != ContestStatus.Revealed && Contest.Status != ContestStatus.Archived)
                return "Автор скрыт";

            return Author?.DisplayName ?? Author?.UserName ?? "Автор не указан";
        }
    }

    [XafDisplayName("Сумма баллов")]
    public virtual int TotalScore { get; set; }

    [XafDisplayName("Количество оценок")]
    public virtual int VoteCount { get; set; }

    [XafDisplayName("Средняя оценка")]
    public virtual decimal AverageScore { get; set; }

    [XafDisplayName("Место")]
    public virtual int Rank { get; set; }

    [XafDisplayName("Победитель")]
    public virtual bool IsWinner { get; set; }

    [XafDisplayName("Firebird CD_ID")]
    public virtual int? OldFirebirdEntryId { get; set; }

    [XafDisplayName("Firebird R_ID")]
    public virtual int? OldFirebirdRhymeId { get; set; }

    [XafDisplayName("Firebird P_ID")]
    public virtual int? OldFirebirdPoetId { get; set; }

    [XafDisplayName("Firebird CT_ID")]
    public virtual int? OldFirebirdTopicId { get; set; }

    [XafDisplayName("Номер работы")]
    public virtual int EntryNumber { get; set; }

    [XafDisplayName("Вне конкурса")]
    public virtual bool OutOfContest { get; set; }

    [XafDisplayName("Ранее опубликовано")]
    public virtual bool IsPreviouslyPublished { get; set; }

    [XafDisplayName("Снято")]
    public virtual bool IsClosed { get; set; }

    [XafDisplayName("Рейтинг")]
    public virtual int ImportedRate { get; set; }

    [XafDisplayName("Ссылка на источник")]
    public virtual string? SourceUrl { get; set; }

    public override void OnSaving()
    {
        base.OnSaving();

        if (Contest == null || OldFirebirdEntryId.HasValue)
            return;

        if ((Contest.Status == ContestStatus.Voting || Contest.Status == ContestStatus.Closed || Contest.Status == ContestStatus.Revealed || Contest.Status == ContestStatus.Archived)
            && ModerationStatus != ContestEntryModerationStatus.Approved)
            throw new InvalidOperationException("К голосованию допускаются только одобренные модератором работы.");

    }
}
