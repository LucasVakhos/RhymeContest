using System;
using System.Linq;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.BusinessObjects.Security;

public interface IRhymeContestSecurityProvider
{
    bool IsGranted(ApplicationUser user, Type targetType, PermissionType permission);
}

public sealed class RhymeContestSecurityProvider : IRhymeContestSecurityProvider
{
    public bool IsGranted(ApplicationUser user, Type targetType, PermissionType permission)
    {
        if (user == null)
            return false;

        // В текущей XAF-сборке ApplicationUser.Roles содержит PermissionPolicyRole.
        // Каст к ApplicationRole всегда давал пустой результат, поэтому проверяем реальные роли.
        foreach (PermissionPolicyRole role in user.Roles.OfType<PermissionPolicyRole>())
        {
            if (IsDeveloper(role) || IsAdministrator(role))
                return true;

            if (IsModerator(role) && permission != PermissionType.Delete)
                return true;

            if (IsReaderOrPoet(role) && permission == PermissionType.Read)
                return true;
        }

        return false;
    }

    public static bool IsDeveloper(PermissionPolicyRole role)
        => string.Equals(role.Name, SecurityConstants.DeveloperRoleName, StringComparison.OrdinalIgnoreCase);

    public static bool IsDeveloper(ApplicationUser user)
        => user.Roles.OfType<PermissionPolicyRole>().Any(IsDeveloper);

    private static bool IsAdministrator(PermissionPolicyRole role)
        => string.Equals(role.Name, "Administrators", StringComparison.OrdinalIgnoreCase)
            || string.Equals(role.Name, "Administrator", StringComparison.OrdinalIgnoreCase)
            || string.Equals(role.Name, "Admin", StringComparison.OrdinalIgnoreCase);

    private static bool IsModerator(PermissionPolicyRole role)
        => string.Equals(role.Name, "Moderator", StringComparison.OrdinalIgnoreCase);

    private static bool IsReaderOrPoet(PermissionPolicyRole role)
        => string.Equals(role.Name, "Reader", StringComparison.OrdinalIgnoreCase)
            || string.Equals(role.Name, "Poet", StringComparison.OrdinalIgnoreCase)
            || string.Equals(role.Name, "Guest", StringComparison.OrdinalIgnoreCase);
}
