using Microsoft.AspNetCore.SignalR;
using RhymeContest.Blazor.Server.Services.Production;

namespace RhymeContest.Blazor.Server.Hubs;

public class LiveContestHub : Hub
{
    private readonly LiveLeaderboardService leaderboard;
    private readonly VoteGuard voteGuard;
    private readonly SignalRRateLimiter rateLimiter;

    public LiveContestHub(LiveLeaderboardService leaderboard, VoteGuard voteGuard, SignalRRateLimiter rateLimiter)
    {
        this.leaderboard = leaderboard;
        this.voteGuard = voteGuard;
        this.rateLimiter = rateLimiter;
    }

    public async Task JoinContest(int contestId, string userName = "Гость")
    {
        var group = GroupName(contestId);
        await Groups.AddToGroupAsync(Context.ConnectionId, group);
        await Clients.Caller.SendAsync("LeaderboardUpdated", leaderboard.GetBoard(contestId));
        await Clients.Group(group).SendAsync("PresenceUpdated", userName, "joined");
    }

    public async Task LeaveContest(int contestId, string userName = "Гость")
    {
        var group = GroupName(contestId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
        await Clients.Group(group).SendAsync("PresenceUpdated", userName, "left");
    }

    public async Task SendLiveVote(int contestId, int entryId, int score)
    {
        if (!rateLimiter.Allow(Context.ConnectionId))
            return;

        var userKey = Context.UserIdentifier ?? Context.ConnectionId;
        if (!voteGuard.Allow($"{userKey}:{contestId}:{entryId}"))
            return;

        var board = leaderboard.ApplyVote(contestId, entryId, score);
        await Clients.Group(GroupName(contestId)).SendAsync("VoteUpdated", entryId, score);
        await Clients.Group(GroupName(contestId)).SendAsync("LeaderboardUpdated", board);
    }

    public async Task SendMessage(int contestId, string userName, string text)
    {
        if (!rateLimiter.Allow(Context.ConnectionId) || string.IsNullOrWhiteSpace(text))
            return;

        var message = new LiveMessageDto
        {
            ContestId = contestId,
            UserName = string.IsNullOrWhiteSpace(userName) ? "Гость" : userName,
            Text = text.Trim(),
            CreatedOn = DateTime.UtcNow
        };

        await Clients.Group(GroupName(contestId)).SendAsync("NewMessage", message);
    }

    private static string GroupName(int contestId) => $"contest_{contestId}";
}
