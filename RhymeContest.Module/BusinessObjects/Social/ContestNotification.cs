using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Social;

public enum ContestNotificationKind
{
    [XafDisplayName("Системное")]
    System = 0,
    [XafDisplayName("Работа принята")]
    EntryApproved = 1,
    [XafDisplayName("Работа отклонена")]
    EntryRejected = 2,
    [XafDisplayName("Началось голосование")]
    VotingStarted = 3,
    [XafDisplayName("Конкурс закрыт")]
    ContestClosed = 4,
    [XafDisplayName("Итоги опубликованы")]
    ResultsRevealed = 5,
    [XafDisplayName("Новый комментарий")]
    NewComment = 6
}

[DefaultProperty(nameof(Title))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Уведомление конкурса")]
public class ContestNotification : BaseObject
{
    public ContestNotification()
    {
        CreatedOn = DateTime.Now;
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Заголовок")]
    public virtual string Title { get; set; } = "";

    [FieldSize(FieldSizeAttribute.Unlimited)]
    [XafDisplayName("Текст")]
    public virtual string? Message { get; set; }

    [XafDisplayName("Тип")]
    public virtual ContestNotificationKind Kind { get; set; }

    [InverseProperty(nameof(Contest.Notifications))]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [InverseProperty(nameof(ContestEntry.Notifications))]
    [XafDisplayName("Работа")]
    public virtual ContestEntry? Entry { get; set; }

    [InverseProperty(nameof(ApplicationUser.ContestNotifications))]
    [XafDisplayName("Получатель")]
    public virtual ApplicationUser? Recipient { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; }

    [XafDisplayName("Прочитано")]
    public virtual DateTime? ReadOn { get; set; }

    [NotMapped]
    [Browsable(false)]
    public virtual bool IsRead => ReadOn.HasValue;
}
