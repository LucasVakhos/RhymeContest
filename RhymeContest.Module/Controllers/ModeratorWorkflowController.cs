using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Lifecycle;
using RhymeContest.Module.BusinessObjects.Security;

namespace RhymeContest.Module.Controllers;

public sealed class ModeratorWorkflowController : ObjectViewController<DetailView, Contest>
{
    private readonly SimpleAction recalculateReputationAction;
    private readonly SimpleAction viewModerationInfoAction;

    public ModeratorWorkflowController()
    {
        recalculateReputationAction = new SimpleAction(this, "Contest_RecalculateReputation", PredefinedCategory.Edit)
        {
            Caption = "Пересчитать репутацию",
            ToolTip = "Пересчитать репутацию авторов конкурса",
            ImageName = "Action_Refresh",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        recalculateReputationAction.Execute += RecalculateReputation;

        viewModerationInfoAction = new SimpleAction(this, "Contest_ViewModerationInfo", PredefinedCategory.View)
        {
            Caption = "Модераторская сводка",
            ToolTip = "Показать модераторскую сводку конкурса",
            ImageName = "BO_Audit_ChangeHistory",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        viewModerationInfoAction.Execute += ViewModerationInfo;
    }

    protected override void OnActivated()
    {
        base.OnActivated();

        var isPrivileged = IsPrivilegedUser();

        recalculateReputationAction.Active["Role"] = isPrivileged;
        viewModerationInfoAction.Active["Role"] = isPrivileged;
    }

    private void RecalculateReputation(object sender, SimpleActionExecuteEventArgs e)
    {
        var contest = ViewCurrentObject;
        if (contest == null)
            return;

        var engine = new ContestLifecycleEngine();
        engine.CalculateResults(contest);
        ObjectSpace.CommitChanges();

        Application.ShowViewStrategy.ShowMessage(
            "Итоги конкурса пересчитаны.",
            InformationType.Success,
            5000,
            InformationPosition.Top);
    }

    private void ViewModerationInfo(object sender, SimpleActionExecuteEventArgs e)
    {
        var contest = ViewCurrentObject;
        if (contest == null)
            return;

        var entries = ObjectSpace.GetObjectsQuery<ContestEntry>()
            .Count(x => x.Contest == contest);

        var ratings = ObjectSpace.GetObjectsQuery<ContestRating>()
            .Count(x => x.ContestEntry != null && x.ContestEntry.Contest == contest);

        var penalties = ObjectSpace.GetObjectsQuery<ContestRating>()
            .Count(x => x.ContestEntry != null && x.ContestEntry.Contest == contest && x.PenaltyScore != 0);

        Application.ShowViewStrategy.ShowMessage(
            $"Работ: {entries}; оценок: {ratings}; штрафов: {penalties}.",
            InformationType.Info,
            7000,
            InformationPosition.Top);
    }

    private bool IsPrivilegedUser()
    {
        if (SecuritySystem.CurrentUser is not ApplicationUser user)
            return false;

        return user.Roles.Any(x =>
            x.Name == "Moderator" ||
            x.Name == "Administrator" ||
            x.Name == "Administrators");
    }
}
