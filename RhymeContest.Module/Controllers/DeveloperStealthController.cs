using System.Linq;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Security;

namespace RhymeContest.Module.Controllers;

/// <summary>
/// Скрывает роль и пользователя "Разработчик почти Бог" от всех, кроме самого разработчика.
/// Администратор видит обычную админку, но не видит владельца верхнего уровня.
/// </summary>
public sealed class DeveloperStealthUserListController : ViewController<ListView>
{
    public DeveloperStealthUserListController()
    {
        TargetObjectType = typeof(ApplicationUser);
    }

    protected override void OnActivated()
    {
        base.OnActivated();

        if (IsCurrentUserDeveloper())
            return;

        View.CollectionSource.Criteria[nameof(DeveloperStealthUserListController)] =
            CriteriaOperator.Parse("Not Roles[Name = ?]", SecurityConstants.DeveloperRoleName);
    }

    protected override void OnDeactivated()
    {
        View.CollectionSource.Criteria.Remove(nameof(DeveloperStealthUserListController));
        base.OnDeactivated();
    }

    private static bool IsCurrentUserDeveloper()
    {
        return SecuritySystem.CurrentUser is ApplicationUser user
            && user.Roles.OfType<PermissionPolicyRole>().Any(RhymeContestSecurityProvider.IsDeveloper);
    }
}

public sealed class DeveloperStealthRoleListController : ViewController<ListView>
{
    public DeveloperStealthRoleListController()
    {
        TargetObjectType = typeof(PermissionPolicyRole);
    }

    protected override void OnActivated()
    {
        base.OnActivated();

        if (IsCurrentUserDeveloper())
            return;

        View.CollectionSource.Criteria[nameof(DeveloperStealthRoleListController)] =
            CriteriaOperator.Parse("Name <> ?", SecurityConstants.DeveloperRoleName);
    }

    protected override void OnDeactivated()
    {
        View.CollectionSource.Criteria.Remove(nameof(DeveloperStealthRoleListController));
        base.OnDeactivated();
    }

    private static bool IsCurrentUserDeveloper()
    {
        return SecuritySystem.CurrentUser is ApplicationUser user
            && user.Roles.OfType<PermissionPolicyRole>().Any(RhymeContestSecurityProvider.IsDeveloper);
    }
}
