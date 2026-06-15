
namespace RhymeContest.Module.BusinessObjects.AI;

public class PoemCritique
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PoemId { get; set; }

    public string? Strengths { get; set; }
    public string? Weaknesses { get; set; }
    public string? Suggestions { get; set; }
}
