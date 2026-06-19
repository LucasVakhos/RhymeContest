# Запускать из корня решения:
# powershell -ExecutionPolicy Bypass -File .\cleanup_bad_corecleanup_files.ps1

$BadFiles = @(
    ".\RhymeContest.Module\Services\Auth\OkAuthService.cs",
    ".\RhymeContest.Module\Helpers\EncodingHelper_FIX.cs",
    ".\RhymeContest.Blazor.Server\BlazorApplication\RhymeContestBlazorApplication.cs",
    ".\RhymeContest.Blazor.Server\Modules\RhymeContestBlazorModule.cs",
    ".\RhymeContest.Win\WinApplication\RhymeContestWindowsFormsApplication.cs",
    ".\RhymeContest.Win\Modules\RhymeContestWinModule.cs"
)

foreach ($file in $BadFiles) {
    if (Test-Path $file) {
        Remove-Item $file -Force
        Write-Host "Deleted bad stub: $file" -ForegroundColor Red
    }
}

Write-Host "Bad cleanup stubs removed." -ForegroundColor Green
