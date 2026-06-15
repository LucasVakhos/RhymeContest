using System.Security.AccessControl;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.EF;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Updating;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.Extensions.DependencyInjection;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Security;

namespace RhymeContest.Module.DatabaseUpdate
{
    // For more typical usage scenarios, be sure to check out https://docs.devexpress.com/eXpressAppFramework/DevExpress.ExpressApp.Updating.ModuleUpdater
    public class Updater : ModuleUpdater
    {
        public Updater(IObjectSpace objectSpace, Version currentDBVersion) :
            base(objectSpace, currentDBVersion)
        {
        }
        public override void UpdateDatabaseAfterUpdateSchema()
        {
            base.UpdateDatabaseAfterUpdateSchema();
            //string name = &quot;Мое имя&quot;;
            //EntityObject1 theObject = ObjectSpace.FirstOrDefault<EntityObject1>(u => u.Name == name);
            //if(theObject == null) {
            //    theObject = ObjectSpace.CreateObject<EntityObject1>();
            //    theObject.Name = name;
            //}

            // Приведенный ниже код создает роли при обновлении схемы базы данных.
            // Тестовые пользователи создаются только в режиме отладки.
            var readerRole = CreateReaderRole();
            var moderatorRole = CreateModeratorRole();
            var adminRole = CreateAdminRole();
            var developerRole = CreateDeveloperAlmostGodRole(ObjectSpace);
            

            ObjectSpace.CommitChanges(); //This line persists created object(s).

#if !RELEASE
            UserManager userManager = ObjectSpace.ServiceProvider.GetRequiredService<UserManager>();

            // Если пользователь с именем &quot;User&quot; не существует в базе данных, создайте этого пользователя
            if (userManager.FindUserByName<ApplicationUser>(ObjectSpace, "User") == null)
            {
                // Установите пароль, если используется стандартный тип аутентификации
                string EmptyPassword = "";
                _ = userManager.CreateUser<ApplicationUser>(ObjectSpace, "User", EmptyPassword, (user) =>
                {
                    user.Roles.Add(readerRole);
                });
            }

            if (userManager.FindUserByName<ApplicationUser>(ObjectSpace, "Moderator") == null)
            {
                string EmptyPassword = "";
                _ = userManager.CreateUser<ApplicationUser>(ObjectSpace, "Moderator", EmptyPassword, (user) =>
                {
                    user.Roles.Add(moderatorRole);
                });
            }

            // Если пользователь с именем &quot;Admin&quot; не существует в базе данных, создайте этого пользователя
            if (userManager.FindUserByName<ApplicationUser>(ObjectSpace, SecurityConstants.DeveloperUserName) == null)
            {
                string EmptyPassword = "";
                _ = userManager.CreateUser<ApplicationUser>(ObjectSpace, SecurityConstants.DeveloperUserName, EmptyPassword, (user) =>
                {
                    user.DisplayName = SecurityConstants.DeveloperRoleName;
                    user.Roles.Add(developerRole);
                });
            }

            // Runtime-safe стартовый администратор для первого входа в Blazor/XAF.
            // Логин: Admin, пароль пустой. После входа пароль лучше сразу сменить.
            if (userManager.FindUserByName<ApplicationUser>(ObjectSpace, "Admin") == null)
            {
                string EmptyPassword = "";
                _ = userManager.CreateUser<ApplicationUser>(ObjectSpace, "Admin", EmptyPassword, (user) =>
                {
                    user.DisplayName = "Администратор";
                    user.Roles.Add(adminRole);
                });
            }

            ObjectSpace.CommitChanges(); //This line persists created object(s).
#endif
        }
        public override void UpdateDatabaseBeforeUpdateSchema()
        {
            base.UpdateDatabaseBeforeUpdateSchema();
        }
        PermissionPolicyRole CreateAdminRole()
        {
            PermissionPolicyRole adminRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(r => r.Name == "Administrators");
            if (adminRole == null)
            {
                adminRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
                adminRole.Name = "Administrators";
                adminRole.IsAdministrative = true;
            }
            return adminRole;
        }

        PermissionPolicyRole CreateModeratorRole()
        {
            PermissionPolicyRole moderatorRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(r => r.Name == "Moderators");
            if (moderatorRole == null)
            {
                moderatorRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
                moderatorRole.Name = "Moderators";

                moderatorRole.AddTypePermissionsRecursively<Contest>(SecurityOperations.ReadWriteAccess, SecurityPermissionState.Allow);
                moderatorRole.AddTypePermissionsRecursively<ContestEntry>(SecurityOperations.ReadWriteAccess, SecurityPermissionState.Allow);
                moderatorRole.AddTypePermissionsRecursively<ContestRating>(SecurityOperations.ReadWriteAccess, SecurityPermissionState.Allow);
                moderatorRole.AddTypePermissionsRecursively<ContestRating>(SecurityOperations.Delete, SecurityPermissionState.Allow);
                moderatorRole.AddTypePermissionsRecursively<ContestEntry>(SecurityOperations.Delete, SecurityPermissionState.Allow);
                moderatorRole.AddTypePermissionsRecursively<Contest>(SecurityOperations.Delete, SecurityPermissionState.Allow);

                moderatorRole.AddTypePermissionsRecursively<PermissionPolicyRole>(SecurityOperations.Read, SecurityPermissionState.Deny);
                moderatorRole.AddTypePermissionsRecursively<ApplicationUser>(SecurityOperations.Read, SecurityPermissionState.Deny);
            }
            return moderatorRole;
        }

        PermissionPolicyRole CreateReaderRole()
        {
            PermissionPolicyRole readerRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(role => role.Name == "Reader");
            if (readerRole == null)
            {
                readerRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
                readerRole.Name = "Reader";

                readerRole.AddTypePermissionsRecursively<Contest>(SecurityOperations.Read, SecurityPermissionState.Allow);
                readerRole.AddTypePermissionsRecursively<ContestEntry>(SecurityOperations.Read, SecurityPermissionState.Allow);
                readerRole.AddTypePermissionsRecursively<ContestRating>(SecurityOperations.Read, SecurityPermissionState.Allow);
                readerRole.AddTypePermissionsRecursively<ContestRating>(SecurityOperations.Create, SecurityPermissionState.Allow);
                readerRole.AddObjectPermissionFromLambda<ContestRating>(SecurityOperations.Write, cm => cm.Voter.ID == (Guid)CurrentUserIdOperator.CurrentUserId(), SecurityPermissionState.Allow);

                readerRole.AddTypePermissionsRecursively<PermissionPolicyRole>(SecurityOperations.Read, SecurityPermissionState.Deny);
                readerRole.AddTypePermissionsRecursively<ApplicationUser>(SecurityOperations.Read, SecurityPermissionState.Deny);
            }
            return readerRole;
        }

        private PermissionPolicyRole CreateDeveloperAlmostGodRole(IObjectSpace objectSpace)
        {
            var role = objectSpace.FirstOrDefault<PermissionPolicyRole>(
                r => r.Name == "Разработчик почти Бог");

            if (role == null)
            {
                role = objectSpace.CreateObject<PermissionPolicyRole>();
                role.Name = "Разработчик почти Бог";
                role.IsAdministrative = true;
                role.CanEditModel = true;
            }

            return role;
        }
    }
}
