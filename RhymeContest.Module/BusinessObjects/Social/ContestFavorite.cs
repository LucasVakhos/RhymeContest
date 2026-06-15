using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Social;

public enum ContestFavoriteKind
{
    [XafDisplayName("Конкурс")]
    Contest = 0,
    [XafDisplayName("Работа")]
    Entry = 1,
    [XafDisplayName("Автор")]
    Author = 2
}

[DefaultProperty(nameof(Kind))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Избранное конкурса")]
public class ContestFavorite : BaseObject
{
    public ContestFavorite()
    {
        CreatedOn = DateTime.Now;
    }

    [InverseProperty(nameof(ApplicationUser.ContestFavorites))]
    [XafDisplayName("Пользователь")]
    public virtual ApplicationUser? User { get; set; }

    [XafDisplayName("Тип")]
    public virtual ContestFavoriteKind Kind { get; set; }

    [InverseProperty(nameof(Contest.Favorites))]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [InverseProperty(nameof(ContestEntry.Favorites))]
    [XafDisplayName("Работа")]
    public virtual ContestEntry? Entry { get; set; }

    [XafDisplayName("Автор")]
    public virtual ApplicationUser? FavoriteAuthor { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; }
}
