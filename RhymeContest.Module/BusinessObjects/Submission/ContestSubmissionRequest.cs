using System;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using RhymeContest.Module.BusinessObjects.Lifecycle;

namespace RhymeContest.Module.BusinessObjects.Submission;

[DefaultClassOptions]
[NavigationItem("Конкурсы")]
[XafDisplayName("Заявка на работу")]
public class ContestSubmissionRequest : IntBaseObject
{
    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Автор")]
    public virtual ApplicationUser? Author { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Тема")]
    public virtual ContestTopic? Topic { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название")]
    public virtual string PoemTitle { get; set; } = string.Empty;

    [XafDisplayName("Текст")]
    public virtual string? PoemText { get; set; }

    [XafDisplayName("Источник/ссылка")]
    public virtual string? SourceUrl { get; set; }

    [XafDisplayName("Ранее опубликовано")]
    public virtual bool IsPreviouslyPublished { get; set; }

    [XafDisplayName("Получено от автора")]
    public virtual DateTime ReceivedAt { get; set; } = DateTime.Now;

    [XafDisplayName("Статус")]
    public virtual ContestSubmissionStatus Status { get; set; } = ContestSubmissionStatus.Received;

    [XafDisplayName("Комментарий ведущего")]
    public virtual string? HostComment { get; set; }

    [XafDisplayName("Принятая работа")]
    public virtual ContestEntry? AcceptedEntry { get; set; }

    [XafDisplayName("Вне конкурса")]
    public virtual bool OutOfContest { get; set; }
}
