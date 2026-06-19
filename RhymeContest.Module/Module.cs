using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.Model.DomainLogics;
using DevExpress.ExpressApp.Model.NodeGenerators;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Updating;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using System.ComponentModel;

namespace RhymeContest.Module
{
    // For more typical usage scenarios, be sure to check out https://docs.devexpress.com/eXpressAppFramework/DevExpress.ExpressApp.ModuleBase.
    public sealed class RhymeContestModule : ModuleBase
    {
        public RhymeContestModule()
        {
            //
            // RhymeContestModule
            //
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.ApplicationUser));
            AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.EF.PermissionPolicy.PermissionPolicyRole));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Contest));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.ContestEntry));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.ContestRating));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Audit.VoteAuditTrail));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Reveal.ContestRevealSnapshot));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Reveal.ContestRevealEntrySnapshot));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Reveal.ContestRevealRatingSnapshot));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Security.ApplicationRole));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Security.ContestMembership));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.Poem));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoemComment));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoemLike));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoemCommentLike));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.AuthorFollow));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoemCollection));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoemCollectionItem));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoemTag));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoemTagLink));
            AdditionalExportedTypes.Add(typeof(RhymeContest.Module.BusinessObjects.Publishing.PoetryActivityItem));
            AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.EF.ModelDifference));
            AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.EF.ModelDifferenceAspect));
            RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.SystemModule.SystemModule));
            RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Security.SecurityModule));
            RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.ConditionalAppearance.ConditionalAppearanceModule));
            RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Validation.ValidationModule));
            DevExpress.ExpressApp.Security.SecurityModule.UsedExportedTypes = DevExpress.Persistent.Base.UsedExportedTypes.Custom;
        }
        public override IEnumerable<ModuleUpdater> GetModuleUpdaters(IObjectSpace objectSpace, Version versionFromDB)
        {
            ModuleUpdater updater = new DatabaseUpdate.Updater(objectSpace, versionFromDB);
            return new ModuleUpdater[] { updater };
        }
        public override void Setup(XafApplication application)
        {
            base.Setup(application);
            if (application?.Model?.Views == null)
            {
                return;
            }

            var detailView = application.Model.Views["ApplicationUser_DetailView"] as IModelDetailView;
            if (detailView == null || detailView.Items == null)
            {
                return;
            }

            var roleItem = detailView.Items["Roles"] as IModelMemberViewItem;
            if (roleItem != null)
            {
                // Access to role assignment can be restricted by permissions.
                // Custom visibility logic for the Roles member can be added here if needed.
            }
        }
    }
}
