using RhymeContest.Module.BusinessObjects;
namespace RhymeContest.Module.BusinessObjects.Security;

public class ApplicationPermission : IntBaseObject
{
    public string TargetType { get; set; } = "";
    public PermissionType PermissionType { get; set; }
    public bool Allowed { get; set; }
    public virtual ApplicationRole Role { get; set; } = null!;
}
