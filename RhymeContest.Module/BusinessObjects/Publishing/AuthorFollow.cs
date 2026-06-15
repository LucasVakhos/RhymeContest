using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Publishing;

[DefaultProperty(nameof(CreatedOn))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Подписка на автора")]
public class AuthorFollow : BaseObject
{
    [XafDisplayName("Кто подписался")]
    public virtual ApplicationUser? Follower { get; set; }

    [XafDisplayName("На кого подписался")]
    public virtual ApplicationUser? Following { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
