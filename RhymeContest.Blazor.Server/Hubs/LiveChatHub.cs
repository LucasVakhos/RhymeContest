
using Microsoft.AspNetCore.SignalR;

namespace RhymeContest.Blazor.Server.Hubs;

public class LiveChatHub : Hub
{
    public async Task SendMessage(string contestId, string user, string message)
    {
        await Clients.Group(contestId)
            .SendAsync("ReceiveMessage", user, message, DateTime.UtcNow);
    }

    public async Task Join(string contestId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, contestId);
    }

    public async Task Leave(string contestId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, contestId);
    }
}
