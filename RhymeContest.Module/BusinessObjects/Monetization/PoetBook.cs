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
[XafDisplayName("Книга автора")]
public class PoetBook : BaseObject
{
    public PoetBook()
    {
        Chapters = new ObservableCollection<PoetBookChapter>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Автор")]
    public virtual ApplicationUser? Author { get; set; }

    [XafDisplayName("Описание")]
    public virtual string? Description { get; set; }

    [XafDisplayName("Обложка / URL")]
    public virtual string? CoverUrl { get; set; }

    [XafDisplayName("Статус")]
    public virtual PoetBookStatus Status { get; set; } = PoetBookStatus.Draft;

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Опубликовано")]
    public virtual DateTime? PublishedOn { get; set; }

    [XafDisplayName("Главы")]
    public virtual IList<PoetBookChapter> Chapters { get; set; }

    [NotMapped]
    [XafDisplayName("Глав")]
    public virtual int ChaptersCount => Chapters?.Count ?? 0;
}

[DefaultProperty(nameof(Title))]
[NavigationItem("Издательство")]
[XafDisplayName("Глава книги")]
public class PoetBookChapter : BaseObject
{
    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Книга")]
    public virtual PoetBook? Book { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Порядок")]
    public virtual int SortOrder { get; set; }

    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Текст главы")]
    public virtual string? CustomText { get; set; }

    [NotMapped]
    [XafDisplayName("Кратко")]
    public virtual string Preview => Poem?.PreviewText ?? (CustomText?.Length > 180 ? CustomText.Substring(0, 180) + "..." : CustomText ?? "");
}
