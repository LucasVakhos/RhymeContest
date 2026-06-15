using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Publishing;

public enum PoemCollectionVisibility
{
    [XafDisplayName("Личная")]
    Private = 0,

    [XafDisplayName("Публичная")]
    Public = 1
}

[DefaultProperty(nameof(Title))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Сборник стихов")]
public class PoemCollection : BaseObject
{
    public PoemCollection()
    {
        Items = new ObservableCollection<PoemCollectionItem>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Описание")]
    public virtual string? Description { get; set; }

    [XafDisplayName("Владелец")]
    public virtual ApplicationUser? Owner { get; set; }

    [XafDisplayName("Видимость")]
    public virtual PoemCollectionVisibility Visibility { get; set; } = PoemCollectionVisibility.Private;

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Стихи")]
    public virtual IList<PoemCollectionItem> Items { get; set; }
}

[DefaultProperty(nameof(AddedOn))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Стих в сборнике")]
public class PoemCollectionItem : BaseObject
{
    [XafDisplayName("Сборник")]
    public virtual PoemCollection? Collection { get; set; }

    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Добавлено")]
    public virtual DateTime AddedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Порядок")]
    public virtual int SortOrder { get; set; }
}
