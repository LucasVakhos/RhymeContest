param(
    [string]$Root = (Get-Location).Path
)

Write-Host "RhymeContest Stage 20 live contest cycle patch: $Root"

$ErrorActionPreference = "Stop"
$patchRoot = Join-Path $PSScriptRoot "patch_files"

function Copy-PatchFile([string]$relativePath) {
    $source = Join-Path $patchRoot $relativePath
    $target = Join-Path $Root $relativePath
    $folder = Split-Path $target -Parent
    if (!(Test-Path $folder)) { New-Item -ItemType Directory -Path $folder -Force | Out-Null }
    Copy-Item $source $target -Force
    Write-Host "  + $relativePath"
}

Copy-PatchFile "RhymeContest.Module\BusinessObjects\Workflow\ContestStage20CycleEngine.cs"
Copy-PatchFile "RhymeContest.Module\Controllers\ContestStage20WorkflowController.cs"
Copy-PatchFile "RhymeContest.Blazor.Server\Pages\ContestCycle.razor"

# EF Core proxy fix: XAF security objects are not compatible with ChangeTrackingProxies.
Get-ChildItem $Root -Recurse -Filter *.cs | ForEach-Object {
    $path = $_.FullName
    $text = Get-Content $path -Raw
    if ($text -match "UseChangeTrackingProxies") {
        $newText = $text -replace "(?m)^\s*options\.UseChangeTrackingProxies\(\);\s*\r?\n", ""
        $newText = $newText -replace "(?m)^\s*builder\.UseChangeTrackingProxies\(\);\s*\r?\n", ""
        $newText = $newText -replace "\.UseChangeTrackingProxies\(\)", ""
        if ($newText -ne $text) {
            Set-Content -Path $path -Value $newText -Encoding UTF8
            Write-Host "  - removed UseChangeTrackingProxies: $($path.Substring($Root.Length).TrimStart('\'))"
        }
    }
}

# Register ContestSubmissionRequest in DbContext if it is not already registered.
$dbContext = Join-Path $Root "RhymeContest.Module\BusinessObjects\RhymeContestDbContext.cs"
if (Test-Path $dbContext) {
    $text = Get-Content $dbContext -Raw
    if ($text -notmatch "DbSet<\s*ContestSubmissionRequest\s*>") {
        $text = $text -replace "(public DbSet<ContestTopicSelectionVote> ContestTopicSelectionVotes \{ get; set; \}\s*)", "`$1        public DbSet<RhymeContest.Module.BusinessObjects.Submission.ContestSubmissionRequest> ContestSubmissionRequests { get; set; }`r`n"
        if ($text -notmatch "ContestSubmissionRequests") {
            $text = $text -replace "(public DbSet<RhymeContest\.Module\.BusinessObjects\.ContestRating> ContestRatings \{ get; set; \}\s*)", "        public DbSet<RhymeContest.Module.BusinessObjects.Submission.ContestSubmissionRequest> ContestSubmissionRequests { get; set; }`r`n        `$1"
        }
        Set-Content -Path $dbContext -Value $text -Encoding UTF8
        Write-Host "  + DbSet ContestSubmissionRequests"
    }
}

# Add a link from Contest.razor to the Stage 20 cycle page.
$contestPage = Join-Path $Root "RhymeContest.Blazor.Server\Pages\Contest.razor"
if (Test-Path $contestPage) {
    $text = Get-Content $contestPage -Raw
    if ($text -notmatch "/cycle") {
        $text = $text -replace "(<a class=\"scc-button scc-button-ghost\" href=\"/contests\">Все конкурсы</a>)", "<a class=\"scc-button scc-button-ghost\" href=\"/contest/@CurrentContest.ID/cycle\">Цикл конкурса</a>`r`n                    `$1"
        Set-Content -Path $contestPage -Value $text -Encoding UTF8
        Write-Host "  + Contest.razor cycle link"
    }
}

# Correct PowerShell-friendly cleanup. Ignore missing directories.
$dirs = @(
    "RhymeContest.Blazor.Server\bin",
    "RhymeContest.Blazor.Server\obj",
    "RhymeContest.Module\bin",
    "RhymeContest.Module\obj"
)
foreach ($dir in $dirs) {
    $full = Join-Path $Root $dir
    if (Test-Path $full) {
        Remove-Item $full -Recurse -Force
        Write-Host "  - removed $dir"
    }
}

Write-Host "Done. Now run: dotnet restore --no-cache; dotnet build"
