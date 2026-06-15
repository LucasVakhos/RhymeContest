using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Lifecycle;

namespace RhymeContest.Module.Controllers;

public sealed class ContestScoreboardController : ObjectViewController<DetailView, Contest>
{
    private readonly SimpleAction recalculateScoreboardAction;
    private readonly SimpleAction showScoreboardAction;

    public ContestScoreboardController()
    {
        recalculateScoreboardAction = new SimpleAction(this, "Contest_RecalculateScoreboard", PredefinedCategory.Edit)
        {
            Caption = "Пересчитать таблицу",
            ToolTip = "Пересчитать места, суммы и средний балл",
            ImageName = "Action_Refresh",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        recalculateScoreboardAction.Execute += RecalculateScoreboard;

        showScoreboardAction = new SimpleAction(this, "Contest_ShowScoreboard", PredefinedCategory.View)
        {
            Caption = "Таблица мест",
            ToolTip = "Показать текущую таблицу мест",
            ImageName = "BO_Report",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        showScoreboardAction.Execute += ShowScoreboard;
    }

    private void RecalculateScoreboard(object sender, SimpleActionExecuteEventArgs e)
    {
        var contest = ViewCurrentObject;
        if (contest == null)
            return;

        var engine = new ContestLifecycleEngine();
        engine.CalculateResults(contest);
        ObjectSpace.CommitChanges();
        Show("Таблица мест пересчитана.", InformationType.Success);
    }

    private void ShowScoreboard(object sender, SimpleActionExecuteEventArgs e)
    {
        var contest = ViewCurrentObject;
        if (contest == null)
            return;

        var rows = contest.Entries
            .Where(x => !x.OutOfContest && !x.IsClosed && x.ModerationStatus == ContestEntryModerationStatus.Approved)
            .OrderBy(x => x.Rank == 0 ? int.MaxValue : x.Rank)
            .ThenBy(x => x.EntryNumber)
            .Select(x => $"{x.Rank} место: №{x.PublicNumber} — {x.PoemTitle}, {x.TotalScore} баллов, оценок: {x.VoteCount}, средняя: {x.AverageScore}")
            .ToList();

        Show(rows.Count == 0 ? "Таблица мест пока пуста." : string.Join(Environment.NewLine, rows), InformationType.Info, 10000);
    }

    private void Show(string message, InformationType type, int duration = 5000)
    {
        Application.ShowViewStrategy.ShowMessage(message, type, duration, InformationPosition.Top);
    }
}
