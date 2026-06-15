
namespace RhymeContest.Module.BusinessObjects.AI;

public class PoemAnalysis
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PoemId { get; set; }

    public int RhythmScore { get; set; }
    public string? RhymeScheme { get; set; }
    public string? Emotion { get; set; }
    public int SkillLevel { get; set; }

    public string? Notes { get; set; }
}
