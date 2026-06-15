using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Social;

[DefaultProperty(nameof(Text))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Комментарий к работе")]
[Appearance("ContestComment.HideAuthorBeforeReveal",
    TargetItems = nameof(Author),
    Criteria = "Entry.Contest.IsRevealed = False And Not IsCurrentUserInRole('Administrators') And Not IsCurrentUserInRole('Administrator') And Not IsCurrentUserInRole('Moderator')",
    Visibility = ViewItemVisibility.Hide)]
[Appearance("ContestComment.HideHiddenForReaders",
    Criteria = "IsHidden = True And Not IsCurrentUserInRole('Administrators') And Not IsCurrentUserInRole('Administrator') And Not IsCurrentUserInRole('Moderator')",
    Visibility = ViewItemVisibility.Hide)]
public class ContestComment : BaseObject
{
    public ContestComment()
    {
        Replies = new ObservableCollection<ContestComment>();
        CreatedOn = DateTime.Now;
    }

    [RuleRequiredField(DefaultContexts.Save)]
    [InverseProperty(nameof(ContestEntry.Comments))]
    [XafDisplayName("Работа")]
    public virtual ContestEntry? Entry { get; set; }

    [InverseProperty(nameof(ApplicationUser.ContestComments))]
    [XafDisplayName("Автор комментария")]
    public virtual ApplicationUser? Author { get; set; }

    [RuleRequiredField(DefaultContexts.Save)]
    [FieldSize(FieldSizeAttribute.Unlimited)]
    [XafDisplayName("Комментарий")]
    public virtual string Text { get; set; } = "";

    [XafDisplayName("Создан")]
    public virtual DateTime CreatedOn { get; set; }

    [XafDisplayName("Скрыт")]
    public virtual bool IsHidden { get; set; }

    [XafDisplayName("Комментарий модератора")]
    public virtual bool IsModeratorComment { get; set; }

    [InverseProperty(nameof(Replies))]
    [XafDisplayName("Ответ на")]
    public virtual ContestComment? ParentComment { get; set; }

    [InverseProperty(nameof(ParentComment))]
    [XafDisplayName("Ответы")]
    public virtual IList<ContestComment> Replies { get; set; }

    [NotMapped]
    [XafDisplayName("Автор для читателей")]
    public virtual string PublicAuthorName
    {
        get
        {
            var contest = Entry?.Contest;
            if (contest == null || (!contest.IsRevealed && contest.Status != ContestStatus.Revealed && contest.Status != ContestStatus.Archived))
                return IsModeratorComment ? "Модератор" : "Автор скрыт";

            return Author?.DisplayName ?? Author?.UserName ?? "Аноним";
        }
    }
}
