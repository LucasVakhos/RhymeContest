using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using RhymeContest.Module.BusinessObjects.Social;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace RhymeContest.Module.BusinessObjects.Publishing;

public enum PoemPublicationStatus
{
    [XafDisplayName("Черновик")]
    Draft = 0,

    [XafDisplayName("Опубликовано")]
    Published = 1,

    [XafDisplayName("Скрыто")]
    Hidden = 2
}

[DefaultProperty(nameof(Title))]
[NavigationItem("Поэтический портал")]
[XafDisplayName("Стих вне конкурса")]
public class Poem : BaseObject
{
    public Poem()
    {
        Comments = new ObservableCollection<PoemComment>();
        Likes = new ObservableCollection<PoemLike>();
        Tags = new ObservableCollection<PoemTagLink>();
        CollectionItems = new ObservableCollection<PoemCollectionItem>();
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = "";

    [RuleRequiredField(DefaultContexts.Save)]
    [XafDisplayName("Текст")]
    public virtual string Text { get; set; } = "";

    [XafDisplayName("Автор")]
    public virtual ApplicationUser? Author { get; set; }

    [XafDisplayName("Статус")]
    public virtual PoemPublicationStatus Status { get; set; } = PoemPublicationStatus.Draft;

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Опубликовано")]
    public virtual DateTime? PublishedOn { get; set; }

    [XafDisplayName("Просмотры")]
    public virtual int ViewsCount { get; set; }

    [XafDisplayName("Источник")]
    public virtual string? SourceUrl { get; set; }

    [XafDisplayName("Комментарии")]
    public virtual IList<PoemComment> Comments { get; set; }

    [XafDisplayName("Лайки")]
    public virtual IList<PoemLike> Likes { get; set; }

    [XafDisplayName("Теги")]
    public virtual IList<PoemTagLink> Tags { get; set; }

    [Browsable(false)]
    public virtual IList<PoemCollectionItem> CollectionItems { get; set; }

    [NotMapped]
    [XafDisplayName("Лайков")]
    public virtual int LikesCount => Likes?.Count ?? 0;

    [NotMapped]
    [XafDisplayName("Комментариев")]
    public virtual int CommentsCount => Comments?.Count(comment => !comment.IsHidden) ?? 0;

    [NotMapped]
    [XafDisplayName("Автор")]
    public virtual string PublicAuthorName => Author?.PublicPoetName ?? "Автор не указан";

    [NotMapped]
    [XafDisplayName("Краткий текст")]
    public virtual string PreviewText
    {
        get
        {
            var text = (Text ?? string.Empty).Trim();
            if (text.Length <= 220)
                return text;
            return text.Substring(0, 220).TrimEnd() + "...";
        }
    }

    public override void OnSaving()
    {
        base.OnSaving();
        if (CreatedOn == default)
            CreatedOn = DateTime.UtcNow;
        if (Status == PoemPublicationStatus.Published && PublishedOn == null)
            PublishedOn = DateTime.UtcNow;
    }
}
