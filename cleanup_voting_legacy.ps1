# Запускать из корня решения:
# PS C:\Users\user\source\repos\RhymeContest> .\cleanup_voting_legacy.ps1

$VotingPath = ".\RhymeContest.Module\Services\Voting"

if (!(Test-Path $VotingPath)) {
    New-Item -Path $VotingPath -ItemType Directory | Out-Null
}

$Keep = @(
    "VoteCommand.cs",
    "VoteResult.cs",
    "FraudDetector.cs",
    "ReputationServiceXaf.cs",
    "LiveRedditLeaderboardCache.cs",
    "VoteServiceV3_4_Xaf.cs"
)

Write-Host "Cleaning old voting files..." -ForegroundColor Yellow

Get-ChildItem $VotingPath -Filter *.cs -ErrorAction SilentlyContinue | ForEach-Object {
    if ($_.Name -notin $Keep) {
        Remove-Item $_.FullName -Force
        Write-Host "Deleted: $($_.Name)" -ForegroundColor Red
    }
}

Write-Host "Done. Now copy patch files, then run dotnet clean/build." -ForegroundColor Green
