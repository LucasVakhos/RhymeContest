param(
    [string]$Root = (Get-Location).Path
)
$ErrorActionPreference = "Stop"
Write-Host "RhymeContest XAF EFCore service-provider safe fix: $Root"

$files = @(
    (Join-Path $Root "RhymeContest.Blazor.Server\Startup.cs"),
    (Join-Path $Root "RhymeContest.Win\Startup.cs")
)

foreach($file in $files) {
    if(!(Test-Path $file)) { continue }
    $text = Get-Content $file -Raw
    if($text -notmatch 'using DevExpress\.ExpressApp\.EFCore;') {
        $text = $text -replace '(using DevExpress\.ExpressApp\.ApplicationBuilder;\r?\n)', "`$1using DevExpress.ExpressApp.EFCore;`r`n"
    }
    $text = $text -replace 'options\.UseConnectionString\(connectionString\);', "options.UseSqlServer(connectionString);`r`n                        options.UseChangeTrackingProxies();`r`n                        options.UseObjectSpaceLinkProxies();"
    Set-Content -Path $file -Value $text -Encoding UTF8
    Write-Host "  - patched $file"
}

Get-ChildItem $Root -Recurse -Directory -Include bin,obj -ErrorAction SilentlyContinue | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "Done. Now run: dotnet clean; dotnet restore --no-cache; dotnet build"
