using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Workflow;

namespace RhymeContest.Module.Controllers;

public sealed class ContestStage20WorkflowController : ObjectViewController<DetailView, Contest>
{
    private readonly SimpleAction openSubmissionAction;
    private readonly SimpleAction closeSubmissionAction;
    private readonly SimpleAction startVotingAction;
    private readonly SimpleAction closeVotingAction;
    private readonly SimpleAction revealAction;

    public ContestStage20WorkflowController()
    {
        openSubmissionAction = CreateAction("ContestStage20_OpenSubmission", "Открыть приём работ", "Action_Grant");
        openSubmissionAction.Execute += (_, _) => ExecuteWorkflow(engine => engine.OpenSubmission(ViewCurrentObject!), "Приём работ открыт.");

        closeSubmissionAction = CreateAction("ContestStage20_CloseSubmission", "Закрыть приём / модерация", "Action_Closed");
        closeSubmissionAction.Execute += (_, _) => ExecuteWorkflow(engine => engine.CloseSubmissionAndStartModeration(ViewCurrentObject!), "Приём закрыт. Конкурс переведён в модерацию.");

        startVotingAction = CreateAction("ContestStage20_StartVoting", "Начать голосование", "Action_Next");
        startVotingAction.Execute += (_, _) => ExecuteWorkflow(engine => engine.StartVoting(ViewCurrentObject!), "Голосование открыто.");

        closeVotingAction = CreateAction("ContestStage20_CloseVoting", "Закрыть голосование", "Action_Stop");
        closeVotingAction.Execute += (_, _) => ExecuteWorkflow(engine => engine.CloseVotingAndCalculateResults(ViewCurrentObject!), "Голосование закрыто. Итоги рассчитаны.");

        revealAction = CreateAction("ContestStage20_Reveal", "Раскрыть авторов", "BO_Contact");
        revealAction.Execute += Reveal;
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        var allowed = IsPrivilegedUser();
        openSubmissionAction.Active["Role"] = allowed;
        closeSubmissionAction.Active["Role"] = allowed;
        startVotingAction.Active["Role"] = allowed;
        closeVotingAction.Active["Role"] = allowed;
        revealAction.Active["Role"] = allowed;
    }

    private SimpleAction CreateAction(string id, string caption, string imageName)
    {
        return new SimpleAction(this, id, PredefinedCategory.Edit)
        {
            Caption = caption,
            ImageName = imageName,
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
    }

    private void ExecuteWorkflow(Action<ContestStage20CycleEngine> action, string successMessage)
    {
        if (ViewCurrentObject == null)
            return;

        try
        {
            var engine = new ContestStage20CycleEngine();
            action(engine);
            ObjectSpace.CommitChanges();
            Show(successMessage, InformationType.Success);
        }
        catch (Exception ex)
        {
            ObjectSpace.Rollback();
            Show(ex.Message, InformationType.Error);
        }
    }

    private void Reveal(object sender, SimpleActionExecuteEventArgs e)
    {
        if (ViewCurrentObject == null)
            return;

        try
        {
            var user = SecuritySystem.CurrentUser as ApplicationUser;
            var engine = new ContestStage20CycleEngine();
            engine.Reveal(ObjectSpace, ViewCurrentObject, user, "Reveal через Stage 20 workflow");
            ObjectSpace.CommitChanges();
            Show("Авторы раскрыты, снимок итогов создан.", InformationType.Success);
        }
        catch (Exception ex)
        {
            ObjectSpace.Rollback();
            Show(ex.Message, InformationType.Error);
        }
    }

    private bool IsPrivilegedUser()
    {
        if (SecuritySystem.CurrentUser is not ApplicationUser user)
            return false;

        return user.Roles.Any(role =>
            role.Name == "Moderator" ||
            role.Name == "Administrator" ||
            role.Name == "Administrators");
    }

    private void Show(string message, InformationType type)
    {
        Application.ShowViewStrategy.ShowMessage(message, type, 5000, InformationPosition.Top);
    }
}
