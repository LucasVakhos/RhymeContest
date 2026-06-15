Write-Host "RhymeContest Stage 19 Blazor pages fix: $PWD"

$ErrorActionPreference = "Stop"

$pages = Join-Path $PWD "RhymeContest.Blazor.Server\Pages"
if (!(Test-Path $pages)) {
    throw "Cannot find RhymeContest.Blazor.Server\Pages. Run this script from the solution root."
}

# The archive already contains fixed files. This script is intentionally small:
# it cleans stale generated Razor output so the next build uses the patched pages.
Get-ChildItem -Path $PWD -Directory -Recurse -Force -Include bin,obj | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Done. Now run: dotnet restore --no-cache; dotnet build"
