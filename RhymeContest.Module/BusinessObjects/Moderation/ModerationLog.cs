using System;
using DevExpress.Persistent.Base;

namespace RhymeContest.Module.BusinessObjects.Moderation;

[DefaultClassOptions]
public class ModerationLog : IntBaseObject {
    public virtual string TargetType { get; set; } = string.Empty;
    public virtual int TargetId { get; set; }
    public virtual ModerationActionType ActionType { get; set; }
    public virtual string? Reason { get; set; }
    public virtual DateTime ActionAtUtc { get; set; } = DateTime.UtcNow;
    public virtual ApplicationUser? Moderator { get; set; }
}
