# Запускать из корня решения:
# powershell -ExecutionPolicy Bypass -File .\cleanup_voting_to_v35.ps1

$VotingPath = ".\RhymeContest.Module\Services\Voting"

if (!(Test-Path $VotingPath)) {
    New-Item -Path $VotingPath -ItemType Directory | Out-Null
}

$Keep = @(
    "VoteCommand.cs",
    "VoteResult.cs",
    "AntiCollusionDecision.cs",
    "AntiCollusionServiceXaf.cs",
    "FraudDetector.cs",
    "ReputationServiceXaf.cs",
    "LiveRedditLeaderboardCache.cs",
    "VoteServiceV3_4_Xaf.cs",
    "VoteServiceV3_5_Xaf.cs"
)

Write-Host "Cleaning old voting files..." -ForegroundColor Yellow

Get-ChildItem $VotingPath -Filter *.cs -ErrorAction SilentlyContinue | ForEach-Object {
    if ($_.Name -notin $Keep) {
        Remove-Item $_.FullName -Force
        Write-Host "Deleted: $($_.Name)" -ForegroundColor Red
    }
}

Write-Host "Done." -ForegroundColor Green
