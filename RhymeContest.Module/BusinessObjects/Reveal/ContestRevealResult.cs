namespace RhymeContest.Module.BusinessObjects.Reveal;

public sealed class ContestRevealResult
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public ContestRevealSnapshot? Snapshot { get; set; }

    public int EntriesCount { get; set; }

    public int WinnersCount { get; set; }

    public IList<string> Warnings { get; set; } = new List<string>();
}
