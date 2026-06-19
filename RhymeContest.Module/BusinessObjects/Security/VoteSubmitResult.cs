namespace RhymeContest.Module.BusinessObjects.Security;

public sealed record VoteSubmitResult(
    bool IsAccepted,
    ContestRating? Rating = null,
    string? Message = null,
    bool IsCounted = false,
    int? FinalScore = null,
    int? RequestedScore = null)
{
    public static VoteSubmitResult Accepted(ContestRating rating, string? message = null) =>
        new(true, rating, message, rating.IsCounted, rating.Score, rating.Score);

    public static VoteSubmitResult Rejected(string message, int? requestedScore = null) =>
        new(false, null, message, false, null, requestedScore);
}
