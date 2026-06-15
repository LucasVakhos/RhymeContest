using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using RhymeContest.Module.BusinessObjects.Publishing;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace RhymeContest.Module.BusinessObjects.Monetization;

[DefaultProperty(nameof(Title))]
[NavigationItem("Издательство")]
[XafDisplayName("Сборник")]
public class Anthology : BaseObject
{
    public Anthology()
    {
        Entries = new ObservableCollection<AnthologyEntry>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Описание")]
    public virtual string? Description { get; set; }

    [XafDisplayName("Тип")]
    public virtual AnthologyKind Kind { get; set; } = AnthologyKind.Custom;

    [XafDisplayName("Создатель")]
    public virtual ApplicationUser? CreatedBy { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Опубликовано")]
    public virtual DateTime? PublishedOn { get; set; }

    [XafDisplayName("Опубликован")]
    public virtual bool IsPublished { get; set; }

    [XafDisplayName("Элементы")]
    public virtual IList<AnthologyEntry> Entries { get; set; }

    [NotMapped]
    [XafDisplayName("Стихов")]
    public virtual int PoemsCount => Entries?.Count ?? 0;

    [NotMapped]
    [XafDisplayName("Авторы")]
    public virtual string AuthorsLine => string.Join(", ", Entries?.Select(x => x.Poem?.PublicAuthorName).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Take(5) ?? Array.Empty<string>());
}

[DefaultProperty(nameof(DisplayText))]
[NavigationItem("Издательство")]
[XafDisplayName("Стих в сборнике")]
public class AnthologyEntry : BaseObject
{
    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Сборник")]
    public virtual Anthology? Anthology { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Порядок")]
    public virtual int SortOrder { get; set; }

    [XafDisplayName("Редакторская заметка")]
    public virtual string? EditorNote { get; set; }

    [NotMapped]
    [XafDisplayName("Описание")]
    public virtual string DisplayText => $"{SortOrder:000}. {Poem?.Title ?? "Стих"}";
}
