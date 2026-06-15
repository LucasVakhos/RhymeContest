using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Publishing;

public enum PoetryActivityKind
{
    [XafDisplayName("Опубликован стих")]
    PoemPublished = 0,

    [XafDisplayName("Новый комментарий")]
    PoemCommented = 1,

    [XafDisplayName("Новая подписка")]
    AuthorFollowed = 2,

    [XafDisplayName("Сборник обновлён")]
    CollectionUpdated = 3
}

[DefaultProperty(nameof(Title))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Событие поэтического портала")]
public class PoetryActivityItem : BaseObject
{
    [XafDisplayName("Тип")]
    public virtual PoetryActivityKind Kind { get; set; }

    [XafDisplayName("Заголовок")]
    public virtual string Title { get; set; } = "";

    [XafDisplayName("Текст")]
    public virtual string? Text { get; set; }

    [XafDisplayName("Автор")]
    public virtual ApplicationUser? Actor { get; set; }

    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
