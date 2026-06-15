$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
Write-Host "RhymeContest final GUID id fix: $Root" -ForegroundColor Cyan

$SnapshotFile = Join-Path $Root "RhymeContest.Module\BusinessObjects\Reveal\ContestRevealEntrySnapshot.cs"
if (-not (Test-Path $SnapshotFile)) { throw "Not found: $SnapshotFile" }
$text = Get-Content $SnapshotFile -Raw -Encoding UTF8
$text = $text -replace 'public\s+virtual\s+int\?\s+OriginalEntryId\s*\{\s*get;\s*set;\s*\}', 'public virtual Guid? OriginalEntryId { get; set; }'
$text = $text -replace 'public\s+virtual\s+int\?\s+OriginalAuthorId\s*\{\s*get;\s*set;\s*\}', 'public virtual Guid? OriginalAuthorId { get; set; }'
Set-Content $SnapshotFile $text -Encoding UTF8

Get-ChildItem $Root -Recurse -Directory -Include bin,obj | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
Write-Host "Done. Now run: dotnet restore --no-cache; dotnet build" -ForegroundColor Green
