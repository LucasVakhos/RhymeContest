namespace RhymeContest.Blazor.Server.Services.Production;

public class LiveMessageDto
{
    public int ContestId { get; set; }
    public string UserName { get; set; } = "Гость";
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public bool IsSystem { get; set; }
}
