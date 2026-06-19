using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor.Services;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Security.Authentication;
using DevExpress.ExpressApp.Security.Authentication.ClientServer;
using DevExpress.ExpressApp.EFCore;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RhymeContest.Blazor.Server.Services;
using RhymeContest.Blazor.Server.Hubs;
using RhymeContest.Blazor.Server.Services.Production;
using RhymeContest.WebApi.JWT;
using RhymeContest.Module.BusinessObjects;
using RhymeContest.Blazor.Server.Services.Auth;
using RhymeContest.Blazor.Server.Services.Voting;
using System.Text;

namespace RhymeContest.Blazor.Server
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // Этот метод вызывается средой выполнения. Используйте этот метод для добавления служб в контейнер.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(typeof(Microsoft.AspNetCore.SignalR.HubConnectionHandler<>), typeof(ProxyHubConnectionHandler<>));

            services.AddRazorPages();
            services.AddServerSideBlazor();
            services.AddMemoryCache();
            services.AddDistributedMemoryCache();
            services.AddSession(options =>
            {
                options.Cookie.Name = ".RhymeContest.Session";
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.IdleTimeout = TimeSpan.FromMinutes(20);
            });
            services.Configure<OkAuthOptions>(Configuration.GetSection("OkAuth"));
            services.AddHttpClient<OkAuthService>();
            // ВАЖНО: не регистрируем RhymeContestDbContext через обычный AddDbContext.
            // Для XAF Security EF Core контекст должен создаваться через AddSecuredEFCore().WithDbContext(...).
            // Обычная регистрация перехватывала DbContextOptions и ломала обновление схемы с ошибкой
            // Unable to resolve service: ISecurityEnabledOption.
            services.AddSingleton<VoteGuard>();
            services.AddSingleton<SignalRRateLimiter>();
            services.AddSingleton<LeaderboardCache>();
            services.AddSingleton<RhymeContest.Blazor.Server.Services.Production.LiveLeaderboardService>();
            services.AddHttpContextAccessor();

            // Public Razor pages (/contests, /poems, /author/...) inject RhymeContestDbContext directly.
            // We intentionally do NOT use services.AddDbContext<RhymeContestDbContext>() here,
            // because a normal EF registration can interfere with XAF SecuredEFCore options.
            // This manual scoped factory is only for public read/write Razor pages.
            services.AddScoped<RhymeContest.Module.BusinessObjects.RhymeContestDbContext>(_ =>
            {
                string? connectionString = Configuration.GetConnectionString("ConnectionString");
#if EASYTEST
                connectionString = Configuration.GetConnectionString("EasyTestConnectionString") ?? connectionString;
#endif
                ArgumentNullException.ThrowIfNull(connectionString);

                var optionsBuilder = new DbContextOptionsBuilder<RhymeContest.Module.BusinessObjects.RhymeContestDbContext>();
                optionsBuilder.UseSqlServer(connectionString);
                optionsBuilder.UseObjectSpaceLinkProxies();
                return new RhymeContest.Module.BusinessObjects.RhymeContestDbContext(optionsBuilder.Options);
            });

            services.AddRhymeContestVotingV41();
            services.AddScoped<IAuthenticationTokenProvider, JwtTokenProviderService>();
            services.AddScoped<CircuitHandler, CircuitHandlerProxy>();
            services.AddXaf(Configuration, builder =>
            {
                builder.UseApplication<RhymeContestBlazorApplication>();

                builder.AddXafWebApi(webApiBuilder =>
                {
                    webApiBuilder.ConfigureOptions(options =>
                    {
                        // Сделайте ваши бизнес-объекты доступными в Web API и сгенерируйте для них HTTP-методы GET, POST, PUT и DELETE.
                        // options.BusinessObject<YourBusinessObject>();
                    });
                });

                builder.Modules
                    .AddConditionalAppearance()
                    .AddValidation(options =>
                    {
                        options.AllowValidationDetailsAccess = false;
                    })
                    .Add<RhymeContest.Module.RhymeContestModule>()
                    .Add<RhymeContestBlazorModule>();
                builder.ObjectSpaceProviders
                    .AddSecuredEFCore(options =>
                    {
                        options.PreFetchReferenceProperties();
                    })
                    .WithDbContext<RhymeContest.Module.BusinessObjects.RhymeContestDbContext>((serviceProvider, options) =>
                    {
                        // Раскомментируйте этот код, чтобы использовать базу данных в оперативной памяти. Эта база данных создается заново при каждом запуске сервера. При использовании базы данных в оперативной памяти вам не нужно выполнять миграцию при изменении модели данных.
                        // Не используйте этот код в рабочей среде, чтобы избежать потери данных.
                        // We recommend that you refer to the following help topic before you use an in-memory database: https://docs.microsoft.com/en-us/ef/core/testing/in-memory
                        //options.UseInMemoryDatabase();
                        string connectionString = null;
                        if (Configuration.GetConnectionString("ConnectionString") != null)
                        {
                            connectionString = Configuration.GetConnectionString("ConnectionString");
                        }
#if EASYTEST
                        if(Configuration.GetConnectionString("EasyTestConnectionString") != null) {
                            connectionString = Configuration.GetConnectionString("EasyTestConnectionString");
                        }
#endif
                        ArgumentNullException.ThrowIfNull(connectionString);
                        options.UseSqlServer(connectionString);
                        // Do not enable UseChangeTrackingProxies() here.
                        // DevExpress/XAF security entities such as ApplicationPermission
                        // contain non-virtual scalar properties (for example Allowed),
                        // and EF Core change-tracking proxies require every mapped property
                        // on every mapped entity to be virtual.
                        options.UseObjectSpaceLinkProxies();
                    })
                    .AddNonPersistent();
                builder.Security
                    .UseIntegratedMode(options =>
                    {
                        options.Lockout.Enabled = true;

                        options.RoleType = typeof(PermissionPolicyRole);
                        // ApplicationUser descends from PermissionPolicyUser and supports the OAuth authentication. For more information, refer to the following topic: https://docs.devexpress.com/eXpressAppFramework/402197
                        // Если ваше приложение использует PermissionPolicyUser или пользовательский тип пользователя, задайте свойство UserType следующим образом:
                        options.UserType = typeof(RhymeContest.Module.BusinessObjects.ApplicationUser);
                        // ApplicationUserLoginInfo необходим только для приложений, использующих тип пользователя ApplicationUser.
                        // Если вы используете PermissionPolicyUser или пользовательский тип пользователя, закомментируйте следующую строку:
                        options.UserLoginInfoType = typeof(RhymeContest.Module.BusinessObjects.ApplicationUserLoginInfo);
                        options.Events.OnSecurityStrategyCreated += securityStrategy =>
                        {
                            // Use the 'PermissionsReloadMode.NoCache' option to load the most recent permissions from the database once
                            // для каждого экземпляра DbContext, когда доступ к защищенным данным осуществляется через этот экземпляр в первый раз.
                            // Use the 'PermissionsReloadMode.CacheOnFirstAccess' option to reduce the number of database queries.
                            // В этом случае запросы на получение разрешений загружаются и кэшируются при первом обращении к защищенным данным
                            // и используется до тех пор, пока текущий пользователь не выйдет из системы.
                            // See the following article for more details: https://docs.devexpress.com/eXpressAppFramework/DevExpress.ExpressApp.Security.SecurityStrategy.PermissionsReloadMode.
                            ((SecurityStrategy)securityStrategy).PermissionsReloadMode = PermissionsReloadMode.NoCache;
                        };
                    })
                    .AddPasswordAuthentication(options =>
                    {
                        options.IsSupportChangePassword = true;
                    });
            });
            var authentication = services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            });
            authentication.AddCookie(options =>
            {
                options.LoginPath = "/LoginPage";
            });
            authentication.AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    //ValidIssuer = Конфигурация[&quot;Аутентификация:Jwt:Эмитент&quot;],
                    //ValidAudience = Конфигурация[&quot;Аутентификация:Jwt:Аудитория&quot;],
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Authentication:Jwt:IssuerSigningKey"])),
                    AuthenticationType = JwtBearerDefaults.AuthenticationScheme
                };
            });
            services.AddAuthorization(options =>
            {
                // XAF Blazor UI входит через CookieAuthenticationDefaults.AuthenticationScheme,
                // а Web API может использовать JwtBearerDefaults.AuthenticationScheme.
                // Если оставить здесь только JWT, пользователь успешно получает cookie,
                // но защищённые XAF-страницы всё равно считают его неавторизованным
                // и возвращают назад на /LoginPage.
                options.DefaultPolicy = new AuthorizationPolicyBuilder(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    JwtBearerDefaults.AuthenticationScheme)
                        .RequireAuthenticatedUser()
                        .RequireXafAuthentication()
                        .Build();
            });

            // Stage 19 runtime-safe mode:
            // OData EDM generation currently throws TargetInvocationException on startup
            // after the contest model extensions. Keep controllers alive, but disable
            // AddRouteComponents until the EDM model is reviewed separately.
            services
                .AddControllers()
                .AddOData(options =>
                {
                    options.EnableQueryFeatures(100);
                });

            services.AddSwaggerGen(c =>
            {
                c.EnableAnnotations();
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "RhymeContest API",
                    Version = "v1",
                    Description = @"Use AddXafWebApi(options) in the RhymeContest.Blazor.Server\Startup.cs file to make Business Objects available in the Web API."
                });
                c.AddSecurityDefinition("JWT", new OpenApiSecurityScheme()
                {
                    Type = SecuritySchemeType.Http,
                    Name = "Bearer",
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement() {
                    {
                        new OpenApiSecurityScheme() {
                            Reference = new OpenApiReference() {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "JWT"
                            }
                        },
                        new string[0]
                    },
                });
            });

            services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(o =>
            {
                //Приведенный ниже код указывает, что имена свойств в объекте, сериализованном в формате JSON, всегда должны точно совпадать
                //введите имена свойств в соответствующей среде CLR, чтобы имена свойств корректно отображались в пользовательском интерфейсе Swagger.
                //XPO чувствителен к регистру и требует этой настройки, чтобы данные примера запроса, отображаемые Swagger, всегда были действительными.
                //Прокомментируйте этот код, чтобы вернуться к поведению по умолчанию.
                //See the following article for more information: https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializeroptions.propertynamingpolicy
                o.JsonSerializerOptions.PropertyNamingPolicy = null;
            });
        }

        // Этот метод вызывается средой выполнения. Используйте этот метод для настройки конвейера HTTP-запросов.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RhymeContest WebApi v1");
                });
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. To change this for production scenarios, see: https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseRequestLocalization();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseAntiforgery();
            app.UseXaf();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapXafEndpoints();
                endpoints.MapBlazorHub();
                endpoints.MapHub<LiveContestHub>("/hubs/live-contest");
                endpoints.MapFallbackToPage("/_Host");
                endpoints.MapControllers();
            });
        }
    }
}



