using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Lifecycle;

namespace RhymeContest.Module.Controllers;

public sealed class VoteWorkflowController : ObjectViewController<DetailView, Contest>
{
    private readonly SimpleAction validateMyBallotAction;
    private readonly SimpleAction showScoreLimitsAction;

    public VoteWorkflowController()
    {
        validateMyBallotAction = new SimpleAction(this, "Contest_ValidateMyBallot", PredefinedCategory.Edit)
        {
            Caption = "Проверить мой бюллетень",
            ToolTip = "Проверить, все ли работы конкурса оценены",
            ImageName = "Action_Validation_Validate",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        validateMyBallotAction.Execute += ValidateMyBallot;

        showScoreLimitsAction = new SimpleAction(this, "Contest_ShowScoreLimits", PredefinedCategory.View)
        {
            Caption = "Показать лимиты оценок",
            ToolTip = "Показать правила лимитов оценок для конкурса",
            ImageName = "BO_Rules",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        showScoreLimitsAction.Execute += ShowScoreLimits;
    }

    private void ValidateMyBallot(object sender, SimpleActionExecuteEventArgs e)
    {
        var contest = ViewCurrentObject;
        var user = SecuritySystem.CurrentUser as ApplicationUser;

        if (contest == null)
            return;

        var engine = new RhymeContestBallotEngine();
        var result = engine.ValidateUserBallot(ObjectSpace, contest, user);

        Application.ShowViewStrategy.ShowMessage(
            result.Message,
            result.IsAccepted ? InformationType.Success : InformationType.Warning,
            5000,
            InformationPosition.Top);
    }

    private void ShowScoreLimits(object sender, SimpleActionExecuteEventArgs e)
    {
        Application.ShowViewStrategy.ShowMessage(
            "Правило конкурса: лимит 5-1. Каждый голосующий может использовать каждую оценку от 5 до 1 только один раз: одну 5, одну 4, одну 3, одну 2 и одну 1.",
            InformationType.Info,
            7000,
            InformationPosition.Top);
    }
}
