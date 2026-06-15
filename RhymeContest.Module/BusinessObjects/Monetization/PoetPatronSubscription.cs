using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Monetization;

[DefaultProperty(nameof(DisplayText))]
[NavigationItem("Монетизация")]
[XafDisplayName("Подписка патрона")]
public class PoetPatronSubscription : BaseObject
{
    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Патрон")]
    public virtual ApplicationUser? Patron { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Автор")]
    public virtual ApplicationUser? Author { get; set; }

    [XafDisplayName("Сумма в месяц")]
    public virtual decimal MonthlyAmount { get; set; }

    [XafDisplayName("Валюта")]
    public virtual string Currency { get; set; } = "RUB";

    [XafDisplayName("Начало")]
    public virtual DateTime StartedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Окончание")]
    public virtual DateTime? EndsOn { get; set; }

    [XafDisplayName("Активна")]
    public virtual bool IsActive { get; set; } = true;

    [NotMapped]
    [XafDisplayName("Описание")]
    public virtual string DisplayText => $"{Patron?.PublicPoetName ?? "Патрон"} → {Author?.PublicPoetName ?? "Автор"}: {MonthlyAmount:0.##} {Currency}/мес";
}
