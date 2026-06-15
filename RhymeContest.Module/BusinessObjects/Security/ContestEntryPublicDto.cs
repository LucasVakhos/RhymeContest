namespace RhymeContest.Module.BusinessObjects.Security;

public sealed class ContestEntryPublicDto
{
    public int ID { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public string AuthorDisplayName { get; set; } = "Инкогнито";

    public int ScoreSum { get; set; }

    public IList<ContestRatingPublicDto> Ratings { get; set; } =
        new List<ContestRatingPublicDto>();
}
