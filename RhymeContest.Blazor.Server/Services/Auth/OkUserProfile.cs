using System.Text.Json.Serialization;

namespace RhymeContest.Blazor.Server.Services.Auth;

public sealed class OkUserProfile
{
    [JsonPropertyName("uid")]
    public string Uid { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("pic128x128")]
    public string? Pic128x128 { get; set; }

    public string GetDisplayName()
    {
        if (!string.IsNullOrWhiteSpace(Name))
            return Name!;

        var fullName = string.Join(" ", new[] { FirstName, LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
        return string.IsNullOrWhiteSpace(fullName) ? $"OK {Uid}" : fullName;
    }
}
