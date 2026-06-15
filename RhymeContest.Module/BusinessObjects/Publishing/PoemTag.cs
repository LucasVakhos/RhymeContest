using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace RhymeContest.Module.BusinessObjects.Publishing;

[DefaultProperty(nameof(Name))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Тег")]
public class PoemTag : BaseObject
{
    public PoemTag()
    {
        Poems = new ObservableCollection<PoemTagLink>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название")]
    public virtual string Name { get; set; } = "";

    [XafDisplayName("Слаг")]
    public virtual string? Slug { get; set; }

    [XafDisplayName("Стихи")]
    public virtual IList<PoemTagLink> Poems { get; set; }
}

[DefaultProperty(nameof(Poem))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Тег стиха")]
public class PoemTagLink : BaseObject
{
    [XafDisplayName("Стих")]
    public virtual Poem? Poem { get; set; }

    [XafDisplayName("Тег")]
    public virtual PoemTag? Tag { get; set; }
}
