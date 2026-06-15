using System;
using DevExpress.Persistent.Base;

namespace RhymeContest.Module.BusinessObjects.Audit;

[DefaultClassOptions]
public class VoteAuditTrail : IntBaseObject {
    public virtual ContestRating? Rating { get; set; }
    public virtual int Score { get; set; }
    public virtual string? CommentSnapshot { get; set; }
    public virtual DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public virtual bool IsVisibleAfterReveal { get; set; } = true;
}
