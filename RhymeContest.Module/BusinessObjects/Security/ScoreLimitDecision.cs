namespace RhymeContest.Module.BusinessObjects.Security;

public sealed class ScoreLimitDecision
{
    public int RequestedScore { get; init; }

    public int EffectiveScore { get; init; }

    public bool WasChanged => RequestedScore != EffectiveScore;

    public string? Message { get; init; }

    public static ScoreLimitDecision Accepted(int score)
    {
        return new ScoreLimitDecision
        {
            RequestedScore = score,
            EffectiveScore = score
        };
    }

    public static ScoreLimitDecision ChangedToDefault(int requestedScore, int defaultScore, string message)
    {
        return new ScoreLimitDecision
        {
            RequestedScore = requestedScore,
            EffectiveScore = defaultScore,
            Message = message
        };
    }
}
