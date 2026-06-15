using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects.Monetization;

[DefaultProperty(nameof(DisplayText))]
[NavigationItem("Издательство")]
[XafDisplayName("PDF экспорт")]
public class PdfExportRequest : BaseObject
{
    [XafDisplayName("Тип")]
    public virtual ExportTargetKind TargetKind { get; set; }

    [XafDisplayName("ID объекта")]
    public virtual Guid? TargetId { get; set; }

    [XafDisplayName("Название файла")]
    public virtual string? FileName { get; set; }

    [XafDisplayName("Запросил")]
    public virtual ApplicationUser? RequestedBy { get; set; }

    [XafDisplayName("Создано")]
    public virtual DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    [XafDisplayName("Готово")]
    public virtual DateTime? CompletedOn { get; set; }

    [XafDisplayName("Ошибка")]
    public virtual string? ErrorText { get; set; }

    [XafDisplayName("Путь к файлу")]
    public virtual string? FilePath { get; set; }

    [NotMapped]
    [XafDisplayName("Описание")]
    public virtual string DisplayText => $"{TargetKind}: {FileName ?? TargetId?.ToString() ?? "без файла"}";
}
