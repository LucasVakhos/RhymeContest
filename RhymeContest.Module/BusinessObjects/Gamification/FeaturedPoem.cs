using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using RhymeContest.Module.BusinessObjects.Publishing;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Gamification;

[DefaultProperty(nameof(Title))]
[NavigationItem("Игровая экономика")]
[XafDisplayName("Рекомендованный стих")]
public class FeaturedPoem : BaseObject
{
    [XafDisplayName("Тип")]
    public virtual FeaturedPoemKind Kind { get; set; }

    [XafDisplayName("Заголовок")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Дата начала")]
    public virtual DateTime StartsOn { get; set; } = DateTime.UtcNow.Date;

    [XafDisplayName("Дата окончания")]
    public virtual DateTime? EndsOn { get; set; }

    [XafDisplayName("Активно")]
    public virtual bool IsActive { get; set; } = true;
}
