using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Reveal;

[DefaultProperty(nameof(EntryTitleSnapshot))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Работа в снимке итогов")]
public class ContestRevealEntrySnapshot : IntBaseObject
{
    public ContestRevealEntrySnapshot()
    {
        Ratings = new ObservableCollection<ContestRevealRatingSnapshot>();
    }

    public virtual int? SnapshotId { get; set; }

    [ForeignKey(nameof(SnapshotId))]
    [XafDisplayName("Снимок")]
    public virtual ContestRevealSnapshot? Snapshot { get; set; }

    [XafDisplayName("ID исходной работы")]
    public virtual int? OriginalEntryId { get; set; }

    [XafDisplayName("Номер работы")]
    public virtual int EntryNumber { get; set; }

    [XafDisplayName("Тема")]
    public virtual string TopicNameSnapshot { get; set; } = string.Empty;

    [XafDisplayName("Название работы")]
    public virtual string EntryTitleSnapshot { get; set; } = string.Empty;

    [XafDisplayName("Текст работы")]
    [FieldSize(FieldSizeAttribute.Unlimited)]
    public virtual string? PoemTextSnapshot { get; set; }

    [XafDisplayName("Автор")]
    public virtual string AuthorDisplayNameSnapshot { get; set; } = string.Empty;

    [XafDisplayName("ID исходного автора")]
    public virtual Guid? OriginalAuthorId { get; set; }

    [XafDisplayName("Баллы")]
    public virtual int FinalScore { get; set; }

    [XafDisplayName("Количество оценок")]
    public virtual int VoteCount { get; set; }

    [XafDisplayName("Средняя оценка")]
    public virtual decimal AverageScore { get; set; }

    [XafDisplayName("Место")]
    public virtual int Place { get; set; }

    [XafDisplayName("Победитель")]
    public virtual bool IsWinner { get; set; }

    [InverseProperty(nameof(ContestRevealRatingSnapshot.EntrySnapshot))]
    [XafDisplayName("Оценки")]
    public virtual IList<ContestRevealRatingSnapshot> Ratings { get; set; }
}

