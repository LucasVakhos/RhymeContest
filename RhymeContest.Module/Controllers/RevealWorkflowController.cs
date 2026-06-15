using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using RhymeContest.Module.BusinessObjects.Reveal;

namespace RhymeContest.Module.Controllers;

public sealed class RevealWorkflowController : ObjectViewController<DetailView, ContestRevealSnapshot>
{
    private readonly SimpleAction showWinnersAction;
    private readonly SimpleAction showRevealSummaryAction;

    public RevealWorkflowController()
    {
        showWinnersAction = new SimpleAction(this, "Reveal_ShowWinners", PredefinedCategory.View)
        {
            Caption = "Показать победителей",
            ToolTip = "Показать победителей раскрытого конкурса",
            ImageName = "BO_Achievement",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        showWinnersAction.Execute += ShowWinners;

        showRevealSummaryAction = new SimpleAction(this, "Reveal_ShowSummary", PredefinedCategory.View)
        {
            Caption = "Сводка раскрытия",
            ToolTip = "Показать сводку раскрытого конкурса",
            ImageName = "Action_Search",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        showRevealSummaryAction.Execute += ShowRevealSummary;
    }

    private void ShowWinners(object sender, SimpleActionExecuteEventArgs e)
    {
        var snapshot = ViewCurrentObject;
        if (snapshot == null)
            return;

        var winners = snapshot.Entries
            .Where(x => x.IsWinner)
            .OrderBy(x => x.Place)
            .Select(x => $"{x.Place} место: {x.AuthorDisplayNameSnapshot} — {x.EntryTitleSnapshot}, {x.FinalScore} баллов")
            .ToList();

        var message = winners.Count == 0
            ? "Победители не найдены."
            : string.Join(Environment.NewLine, winners);

        Application.ShowViewStrategy.ShowMessage(message, InformationType.Info, 10000, InformationPosition.Top);
    }

    private void ShowRevealSummary(object sender, SimpleActionExecuteEventArgs e)
    {
        var snapshot = ViewCurrentObject;
        if (snapshot == null)
            return;

        var message =
            $"Работ: {snapshot.TotalEntries}; " +
            $"засчитанных голосов: {snapshot.TotalCountedRatings}; " +
            $"штрафов: {snapshot.TotalPenalties}; " +
            $"дата раскрытия: {snapshot.RevealedOn:g}.";

        Application.ShowViewStrategy.ShowMessage(message, InformationType.Info, 10000, InformationPosition.Top);
    }
}
