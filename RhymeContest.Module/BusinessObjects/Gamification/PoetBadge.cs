using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Gamification;

[DefaultProperty(nameof(Title))]
[NavigationItem("Игровая экономика")]
[XafDisplayName("Значок поэта")]
public class PoetBadge : BaseObject
{
    [XafDisplayName("Тип")]
    public virtual BadgeKind Kind { get; set; }

    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Описание")]
    public virtual string Description { get; set; } = "";

    [XafDisplayName("Иконка")]
    public virtual string Icon { get; set; } = "🏅";

    [XafDisplayName("XP")]
    public virtual int XpReward { get; set; }
}

[DefaultProperty(nameof(PublicCaption))]
[NavigationItem("Игровая экономика")]
[XafDisplayName("Выданный значок")]
public class PoetBadgeAward : BaseObject
{
    [XafDisplayName("Пользователь")]
    public virtual ApplicationUser? User { get; set; }

    [XafDisplayName("Значок")]
    public virtual PoetBadge? Badge { get; set; }

    [XafDisplayName("Тип")]
    public virtual BadgeKind Kind { get; set; }

    [XafDisplayName("Дата выдачи")]
    public virtual DateTime AwardedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Основание")]
    public virtual string Reason { get; set; } = "";

    [NotMapped]
    [XafDisplayName("Значок")]
    public virtual string PublicCaption => Badge != null ? $"{Badge.Icon} {Badge.Title}" : Kind.ToString();
}
