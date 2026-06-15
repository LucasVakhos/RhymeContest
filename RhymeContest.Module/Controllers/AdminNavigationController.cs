using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using System.Collections;
using System.Linq;

namespace RhymeContest.Module.Controllers
{
    public class AdminNavigationController : WindowController
    {
        public AdminNavigationController()
        {
            TargetWindowType = WindowType.Main;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            HideAdministrationNavigationItems();
        }

        private void HideAdministrationNavigationItems()
        {
            if (SecuritySystem.CurrentUser is not PermissionPolicyUser currentUser)
            {
                return;
            }

            bool isAdminOrModerator = currentUser.Roles
                .OfType<PermissionPolicyRole>()
                .Any(role => role.Name == "Administrators" || role.Name == "Moderators");

            if (isAdminOrModerator)
            {
                return;
            }

            var model = Application.Model;
            if (model == null)
            {
                return;
            }

            var navigationContainer = GetProperty(model, "Navigation")
                ?? GetProperty(model, "Items")
                ?? GetProperty(model, "NavigationItems")
                ?? GetProperty(model, "RootNavigationItems")
                ?? GetProperty(model, "RootItems");

            if (navigationContainer == null)
            {
                return;
            }

            var navigationItems = navigationContainer as IEnumerable
                ?? GetProperty(navigationContainer, "Items") as IEnumerable;

            if (navigationItems == null)
            {
                return;
            }

            foreach (var item in navigationItems)
            {
                if (item == null)
                {
                    continue;
                }

                var id = GetProperty(item, "Id")?.ToString();
                var caption = GetProperty(item, "Caption")?.ToString();

                if (id == "Администрирование" || caption == "Администрирование")
                {
                    var visibleProperty = item.GetType().GetProperty("Visible");
                    if (visibleProperty != null && visibleProperty.CanWrite)
                    {
                        visibleProperty.SetValue(item, false);
                    }
                }
            }
        }

        private static object? GetProperty(object? obj, string propertyName)
        {
            return obj?.GetType().GetProperty(propertyName)?.GetValue(obj);
        }
    }
}
