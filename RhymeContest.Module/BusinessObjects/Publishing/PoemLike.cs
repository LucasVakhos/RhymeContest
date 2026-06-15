using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Publishing;

[DefaultProperty(nameof(CreatedOn))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Лайк стиха")]
public class PoemLike : BaseObject
{
    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Пользователь")]
    public virtual ApplicationUser? User { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

[DefaultProperty(nameof(CreatedOn))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Лайк комментария")]
public class PoemCommentLike : BaseObject
{
    [XafDisplayName("Комментарий")]
    public virtual PoemComment? Comment { get; set; }

    [XafDisplayName("Пользователь")]
    public virtual ApplicationUser? User { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
