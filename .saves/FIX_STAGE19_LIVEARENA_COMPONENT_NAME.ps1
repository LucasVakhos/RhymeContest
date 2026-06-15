param(
    [string]$Root = (Get-Location).Path
)

Write-Host "RhymeContest Stage 19 final LiveArena component-name fix: $Root"

$ErrorActionPreference = "Stop"

function Copy-PatchFile($relative) {
    $source = Join-Path $PSScriptRoot $relative
    $target = Join-Path $Root $relative
    $dir = Split-Path $target -Parent
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    Copy-Item $source $target -Force
    Write-Host "  patched $relative"
}

Copy-PatchFile "RhymeContest.Blazor.Server\Pages\LiveArena.razor"
Copy-PatchFile "RhymeContest.Blazor.Server\Shared\LiveArena\LiveArenaLeaderboard.razor"
Copy-PatchFile "RhymeContest.Blazor.Server\Startup.cs"

# The old component has the same short Razor component name as the page Pages\LiveLeaderboard.razor.
# Keep the page; remove the old embedded component to avoid tag/component discovery confusion.
$oldShared = Join-Path $Root "RhymeContest.Blazor.Server\Shared\LiveArena\LiveLeaderboard.razor"
if (Test-Path $oldShared) {
    Rename-Item $oldShared "LiveLeaderboard.razor.disabled" -Force
    Write-Host "  disabled Shared\LiveArena\LiveLeaderboard.razor"
}

Write-Host "Done. Now run: dotnet restore --no-cache; dotnet build"
