using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using RhymeContest.Module.BusinessObjects.Reveal;
using RhymeContest.Module.BusinessObjects.Social;
using RhymeContest.Module.BusinessObjects.Monetization;
using RhymeContest.Module.BusinessObjects.Lifecycle;

namespace RhymeContest.Module.BusinessObjects;

public enum ContestStatus
{
    [XafDisplayName("Черновик")]
    Draft = 0,

    [XafDisplayName("Приём работ")]
    AcceptingEntries = 1,

    [XafDisplayName("Модерация")]
    Moderation = 2,

    [XafDisplayName("Голосование")]
    Voting = 3,

    [XafDisplayName("Голосование закрыто")]
    Closed = 4,

    [XafDisplayName("Авторы раскрыты")]
    Revealed = 5,

    [XafDisplayName("Архив")]
    Archived = 6,

    // Совместимость со старым кодом и старыми данными.
    [Obsolete("Use Draft.")]
    Announced = Draft,

    [Obsolete("Use AcceptingEntries.")]
    Open = AcceptingEntries,

    [Obsolete("Use Voting.")]
    VotingOpen = Voting,

    [Obsolete("Use Closed.")]
    Results = Closed
}

[DefaultProperty(nameof(Title))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Конкурс")]
public class Contest : IntBaseObject
{
    public Contest()
    {
        Entries = new ObservableCollection<ContestEntry>();
        Memberships = new ObservableCollection<Security.ContestMembership>();
        RevealSnapshots = new ObservableCollection<ContestRevealSnapshot>();
        Notifications = new ObservableCollection<ContestNotification>();
        Favorites = new ObservableCollection<ContestFavorite>();
        ActivityItems = new ObservableCollection<ContestActivityItem>();
        Topics = new ObservableCollection<ContestTopic>();
        TopicSuggestions = new ObservableCollection<ContestTopicSuggestion>();
        Status = ContestStatus.Draft;
        Visibility = ContestVisibility.Public;
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название конкурса")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Описание конкурса")]
    public virtual string? Description { get; set; }

    [XafDisplayName("Статус конкурса")]
    public virtual ContestStatus Status { get; set; }

    [XafDisplayName("Дата открытия")]
    public virtual DateTime? StartDate { get; set; }

    [XafDisplayName("Дата голосования")]
    public virtual DateTime? VoteDate { get; set; }

    [XafDisplayName("Приём работ до")]
    public virtual DateTime? SubmissionEndsAt { get; set; }

    [XafDisplayName("Дата завершения")]
    public virtual DateTime? EndDate { get; set; }

    [XafDisplayName("Видимость")]
    public virtual ContestVisibility Visibility { get; set; } = ContestVisibility.Public;

    [XafDisplayName("Этап конкурса")]
    public virtual ContestLifecycleStatus LifecycleStatus { get; set; } = ContestLifecycleStatus.Draft;

    [XafDisplayName("Ведущий конкурса")]
    public virtual ApplicationUser? Host { get; set; }

    [XafDisplayName("Закрытый конкурс: код приглашения")]
    public virtual string? InviteCode { get; set; }


    [InverseProperty(nameof(ContestTopic.Contest))]
    [XafDisplayName("Темы конкурса")]
    public virtual IList<ContestTopic> Topics { get; set; }

    [InverseProperty(nameof(ContestTopicSuggestion.Contest))]
    [XafDisplayName("Предложения тем")]
    public virtual IList<ContestTopicSuggestion> TopicSuggestions { get; set; }

    [InverseProperty(nameof(ContestEntry.Contest))]
    [XafDisplayName("Работы конкурса")]
    public virtual IList<ContestEntry> Entries { get; set; }

    [InverseProperty(nameof(Security.ContestMembership.Contest))]
    [XafDisplayName("Участники конкурса")]
    public virtual IList<Security.ContestMembership> Memberships { get; set; }

    [InverseProperty(nameof(ContestRevealSnapshot.Contest))]
    [XafDisplayName("Снимки итогов")]
    public virtual IList<ContestRevealSnapshot> RevealSnapshots { get; set; }

    [NotMapped]
    [XafDisplayName("Комментарии")]
    public virtual IEnumerable<ContestComment> Comments => Entries?.SelectMany(entry => entry.Comments ?? Array.Empty<ContestComment>()) ?? Array.Empty<ContestComment>();

    [InverseProperty(nameof(ContestNotification.Contest))]
    [XafDisplayName("Уведомления")]
    public virtual IList<ContestNotification> Notifications { get; set; }

    [InverseProperty(nameof(ContestFavorite.Contest))]
    [XafDisplayName("Избранное")]
    public virtual IList<ContestFavorite> Favorites { get; set; }

    [InverseProperty(nameof(ContestActivityItem.Contest))]
    [XafDisplayName("Лента событий")]
    public virtual IList<ContestActivityItem> ActivityItems { get; set; }

    [XafDisplayName("Firebird C_ID")]
    public virtual int? OldFirebirdContestId { get; set; }

    [XafDisplayName("Firebird CN_ID")]
    public virtual int? OldFirebirdContestNameId { get; set; }

    [XafDisplayName("Номер конкурса")]
    public virtual int ContestNumber { get; set; }

    [XafDisplayName("Firebird ID ведущего")]
    public virtual int? OldOwnerPoetId { get; set; }

    [XafDisplayName("Открыт")]
    public virtual bool IsOpened { get; set; }

    [XafDisplayName("Приём закрыт")]
    public virtual bool IsReceptionClosed { get; set; }

    [XafDisplayName("Голосование закрыто")]
    public virtual bool IsVoteClosed { get; set; }

    [XafDisplayName("Авторы раскрыты")]
    public virtual bool IsRevealed { get; set; }

    [XafDisplayName("Закрыт")]
    public virtual bool IsClosed { get; set; }
}
