using DevExpress.EntityFrameworkCore.Security;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.EFCore;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Security.ClientServer;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Win;
using DevExpress.ExpressApp.Win.Utils;
using Microsoft.EntityFrameworkCore;
using RhymeContest.Module;
using RhymeContest.Module.BusinessObjects;
using System.ComponentModel;
using System.Data.Common;

namespace RhymeContest.Win
{
    // For more typical usage scenarios, be sure to check out https://docs.devexpress.com/eXpressAppFramework/DevExpress.ExpressApp.Win.WinApplication._members
    public class RhymeContestWindowsFormsApplication : WinApplication
    {
        public RhymeContestWindowsFormsApplication()
        {
            // Custom RCSplashScreen is disabled in source packages to avoid MSBuild
            // MSB3821/MOTW errors for RCSplashScreen.resx after downloading from the Internet.
            // Use the default XAF splash screen, or re-enable this line locally after Unblock-File.
            // SplashScreen = new DXSplashScreen(typeof(RCSplashScreen), new DefaultOverlayFormOptions());
            ApplicationName = "RhymeContest";
            CheckCompatibilityType = DevExpress.ExpressApp.CheckCompatibilityType.DatabaseSchema;
            UseOldTemplates = false;
            DatabaseVersionMismatch += RhymeContestWindowsFormsApplication_DatabaseVersionMismatch;
            CustomizeLanguagesList += RhymeContestWindowsFormsApplication_CustomizeLanguagesList;
        }
        void RhymeContestWindowsFormsApplication_CustomizeLanguagesList(object? sender, CustomizeLanguagesListEventArgs e)
        {
            string userLanguageName = System.Threading.Thread.CurrentThread.CurrentUICulture.Name;
            if (userLanguageName != "en-US" && e.Languages.IndexOf(userLanguageName) == -1)
            {
                e.Languages.Add(userLanguageName);
            }
        }
        void RhymeContestWindowsFormsApplication_DatabaseVersionMismatch(object sender, DevExpress.ExpressApp.DatabaseVersionMismatchEventArgs e)
        {
#if EASYTEST
            e.Updater.Update();
            e.Handled = true;
#else
            if (System.Diagnostics.Debugger.IsAttached)
            {
                e.Updater.Update();
                e.Handled = true;
            }
            else
            {
                string message = "The application cannot connect to the specified database, " +
                    "because the database doesn't exist, its version is older " +
                    "than that of the application or its schema does not match " +
                    "the ORM data model structure. To avoid this error, use one " +
                    "of the solutions from the https://www.devexpress.com/kb=T367835 KB Article.";

                if (e.CompatibilityError != null && e.CompatibilityError.Exception != null)
                {
                    message += "\r\n\r\nInner exception: " + e.CompatibilityError.Exception.Message;
                }
                throw new InvalidOperationException(message);
            }
#endif
        }
    }
}
