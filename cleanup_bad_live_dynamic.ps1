# Запускать из корня решения:
# powershell -ExecutionPolicy Bypass -File .\cleanup_bad_live_dynamic.ps1

$LivePath = ".\RhymeContest.Module\Services\Live"

Write-Host "Checking dynamic leftovers in Live services..." -ForegroundColor Yellow

Select-String -Path "$LivePath\*.cs" -Pattern "dynamic|GetObjectByKey<dynamic>|\.Votes\?|\.Sum\(" -ErrorAction SilentlyContinue

Write-Host ""
Write-Host "After copying fixed files run:" -ForegroundColor Cyan
Write-Host "dotnet clean"
Write-Host "dotnet build"
