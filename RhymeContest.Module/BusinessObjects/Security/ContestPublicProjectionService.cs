namespace RhymeContest.Module.BusinessObjects.Security;

public interface IContestPublicProjectionService
{
    ContestEntryPublicDto ToPublicDto(ApplicationUser? viewer, ContestEntry entry);
}

public sealed class ContestPublicProjectionService : IContestPublicProjectionService
{
    private readonly IContestVisibilityService visibility;

    public ContestPublicProjectionService()
        : this(new ContestVisibilityService())
    {
    }

    public ContestPublicProjectionService(IContestVisibilityService visibility)
    {
        this.visibility = visibility;
    }

    public ContestEntryPublicDto ToPublicDto(ApplicationUser? viewer, ContestEntry entry)
    {
        var result = new ContestEntryPublicDto
        {
            ID = entry.ID,
            Title = TryGetString(entry, "Title") ?? string.Empty,
            Text = TryGetString(entry, "Text") ?? TryGetString(entry, "Content") ?? string.Empty,
            AuthorDisplayName = visibility.CanSeeEntryAuthor(viewer, entry)
                ? GetAuthorName(entry)
                : "Инкогнито",
            ScoreSum = TryGetInt(entry, "ScoreSum") ?? 0
        };

        var ratings = TryGetRatings(entry);
        foreach (var rating in ratings)
        {
            if (!visibility.CanSeeScoreValue(viewer, rating))
                continue;

            result.Ratings.Add(new ContestRatingPublicDto
            {
                ID = rating.ID,
                Score = rating.Score,
                Comment = visibility.CanSeeScoreComment(viewer, rating)
                    ? TryGetString(rating, "Comment")
                    : null,
                IsCounted = rating.IsCounted,
                IsPenalty = rating.IsPenalty,
                VoterDisplayName = visibility.CanSeeVoteAuthor(viewer, rating)
                    ? GetVoterName(rating)
                    : "Инкогнито"
            });
        }

        return result;
    }

    private static string GetAuthorName(ContestEntry entry)
    {
        if (entry.Author == null)
            return "Инкогнито";

        if (!string.IsNullOrWhiteSpace(entry.Author.DisplayName))
            return entry.Author.DisplayName;

        return entry.Author.UserName;
    }

    private static string GetVoterName(ContestRating rating)
    {
        if (rating.Voter == null)
            return "Гость";

        if (!string.IsNullOrWhiteSpace(rating.Voter.DisplayName))
            return rating.Voter.DisplayName;

        return rating.Voter.UserName;
    }

    private static IEnumerable<ContestRating> TryGetRatings(ContestEntry entry)
    {
        var property = entry.GetType().GetProperty("Ratings");
        if (property?.GetValue(entry) is IEnumerable<ContestRating> ratings)
            return ratings;

        return Enumerable.Empty<ContestRating>();
    }

    private static string? TryGetString(object obj, string propertyName)
    {
        return obj.GetType().GetProperty(propertyName)?.GetValue(obj) as string;
    }

    private static int? TryGetInt(object obj, string propertyName)
    {
        var value = obj.GetType().GetProperty(propertyName)?.GetValue(obj);
        return value is int i ? i : null;
    }
}
