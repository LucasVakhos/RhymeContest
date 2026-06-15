using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Lifecycle;

namespace RhymeContest.Module.Controllers;

public sealed class ContestWorkflowController : ObjectViewController<DetailView, Contest>
{
    private readonly SimpleAction openSubmissionAction;
    private readonly SimpleAction closeSubmissionAction;
    private readonly SimpleAction openVotingAction;
    private readonly SimpleAction closeVotingAction;
    private readonly SimpleAction finishAndRevealAction;
    private readonly SimpleAction archiveAction;

    public ContestWorkflowController()
    {
        openSubmissionAction = CreateAction("Contest_OpenSubmission", "Открыть приём", "Открыть приём работ", OpenSubmission);
        closeSubmissionAction = CreateAction("Contest_CloseSubmission", "Закрыть приём", "Закрыть приём работ", CloseSubmission);
        openVotingAction = CreateAction("Contest_OpenVoting", "Открыть голосование", "Открыть голосование", OpenVoting);
        closeVotingAction = CreateAction("Contest_CloseVoting", "Закрыть голосование", "Закрыть голосование и применить штрафы", CloseVoting);
        finishAndRevealAction = CreateAction("Contest_FinishAndReveal", "Завершить и раскрыть", "Завершить конкурс, раскрыть авторов и зафиксировать snapshot", FinishAndReveal);
        archiveAction = CreateAction("Contest_Archive", "Архивировать", "Отправить конкурс в архив", Archive);
    }

    protected override void OnActivated()
    {
        base.OnActivated();

        if (View != null)
            View.CurrentObjectChanged += View_CurrentObjectChanged;

        UpdateActionState();
    }

    protected override void OnViewControlsCreated()
    {
        base.OnViewControlsCreated();
        UpdateActionState();
    }

    protected override void OnDeactivated()
    {
        if (View != null)
            View.CurrentObjectChanged -= View_CurrentObjectChanged;

        base.OnDeactivated();
    }

    private void View_CurrentObjectChanged(object? sender, EventArgs e)
    {
        UpdateActionState();
    }

    private SimpleAction CreateAction(string id, string caption, string tooltip, SimpleActionExecuteEventHandler execute)
    {
        var action = new SimpleAction(this, id, PredefinedCategory.Edit)
        {
            Caption = caption,
            ToolTip = tooltip,
            ImageName = "Action_Change_State",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };

        action.Execute += execute;
        return action;
    }

    private void OpenSubmission(object sender, SimpleActionExecuteEventArgs e)
    {
        ExecuteLifecycle(engine => engine.OpenSubmission(ObjectSpace, ViewCurrentObject, GetCurrentUser(), "Rhyme Contest: Приём работ открыт."));
    }

    private void CloseSubmission(object sender, SimpleActionExecuteEventArgs e)
    {
        ExecuteLifecycle(engine => engine.CloseSubmission(ObjectSpace, ViewCurrentObject, GetCurrentUser(), "Rhyme Contest: Приём работ закрыт."));
    }

    private void OpenVoting(object sender, SimpleActionExecuteEventArgs e)
    {
        ExecuteLifecycle(engine => engine.OpenVoting(ObjectSpace, ViewCurrentObject, GetCurrentUser(), "Rhyme Contest: Голосование открыто."));
    }

    private void CloseVoting(object sender, SimpleActionExecuteEventArgs e)
    {
        ExecuteLifecycle(engine => engine.CloseVoting(ObjectSpace, ViewCurrentObject, GetCurrentUser(), "Rhyme Contest: Голосование закрыто."));
    }

    private void FinishAndReveal(object sender, SimpleActionExecuteEventArgs e)
    {
        ExecuteLifecycle(engine => engine.FinishAndReveal(ObjectSpace, ViewCurrentObject, GetCurrentUser(), "Rhyme Contest: Конкурс завершён. Авторы раскрыты."));
    }

    private void Archive(object sender, SimpleActionExecuteEventArgs e)
    {
        ExecuteLifecycle(engine => engine.Archive(ObjectSpace, ViewCurrentObject, GetCurrentUser(), "Rhyme Contest: Конкурс архивирован."));
    }

    private void ExecuteLifecycle(Func<ContestLifecycleEngine, ContestLifecycleTransitionResult> command)
    {
        var engine = new ContestLifecycleEngine();
        var result = command(engine);

        ObjectSpace.Refresh();

        if (!result.Success)
        {
            Application.ShowViewStrategy.ShowMessage(result.Message, InformationType.Warning, 5000, InformationPosition.Top);
            return;
        }

        var message = result.Message;

        if (result.Warnings.Count > 0)
            message += Environment.NewLine + string.Join(Environment.NewLine, result.Warnings);

        Application.ShowViewStrategy.ShowMessage(message, InformationType.Success, 5000, InformationPosition.Top);

        UpdateActionState();
    }

    private ApplicationUser? GetCurrentUser()
    {
        return SecuritySystem.CurrentUser as ApplicationUser;
    }

    private void UpdateActionState()
    {
        var contest = ViewCurrentObject;
        if (contest == null)
        {
            SetAllEnabled(false);
            return;
        }

        openSubmissionAction.Enabled["Status"] = contest.Status == ContestStatus.Draft;
        closeSubmissionAction.Enabled["Status"] = contest.Status == ContestStatus.AcceptingEntries && !contest.IsReceptionClosed;
        openVotingAction.Enabled["Status"] = contest.Status == ContestStatus.Moderation && contest.IsReceptionClosed && !contest.IsVoteClosed;
        closeVotingAction.Enabled["Status"] = contest.Status == ContestStatus.Voting && !contest.IsVoteClosed;
        finishAndRevealAction.Enabled["Status"] = contest.Status == ContestStatus.Closed && contest.IsVoteClosed && !contest.IsRevealed;
        archiveAction.Enabled["Status"] = contest.Status == ContestStatus.Revealed || contest.Status == ContestStatus.Closed;
    }

    private void SetAllEnabled(bool enabled)
    {
        openSubmissionAction.Enabled["CurrentObject"] = enabled;
        closeSubmissionAction.Enabled["CurrentObject"] = enabled;
        openVotingAction.Enabled["CurrentObject"] = enabled;
        closeVotingAction.Enabled["CurrentObject"] = enabled;
        finishAndRevealAction.Enabled["CurrentObject"] = enabled;
        archiveAction.Enabled["CurrentObject"] = enabled;
    }
}
