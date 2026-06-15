namespace RhymeContest.Module.BusinessObjects.Security;

public sealed class ContestRatingPublicDto
{
    public int ID { get; set; }

    public int Score { get; set; }

    public string? Comment { get; set; }

    public bool IsCounted { get; set; }

    public bool IsPenalty { get; set; }

    public string VoterDisplayName { get; set; } = "Инкогнито";
}
