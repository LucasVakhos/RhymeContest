using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Gamification;

[DefaultProperty(nameof(Title))]
[NavigationItem("Игровая экономика")]
[XafDisplayName("Ежедневная задача")]
public class DailyTask : BaseObject
{
    [XafDisplayName("Тип")]
    public virtual DailyTaskKind Kind { get; set; }

    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Описание")]
    public virtual string Description { get; set; } = "";

    [XafDisplayName("Цель")]
    public virtual int TargetValue { get; set; } = 1;

    [XafDisplayName("XP")]
    public virtual int XpReward { get; set; } = 10;

    [XafDisplayName("Активна")]
    public virtual bool IsActive { get; set; } = true;
}

[DefaultProperty(nameof(PublicCaption))]
[NavigationItem("Игровая экономика")]
[XafDisplayName("Прогресс ежедневной задачи")]
public class DailyTaskProgress : BaseObject
{
    [XafDisplayName("Пользователь")]
    public virtual ApplicationUser? User { get; set; }

    [XafDisplayName("Задача")]
    public virtual DailyTask? Task { get; set; }

    [XafDisplayName("Дата")]
    public virtual DateTime Date { get; set; } = DateTime.UtcNow.Date;

    [XafDisplayName("Прогресс")]
    public virtual int ProgressValue { get; set; }

    [XafDisplayName("Выполнена")]
    public virtual bool IsCompleted { get; set; }

    [XafDisplayName("Награда выдана")]
    public virtual bool RewardClaimed { get; set; }

    [NotMapped]
    [XafDisplayName("Задача")]
    public virtual string PublicCaption => $"{Task?.Title ?? "Задача"}: {ProgressValue}/{Task?.TargetValue ?? 1}";
}
