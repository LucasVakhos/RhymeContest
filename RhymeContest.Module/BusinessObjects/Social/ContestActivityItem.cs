using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Social;

[DefaultProperty(nameof(Text))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Событие конкурса")]
public class ContestActivityItem : BaseObject
{
    public ContestActivityItem()
    {
        CreatedOn = DateTime.Now;
    }

    [InverseProperty(nameof(Contest.ActivityItems))]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [InverseProperty(nameof(ContestEntry.ActivityItems))]
    [XafDisplayName("Работа")]
    public virtual ContestEntry? Entry { get; set; }

    [XafDisplayName("Тип")]
    public virtual ContestNotificationKind Kind { get; set; }

    [FieldSize(FieldSizeAttribute.Unlimited)]
    [XafDisplayName("Текст")]
    public virtual string Text { get; set; } = "";

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; }
}
