
namespace RhymeContest.Module.BusinessObjects.AI;

public class ThemeSuggestionEngine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Context { get; set; }
    public string? SuggestedThemes { get; set; }
}
