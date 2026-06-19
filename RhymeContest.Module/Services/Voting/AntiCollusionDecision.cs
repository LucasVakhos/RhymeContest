namespace RhymeContest.Module.Services.Voting;

public sealed class AntiCollusionDecision
{
    public int SuspicionScore { get; init; }
    public bool ShouldShadowBan { get; init; }
    public string Reason { get; init; } = "";
}
