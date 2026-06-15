using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;

namespace RhymeContest.Module.BusinessObjects.Security;

[DefaultClassOptions]
[XafDisplayName("Правило лимита оценки")]
public class ContestScoreLimitRule : IntBaseObject
{
    [XafDisplayName("Конкурс")]
    public virtual Contest Contest { get; set; } = null!;

    [RuleRange(DefaultContexts.Save, 1, 5, CustomMessageTemplate = "Оценка должна быть от 1 до 5.")]
    [XafDisplayName("Оценка")]
    public virtual int Score { get; set; }

    /// <summary>
    /// Если IsUnlimited == false, это максимальное количество таких оценок в одном бюллетене.
    /// Limit = 0 означает, что эту оценку использовать нельзя.
    /// </summary>
    [XafDisplayName("Лимит")]
    public virtual int Limit { get; set; }

    [XafDisplayName("Без лимита")]
    public virtual bool IsUnlimited { get; set; }

    /// <summary>
    /// Обычно это оценка 3: когда лимитные баллы закончились,
    /// всем оставшимся работам автоматически ставится default-оценка.
    /// </summary>
    [XafDisplayName("Оценка по умолчанию")]
    public virtual bool IsDefaultWhenLimitExceeded { get; set; }

    [XafDisplayName("Описание")]
    public virtual string DisplayText => IsUnlimited
        ? $"{Score} — без лимита"
        : $"{Score} — лимит {Limit}";
}
