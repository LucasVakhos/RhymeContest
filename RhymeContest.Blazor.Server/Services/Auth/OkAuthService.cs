using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace RhymeContest.Blazor.Server.Services.Auth;

public sealed class OkAuthService
{
    private const string AuthorizeEndpoint = "https://connect.ok.ru/oauth/authorize";
    private const string TokenEndpoint = "https://api.ok.ru/oauth/token.do";
    private const string RestEndpoint = "https://api.ok.ru/fb.do";

    private readonly HttpClient httpClient;
    private readonly OkAuthOptions options;

    public OkAuthService(HttpClient httpClient, IOptions<OkAuthOptions> options)
    {
        this.httpClient = httpClient;
        this.options = options.Value;
    }

    public string BuildLoginUrl(string state, string? returnUrl = null)
    {
        EnsureConfigured();

        var callbackState = string.IsNullOrWhiteSpace(returnUrl)
            ? state
            : $"{state}|{Convert.ToBase64String(Encoding.UTF8.GetBytes(returnUrl))}";

        var query = new Dictionary<string, string?>
        {
            ["client_id"] = options.ClientId,
            ["response_type"] = "code",
            ["redirect_uri"] = options.RedirectUri,
            ["scope"] = options.Scope,
            ["state"] = callbackState
        };

        return AuthorizeEndpoint + "?" + ToQueryString(query);
    }

    public async Task<string> ExchangeCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["code"] = code,
            ["client_id"] = options.ClientId,
            ["client_secret"] = options.ClientSecret,
            ["redirect_uri"] = options.RedirectUri,
            ["grant_type"] = "authorization_code"
        });

        using var response = await httpClient.PostAsync(TokenEndpoint, content, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty("access_token", out var tokenElement))
            throw new InvalidOperationException("OK OAuth не вернул access_token.");

        return tokenElement.GetString() ?? throw new InvalidOperationException("OK OAuth вернул пустой access_token.");
    }

    public async Task<OkUserProfile> GetCurrentUserAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        // Важно: OK Graph API по документации сейчас предназначен для групп.
        // Для регистрации пользователя используем официальный REST-метод users.getCurrentUser.
        var parameters = new SortedDictionary<string, string?>
        {
            ["application_key"] = options.PublicKey,
            ["format"] = "json",
            ["method"] = "users.getCurrentUser"
        };
        parameters["sig"] = BuildSignedRequest(parameters, accessToken);

        var url = RestEndpoint + "?" + ToQueryString(parameters) + "&access_token=" + Uri.EscapeDataString(accessToken);
        using var response = await httpClient.GetAsync(url, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        var profile = JsonSerializer.Deserialize<OkUserProfile>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (profile == null || string.IsNullOrWhiteSpace(profile.Uid))
            throw new InvalidOperationException("OK API не вернул uid пользователя.");

        return profile;
    }

    private string BuildSignedRequest(SortedDictionary<string, string?> parameters, string accessToken)
    {
        var sessionSecret = Md5(accessToken + options.ClientSecret);
        var raw = string.Concat(parameters.Select(x => x.Key + "=" + (x.Value ?? string.Empty)));
        return Md5(raw + sessionSecret);
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(options.ClientId) ||
            string.IsNullOrWhiteSpace(options.PublicKey) ||
            string.IsNullOrWhiteSpace(options.ClientSecret) ||
            string.IsNullOrWhiteSpace(options.RedirectUri))
        {
            throw new InvalidOperationException("Не заполнена секция OkAuth в appsettings.json.");
        }
    }

    private static string Md5(string text)
    {
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes(text));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static string ToQueryString(IEnumerable<KeyValuePair<string, string?>> values)
    {
        return string.Join("&", values
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => Uri.EscapeDataString(x.Key) + "=" + Uri.EscapeDataString(x.Value!)));
    }
}
