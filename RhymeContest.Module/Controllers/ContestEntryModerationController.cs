using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using RhymeContest.Module.BusinessObjects;

namespace RhymeContest.Module.Controllers;

public sealed class ContestEntryModerationController : ObjectViewController<ObjectView, ContestEntry>
{
    private readonly SimpleAction approveAction;
    private readonly SimpleAction rejectAction;
    private readonly SimpleAction assignNumberAction;

    public ContestEntryModerationController()
    {
        approveAction = new SimpleAction(this, "ContestEntry_Approve", PredefinedCategory.Edit)
        {
            Caption = "Допустить",
            ToolTip = "Допустить работу к голосованию и выдать слепой номер",
            ImageName = "Action_Grant",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        approveAction.Execute += Approve;

        rejectAction = new SimpleAction(this, "ContestEntry_Reject", PredefinedCategory.Edit)
        {
            Caption = "Отклонить",
            ToolTip = "Отклонить работу на модерации",
            ImageName = "Action_Deny",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        rejectAction.Execute += Reject;

        assignNumberAction = new SimpleAction(this, "ContestEntry_AssignBlindNumber", PredefinedCategory.Edit)
        {
            Caption = "Выдать номер",
            ToolTip = "Выдать работе слепой номер 001, 002, 003...",
            ImageName = "BO_List",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };
        assignNumberAction.Execute += AssignBlindNumber;
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        var isPrivileged = IsPrivilegedUser();
        approveAction.Active["Role"] = isPrivileged;
        rejectAction.Active["Role"] = isPrivileged;
        assignNumberAction.Active["Role"] = isPrivileged;
    }

    private void Approve(object sender, SimpleActionExecuteEventArgs e)
    {
        var entry = ViewCurrentObject;
        if (entry == null)
            return;

        if (entry.Contest?.Status != ContestStatus.Moderation && entry.Contest?.Status != ContestStatus.AcceptingEntries)
        {
            Show("Допускать работы можно только на этапе приёма или модерации.", InformationType.Warning);
            return;
        }

        entry.ModerationStatus = ContestEntryModerationStatus.Approved;
        entry.ModeratedOn = DateTime.Now;
        EnsureBlindNumber(entry);
        ObjectSpace.CommitChanges();
        Show($"Работа №{entry.PublicNumber} допущена.", InformationType.Success);
    }

    private void Reject(object sender, SimpleActionExecuteEventArgs e)
    {
        var entry = ViewCurrentObject;
        if (entry == null)
            return;

        if (entry.Contest?.Status == ContestStatus.Voting || entry.Contest?.Status == ContestStatus.Closed || entry.Contest?.Status == ContestStatus.Revealed || entry.Contest?.Status == ContestStatus.Archived)
        {
            Show("Нельзя отклонять работу после начала голосования.", InformationType.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(entry.ModerationComment))
        {
            Show("Перед отказом заполните поле 'Комментарий модератора': автор должен получить мотивированное сообщение.", InformationType.Warning);
            return;
        }

        entry.ModerationStatus = ContestEntryModerationStatus.Rejected;
        entry.ModeratedOn = DateTime.Now;
        entry.IsClosed = true;
        ObjectSpace.CommitChanges();
        Show("Работа отклонена, причина отказа сохранена для автора.", InformationType.Success);
    }

    private void AssignBlindNumber(object sender, SimpleActionExecuteEventArgs e)
    {
        var entry = ViewCurrentObject;
        if (entry == null)
            return;

        EnsureBlindNumber(entry);
        ObjectSpace.CommitChanges();
        Show($"Работе присвоен номер №{entry.PublicNumber}.", InformationType.Success);
    }

    private void EnsureBlindNumber(ContestEntry entry)
    {
        if (entry.EntryNumber > 0 || entry.Contest == null)
            return;

        var maxNumber = entry.Contest.Entries
            .Where(x => x.EntryNumber > 0)
            .Select(x => x.EntryNumber)
            .DefaultIfEmpty(0)
            .Max();

        entry.EntryNumber = maxNumber + 1;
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

    private void Show(string message, InformationType type)
    {
        Application.ShowViewStrategy.ShowMessage(message, type, 5000, InformationPosition.Top);
    }
}
