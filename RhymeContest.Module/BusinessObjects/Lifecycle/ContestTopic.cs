using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.BusinessObjects.Lifecycle;

[DefaultProperty(nameof(Text))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Тема конкурса")]
public class ContestTopic : IntBaseObject
{
    public ContestTopic()
    {
        Entries = new ObservableCollection<ContestEntry>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [InverseProperty(nameof(Contest.Topics))]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [XafDisplayName("Номер темы")]
    public virtual int Number { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Тема")]
    public virtual string Text { get; set; } = "";

    [XafDisplayName("Тип")]
    public virtual ContestTopicKind Kind { get; set; }

    [XafDisplayName("Бонусная")]
    public virtual bool IsBonus { get; set; }

    [XafDisplayName("Можно ранее опубликованное")]
    public virtual bool AllowsPreviouslyPublished { get; set; }

    [XafDisplayName("Требует работу на основную тему")]
    public virtual bool RequiresMainEntryBeforeBonus { get; set; }

    [XafDisplayName("Правила темы")]
    public virtual string? RulesText { get; set; }

    [XafDisplayName("Предложение-источник")]
    public virtual ContestTopicSuggestion? SourceSuggestion { get; set; }

    [XafDisplayName("Автор / предложил")]
    public virtual ApplicationUser? ProposedBy { get; set; }

    [InverseProperty(nameof(ContestEntry.Topic))]
    [XafDisplayName("Работы по теме")]
    public virtual IList<ContestEntry> Entries { get; set; }
}
