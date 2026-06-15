using DevExpress.ExpressApp;

namespace RhymeContest.Module.BusinessObjects.Reputation;

public interface IReputationEngine
{
    ReputationEvent AddEvent(
        IObjectSpace objectSpace,
        ApplicationUser user,
        ReputationEventType eventType,
        Contest? contest = null,
        ContestEntry? entry = null,
        string? comment = null);
}

public sealed class ReputationEngine : IReputationEngine
{
    public ReputationEvent AddEvent(
        IObjectSpace objectSpace,
        ApplicationUser user,
        ReputationEventType eventType,
        Contest? contest = null,
        ContestEntry? entry = null,
        string? comment = null)
    {
        var existing = objectSpace.GetObjectsQuery<ReputationEvent>()
            .FirstOrDefault(x =>
                x.User.ID == user.ID &&
                x.EventType == eventType &&
                ((contest == null && x.Contest == null) || (contest != null && x.Contest != null && x.Contest.ID == contest.ID)) &&
                ((entry == null && x.ContestEntry == null) || (entry != null && x.ContestEntry != null && x.ContestEntry.ID == entry.ID)));

        if (existing != null)
            return existing;

        var result = objectSpace.CreateObject<ReputationEvent>();
        result.User = user;
        result.EventType = eventType;
        result.Contest = contest;
        result.ContestEntry = entry;
        result.Points = eventType == ReputationEventType.ContestWin ? 10 : 1;
        result.Comment = comment;
        result.CreatedOn = DateTime.Now;
        return result;
    }
}
