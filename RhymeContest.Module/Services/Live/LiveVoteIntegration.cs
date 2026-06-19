using RhymeContest.Module.Services.Voting;

namespace RhymeContest.Module.Services.Live;

public class LiveVoteIntegration
{
    private readonly LiveVoteStreamService stream;

    public LiveVoteIntegration(LiveVoteStreamService stream)
    {
        this.stream = stream;
    }

    public void OnVoteChanged(int entryId)
    {
        stream.Invalidate(entryId);
    }

    public LeaderboardDelta OnVoteDelta(LeaderboardDelta delta)
    {
        // Hook point for SignalR broadcast:
        // Clients.Group($"contest:{delta.ContestId}").SendAsync("LeaderboardDelta", delta)
        return delta;
    }
}
