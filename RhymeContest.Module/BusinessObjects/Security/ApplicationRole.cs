using System.Collections.ObjectModel;

namespace RhymeContest.Module.BusinessObjects.Security;

public class ApplicationRole : IntBaseObject
{
    public string Name { get; set; } = "";
    public SystemRole RoleType { get; set; }

    public int? ParentRoleId { get; set; }
    public virtual ApplicationRole? ParentRole { get; set; }

    public virtual IList<ApplicationPermission> Permissions { get; set; }
        = new ObservableCollection<ApplicationPermission>();
}
