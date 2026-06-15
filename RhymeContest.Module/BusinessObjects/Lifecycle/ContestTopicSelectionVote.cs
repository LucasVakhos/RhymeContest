using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

[DefaultProperty(nameof(Decision))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Голос за тему")]
public class ContestTopicSelectionVote : IntBaseObject
{
    public ContestTopicSelectionVote()
    {
        CreatedOn = DateTime.Now;
        Decision = TopicSelectionVoteDecision.Approve;
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [InverseProperty(nameof(ContestTopicSuggestion.Votes))]
    [XafDisplayName("Предложение темы")]
    public virtual ContestTopicSuggestion? Suggestion { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Голосующий")]
    public virtual ApplicationUser? Voter { get; set; }

    [XafDisplayName("Решение")]
    public virtual TopicSelectionVoteDecision Decision { get; set; }

    [XafDisplayName("Комментарий")]
    public virtual string? Comment { get; set; }

    [XafDisplayName("Дата голоса")]
    public virtual DateTime CreatedOn { get; set; }
}
