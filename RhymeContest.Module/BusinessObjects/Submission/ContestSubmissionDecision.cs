namespace RhymeContest.Module.BusinessObjects.Submission;

public sealed record ContestSubmissionDecision(bool IsAllowed, string? Message = null)
{
    public static ContestSubmissionDecision Allow(string? message = null) => new(true, message);
    public static ContestSubmissionDecision Deny(string message) => new(false, message);
}
