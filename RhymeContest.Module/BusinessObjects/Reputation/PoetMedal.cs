using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Reputation;

public enum PoetMedalKind
{
    [XafDisplayName("Победитель конкурса")]
    ContestWinner = 0,

    [XafDisplayName("Призёр конкурса")]
    PrizeWinner = 1,

    [XafDisplayName("Активный участник")]
    ActiveParticipant = 2,

    [XafDisplayName("Лучший комментатор")]
    BestCommentator = 3,

    [XafDisplayName("Лучший судья")]
    BestJudge = 4,

    [XafDisplayName("За вклад в конкурс")]
    Contribution = 5
}

[DefaultProperty(nameof(Title))]
[NavigationItem("Поэты")]
[XafDisplayName("Медаль поэта")]
public class PoetMedal : BaseObject
{
    public virtual Guid? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    [XafDisplayName("Поэт")]
    public virtual ApplicationUser? User { get; set; }

    [XafDisplayName("Тип медали")]
    public virtual PoetMedalKind Kind { get; set; }

    [XafDisplayName("Название")]
    public virtual string Title { get; set; } = string.Empty;

    [XafDisplayName("Описание")]
    public virtual string? Description { get; set; }

    [XafDisplayName("Дата вручения")]
    public virtual DateTime AwardedOn { get; set; } = DateTime.Now;

    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [XafDisplayName("Место")]
    public virtual int Place { get; set; }

    [XafDisplayName("Баллы")]
    public virtual int Score { get; set; }

    [XafDisplayName("Публичная подпись")]
    [NotMapped]
    public string PublicCaption
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Title))
                return Title;

            return Kind switch
            {
                PoetMedalKind.ContestWinner => "Победитель конкурса",
                PoetMedalKind.PrizeWinner => "Призёр конкурса",
                PoetMedalKind.ActiveParticipant => "Активный участник",
                PoetMedalKind.BestCommentator => "Лучший комментатор",
                PoetMedalKind.BestJudge => "Лучший судья",
                _ => "Медаль"
            };
        }
    }
}
