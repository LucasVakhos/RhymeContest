namespace RhymeContest.Module.BusinessObjects.Lifecycle;

public sealed class TopicSubmissionDecision
{
    public static TopicSubmissionDecision Allow() => new(true, "Работа может быть принята.");
    public static TopicSubmissionDecision Deny(string reason) => new(false, reason);

    private TopicSubmissionDecision(bool isAllowed, string message)
    {
        IsAllowed = isAllowed;
        Message = message;
    }

    public bool IsAllowed { get; }
    public string Message { get; }
}
