using System.Text;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.EFCore;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RhymeContest.Blazor.Server.Services.Auth;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Module.BusinessObjects.Security;

namespace RhymeContest.Blazor.Server.Controllers.Auth;

[Route("auth/ok")]
public sealed class OkAuthController : Controller
{
    private const string StateSessionKey = "RhymeContest.OkAuth.State";
    private const string ProviderName = "Odnoklassniki";

    private readonly OkAuthService okAuthService;
    private readonly IConfiguration configuration;
    private readonly SignInManager signInManager;

    public OkAuthController(
        OkAuthService okAuthService,
        IConfiguration configuration,
        SignInManager signInManager)
    {
        this.okAuthService = okAuthService;
        this.configuration = configuration;
        this.signInManager = signInManager;
    }

    [HttpGet("login")]
    public IActionResult Login([FromQuery] string? returnUrl = null)
    {
        var state = Guid.NewGuid().ToString("N");
        HttpContext.Session.SetString(StateSessionKey, state);
        return Redirect(okAuthService.BuildLoginUrl(state, returnUrl));
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback(
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(error))
            return BadRequest("Ошибка авторизации OK.ru: " + error);

        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(state))
            return BadRequest("OK.ru не вернул код авторизации или state.");

        var returnUrl = ExtractReturnUrl(state, out var clearState);
        var savedState = HttpContext.Session.GetString(StateSessionKey);
        if (string.IsNullOrWhiteSpace(savedState) || !string.Equals(savedState, clearState, StringComparison.Ordinal))
            return BadRequest("Некорректный OAuth state.");

        HttpContext.Session.Remove(StateSessionKey);

        var accessToken = await okAuthService.ExchangeCodeAsync(code, cancellationToken);
        var profile = await okAuthService.GetCurrentUserAsync(accessToken, cancellationToken);

        await using var dbContext = CreateRegistrationDbContext();
        var user = await FindOrCreateUserAsync(dbContext, profile, cancellationToken);

        var result = signInManager.SignIn(user);
        if (!result.Succeeded)
            return BadRequest(result.Error?.Message ?? "Не удалось войти через OK.");

        return LocalRedirect(IsSafeLocalUrl(returnUrl) ? returnUrl! : "/");
    }

    private RhymeContestDbContext CreateRegistrationDbContext()
    {
        var connectionString = configuration.GetConnectionString("ConnectionString");
#if EASYTEST
        if (configuration.GetConnectionString("EasyTestConnectionString") != null)
            connectionString = configuration.GetConnectionString("EasyTestConnectionString");
#endif
        ArgumentNullException.ThrowIfNull(connectionString);

        var options = new DbContextOptionsBuilder<RhymeContestDbContext>()
            .UseSqlServer(connectionString)
            .UseChangeTrackingProxies()
            .UseObjectSpaceLinkProxies()
            .Options;

        return new RhymeContestDbContext(options);
    }

    private async Task<ApplicationUser> FindOrCreateUserAsync(RhymeContestDbContext dbContext, OkUserProfile profile, CancellationToken cancellationToken)
    {
        var providerUserKey = profile.Uid;

        var login = await dbContext.UserLoginsInfo
            .Include(x => x.User)
            .FirstOrDefaultAsync(x =>
                x.LoginProviderName == ProviderName &&
                x.ProviderUserKey == providerUserKey,
                cancellationToken);

        if (login?.User != null)
            return login.User;

        var email = NormalizeEmail(profile.Email, profile.Uid);
        var user = await dbContext.Users
            .Include(x => x.Roles)
            .Include(x => x.SiteRoles)
            .FirstOrDefaultAsync(x => x.UserName == email, cancellationToken);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                DisplayName = profile.GetDisplayName(),
                IsActive = true
            };

            dbContext.Users.Add(user);
        }
        else if (string.IsNullOrWhiteSpace(user.DisplayName) || user.DisplayName == "DisplayName")
        {
            user.DisplayName = profile.GetDisplayName();
        }

        dbContext.UserLoginsInfo.Add(new ApplicationUserLoginInfo
        {
            LoginProviderName = ProviderName,
            ProviderUserKey = providerUserKey,
            User = user
        });

        await EnsureDefaultReaderRoleAsync(dbContext, user, cancellationToken);
        await EnsureDefaultReaderSiteRoleAsync(dbContext, user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return user;
    }

    private async Task EnsureDefaultReaderRoleAsync(RhymeContestDbContext dbContext, ApplicationUser user, CancellationToken cancellationToken)
    {
        var readerRole = await dbContext.Roles.FirstOrDefaultAsync(x => x.Name == "Reader", cancellationToken)
            ?? await dbContext.Roles.FirstOrDefaultAsync(x => x.Name == "Reader (Judge)", cancellationToken)
            ?? await dbContext.Roles.FirstOrDefaultAsync(x => x.Name == "Читатель", cancellationToken);

        if (readerRole != null && !user.Roles.Any(x => x.ID == readerRole.ID))
            user.Roles.Add(readerRole);
    }


    private async Task EnsureDefaultReaderSiteRoleAsync(RhymeContestDbContext dbContext, ApplicationUser user, CancellationToken cancellationToken)
    {
        var readerSiteRole = await dbContext.ApplicationRoles
            .FirstOrDefaultAsync(x => x.RoleType == SystemRole.Reader, cancellationToken)
            ?? await dbContext.ApplicationRoles.FirstOrDefaultAsync(x => x.Name == "Reader", cancellationToken)
            ?? await dbContext.ApplicationRoles.FirstOrDefaultAsync(x => x.Name == "Читатель", cancellationToken);

        if (readerSiteRole == null)
        {
            readerSiteRole = new ApplicationRole
            {
                Name = "Читатель",
                RoleType = SystemRole.Reader
            };

            dbContext.ApplicationRoles.Add(readerSiteRole);
        }

        if (!user.SiteRoles.Any(x => x.ID == readerSiteRole.ID))
            user.SiteRoles.Add(readerSiteRole);
    }

    private static string NormalizeEmail(string? email, string uid)
    {
        if (!string.IsNullOrWhiteSpace(email))
            return email.Trim();

        return $"ok_{uid}@rhymecontest.local";
    }

    private static string? ExtractReturnUrl(string state, out string clearState)
    {
        var parts = state.Split('|', 2);
        clearState = parts[0];

        if (parts.Length != 2)
            return null;

        try
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(parts[1]));
        }
        catch
        {
            return null;
        }
    }

    private bool IsSafeLocalUrl(string? url)
    {
        return !string.IsNullOrWhiteSpace(url) && Url.IsLocalUrl(url);
    }
}
