namespace RhymeContest.Blazor.Server.Services.Auth;

public sealed class OkAuthOptions
{
    public string ClientId { get; set; } = string.Empty;
    public string PublicKey { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string RedirectUri { get; set; } = string.Empty;
    public string Scope { get; set; } = "VALUABLE_ACCESS;GET_EMAIL";
}
