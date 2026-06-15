using System;

namespace RhymeContest.Module.BusinessObjects.Security;

public class ContestMembership : IntBaseObject
{
    public virtual Contest Contest { get; set; } = null!;
    public virtual ApplicationUser User { get; set; } = null!;
    public ContestRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime AssignedOn { get; set; } = DateTime.Now;
    public virtual ApplicationUser? AssignedBy { get; set; }
}
