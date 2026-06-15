using System;
using DevExpress.ExpressApp;

namespace RhymeContest.Module.BusinessObjects.Social;

public static class ContestSocialEngine
{
    public static ContestComment AddComment(IObjectSpace objectSpace, ContestEntry entry, ApplicationUser? author, string text, bool isModeratorComment = false, ContestComment? parent = null)
    {
        ArgumentNullException.ThrowIfNull(objectSpace);
        ArgumentNullException.ThrowIfNull(entry);

        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException("Комментарий не может быть пустым.");

        var comment = objectSpace.CreateObject<ContestComment>();
        comment.Entry = entry;
        comment.Author = author;
        comment.Text = text.Trim();
        comment.IsModeratorComment = isModeratorComment;
        comment.ParentComment = parent;
        comment.CreatedOn = DateTime.Now;

        AddActivity(objectSpace, entry.Contest, entry, ContestNotificationKind.NewComment,
            $"Новый комментарий к работе {entry.PublicNumber}: {entry.PoemTitle}");

        if (entry.Author != null && entry.Author != author)
            AddNotification(objectSpace, entry.Contest, entry, entry.Author, ContestNotificationKind.NewComment,
                "Новый комментарий", $"К вашей работе {entry.PublicNumber} добавлен комментарий.");

        return comment;
    }

    public static ContestNotification AddNotification(IObjectSpace objectSpace, Contest? contest, ContestEntry? entry, ApplicationUser? recipient, ContestNotificationKind kind, string title, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(objectSpace);

        var notification = objectSpace.CreateObject<ContestNotification>();
        notification.Contest = contest;
        notification.Entry = entry;
        notification.Recipient = recipient;
        notification.Kind = kind;
        notification.Title = title;
        notification.Message = message;
        notification.CreatedOn = DateTime.Now;
        return notification;
    }

    public static ContestActivityItem AddActivity(IObjectSpace objectSpace, Contest? contest, ContestEntry? entry, ContestNotificationKind kind, string text)
    {
        ArgumentNullException.ThrowIfNull(objectSpace);

        var activity = objectSpace.CreateObject<ContestActivityItem>();
        activity.Contest = contest;
        activity.Entry = entry;
        activity.Kind = kind;
        activity.Text = text;
        activity.CreatedOn = DateTime.Now;
        return activity;
    }

    public static ContestFavorite AddFavorite(IObjectSpace objectSpace, ApplicationUser user, ContestFavoriteKind kind, Contest? contest = null, ContestEntry? entry = null, ApplicationUser? author = null)
    {
        ArgumentNullException.ThrowIfNull(objectSpace);
        ArgumentNullException.ThrowIfNull(user);

        var favorite = objectSpace.CreateObject<ContestFavorite>();
        favorite.User = user;
        favorite.Kind = kind;
        favorite.Contest = contest;
        favorite.Entry = entry;
        favorite.FavoriteAuthor = author;
        favorite.CreatedOn = DateTime.Now;
        return favorite;
    }
}
