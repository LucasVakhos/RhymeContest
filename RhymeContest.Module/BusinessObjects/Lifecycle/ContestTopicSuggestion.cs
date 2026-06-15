using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

[DefaultProperty(nameof(Text))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Предложение темы")]
public class ContestTopicSuggestion : IntBaseObject
{
    public ContestTopicSuggestion()
    {
        CreatedOn = DateTime.Now;
        Status = TopicSuggestionStatus.Proposed;
        Votes = new ObservableCollection<ContestTopicSelectionVote>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [InverseProperty(nameof(Contest.TopicSuggestions))]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Текст темы")]
    public virtual string Text { get; set; } = "";

    [XafDisplayName("Тип темы")]
    public virtual ContestTopicKind Kind { get; set; }

    [XafDisplayName("Предложил")]
    public virtual ApplicationUser? SuggestedBy { get; set; }

    [XafDisplayName("От победителя")]
    public virtual bool IsWinnerPriority { get; set; }

    [XafDisplayName("Комментарий / автор строки")]
    public virtual string? SourceNote { get; set; }

    [XafDisplayName("Статус")]
    public virtual TopicSuggestionStatus Status { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; }

    [InverseProperty(nameof(ContestTopicSelectionVote.Suggestion))]
    [XafDisplayName("Голоса по теме")]
    public virtual IList<ContestTopicSelectionVote> Votes { get; set; }

    [Browsable(false)]
    public virtual int ApproveCount => Votes?.Count(v => v.Decision == TopicSelectionVoteDecision.Approve) ?? 0;

    [Browsable(false)]
    public virtual int RejectCount => Votes?.Count(v => v.Decision == TopicSelectionVoteDecision.Reject) ?? 0;

    [Browsable(false)]
    public virtual int ShortListScore => ApproveCount - RejectCount + (IsWinnerPriority ? 100 : 0);
}
