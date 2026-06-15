using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Publishing;

[DefaultProperty(nameof(Text))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Комментарий к стиху")]
public class PoemComment : BaseObject
{
    public PoemComment()
    {
        Replies = new ObservableCollection<PoemComment>();
        Likes = new ObservableCollection<PoemCommentLike>();
    }

    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Автор")]
    public virtual ApplicationUser? Author { get; set; }

    [XafDisplayName("Родительский комментарий")]
    public virtual PoemComment? ParentComment { get; set; }

    [Browsable(false)]
    public virtual IList<PoemComment> Replies { get; set; }

    [Browsable(false)]
    public virtual IList<PoemCommentLike> Likes { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Текст")]
    public virtual string Text { get; set; } = "";

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Скрыт")]
    public virtual bool IsHidden { get; set; }

    [XafDisplayName("Модераторский")]
    public virtual bool IsModeratorComment { get; set; }
}
