using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Monetization;

[DefaultProperty(nameof(DisplayText))]
[NavigationItem("Монетизация")]
[XafDisplayName("Донат автору")]
public class PoetDonation : BaseObject
{
    [XafDisplayName("От пользователя")]
    public virtual ApplicationUser? FromUser { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Автору")]
    public virtual ApplicationUser? ToAuthor { get; set; }

    [XafDisplayName("Сумма")]
    public virtual decimal Amount { get; set; }

    [XafDisplayName("Валюта")]
    public virtual string Currency { get; set; } = "RUB";

    [XafDisplayName("Сообщение")]
    public virtual string? Message { get; set; }

    [XafDisplayName("Дата")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    [Browsable(false)]
    public virtual bool IsHidden { get; set; }

    [XafDisplayName("Описание")]
    public virtual string DisplayText => $"{Amount:0.##} {Currency} → {ToAuthor?.PublicPoetName ?? "автор"}";
}
