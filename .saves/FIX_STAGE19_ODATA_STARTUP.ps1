$ErrorActionPreference = 'Stop'
$root = Get-Location
$startup = Join-Path $root 'RhymeContest.Blazor.Server\Startup.cs'
if (!(Test-Path $startup)) { throw "Startup.cs not found: $startup" }

Write-Host "RhymeContest OData startup-safe fix: $root"
$text = Get-Content $startup -Raw -Encoding UTF8

# Backup once
$bak = "$startup.bak_odata_startup"
if (!(Test-Path $bak)) { Copy-Item $startup $bak }

$old = @'
            services
                .AddControllers()
                .AddOData((options, serviceProvider) =>
                {
                    options
                        .AddRouteComponents("api/odata", new EdmModelBuilder(serviceProvider).GetEdmModel(), Microsoft.OData.ODataVersion.V401, _routeServices =>
                        {
                            _routeServices.ConfigureXafWebApiServices();
                        })
                        .EnableQueryFeatures(100);
                });
'@

$new = @'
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
'@

if ($text.Contains($old)) {
    $text = $text.Replace($old, $new)
} else {
    # Fallback regex for formatting differences
    $pattern = '(?s)\s*services\s*\.AddControllers\(\)\s*\.AddOData\(\(options,\s*serviceProvider\)\s*=>\s*\{\s*options\s*\.AddRouteComponents\("api/odata".*?\)\s*\.EnableQueryFeatures\(100\);\s*\}\);'
    if ($text -match $pattern) {
        $text = [regex]::Replace($text, $pattern, "`r`n$new", 1)
    } else {
        Write-Warning 'OData route block was not found. Startup.cs was not changed.'
    }
}

# Remove now-unused XAF WebApi using only if present. Keeping it would not break build,
# but removing avoids warning/noise in some configurations.
$text = $text.Replace("using DevExpress.ExpressApp.WebApi.Services;`r`n", "")
$text = $text.Replace("using DevExpress.ExpressApp.WebApi.Services;`n", "")

Set-Content $startup $text -Encoding UTF8
Write-Host 'Done. Now run: dotnet restore --no-cache; dotnet build; dotnet run --project .\RhymeContest.Blazor.Server\RhymeContest.Blazor.Server.csproj'
