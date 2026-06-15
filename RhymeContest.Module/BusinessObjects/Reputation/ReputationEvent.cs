using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Reputation;

[DefaultClassOptions]
[NavigationItem("Конкурсы")]
[DefaultProperty(nameof(Comment))]
[XafDisplayName("Событие репутации")]
public class ReputationEvent : IntBaseObject
{
    [XafDisplayName("Пользователь")]
    public virtual ApplicationUser User { get; set; } = null!;

    [XafDisplayName("Тип события")]
    public virtual ReputationEventType EventType { get; set; }

    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [XafDisplayName("Работа")]
    public virtual ContestEntry? ContestEntry { get; set; }

    [XafDisplayName("Баллы репутации")]
    public virtual int Points { get; set; }

    [XafDisplayName("Комментарий")]
    public virtual string? Comment { get; set; }

    [XafDisplayName("Дата")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.Now;
}
