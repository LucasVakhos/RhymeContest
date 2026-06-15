using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Reveal;

[DefaultProperty(nameof(ContestTitleSnapshot))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Снимок итогов конкурса")]
public class ContestRevealSnapshot : IntBaseObject
{
    public ContestRevealSnapshot()
    {
        Entries = new ObservableCollection<ContestRevealEntrySnapshot>();
        RevealedOn = DateTime.Now;
    }

    public virtual int? ContestId { get; set; }

    [ForeignKey(nameof(ContestId))]
    [XafDisplayName("Конкурс")]
    public virtual Contest? Contest { get; set; }

    [XafDisplayName("Название конкурса")]
    public virtual string ContestTitleSnapshot { get; set; } = string.Empty;

    [XafDisplayName("Статус конкурса на момент снимка")]
    public virtual ContestStatus ContestStatusSnapshot { get; set; }

    [XafDisplayName("Дата открытия")]
    public virtual DateTime? StartDateSnapshot { get; set; }

    [XafDisplayName("Дата голосования")]
    public virtual DateTime? VoteDateSnapshot { get; set; }

    [XafDisplayName("Дата завершения")]
    public virtual DateTime? EndDateSnapshot { get; set; }

    [XafDisplayName("Дата раскрытия")]
    public virtual DateTime RevealedOn { get; set; }

    [XafDisplayName("Кто раскрыл")]
    public virtual string? RevealedBySnapshot { get; set; }

    [XafDisplayName("Работ")]
    public virtual int TotalEntries { get; set; }

    [XafDisplayName("Засчитанных оценок")]
    public virtual int TotalCountedRatings { get; set; }

    [XafDisplayName("Штрафов")]
    public virtual int TotalPenalties { get; set; }

    [XafDisplayName("Снимок заблокирован")]
    public virtual bool IsLocked { get; set; }

    [XafDisplayName("Примечание")]
    public virtual string? Note { get; set; }

    [InverseProperty(nameof(ContestRevealEntrySnapshot.Snapshot))]
    [XafDisplayName("Работы")]
    public virtual IList<ContestRevealEntrySnapshot> Entries { get; set; }

    public override void OnSaving()
    {
        base.OnSaving();
        if (!IsLocked)
            IsLocked = true;
    }
}

[DefaultProperty(nameof(Score))]
[NavigationItem("Конкурсы")]
[XafDisplayName("Оценка в снимке итогов")]
public class ContestRevealRatingSnapshot : IntBaseObject
{
    public virtual int? EntrySnapshotId { get; set; }

    [ForeignKey(nameof(EntrySnapshotId))]
    [XafDisplayName("Работа")]
    public virtual ContestRevealEntrySnapshot? EntrySnapshot { get; set; }

    [XafDisplayName("ID исходной оценки")]
    public virtual int? OriginalRatingId { get; set; }

    [XafDisplayName("Оценка")]
    public virtual int Score { get; set; }

    [XafDisplayName("Штраф")]
    public virtual int PenaltyScore { get; set; }

    [XafDisplayName("Итог к зачёту")]
    public virtual int CountedScore { get; set; }

    [XafDisplayName("Комментарий")]
    [FieldSize(FieldSizeAttribute.Unlimited)]
    public virtual string? Comment { get; set; }

    [XafDisplayName("Дата оценки")]
    public virtual DateTime RatedOn { get; set; }

    [XafDisplayName("Голосующий скрыт навсегда")]
    public virtual bool VoterHiddenForever { get; set; } = true;
}
