$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Write-Host "RhymeContest routing ambiguity fix v2: $root"

$pages = Join-Path $root "RhymeContest.Blazor.Server\Pages"
$indexPage = Join-Path $pages "Index.cshtml"
$indexDisabled = Join-Path $pages "Index.cshtml.disabled"
$hostPage = Join-Path $pages "_Host.cshtml"

if (Test-Path $indexPage) {
    if (Test-Path $indexDisabled) {
        Remove-Item $indexPage -Force
        Write-Host "  - removed duplicate Pages\Index.cshtml because disabled copy already exists"
    }
    else {
        Rename-Item $indexPage "Index.cshtml.disabled"
        Write-Host "  - disabled Pages\Index.cshtml -> Pages\Index.cshtml.disabled"
    }
}
else {
    Write-Host "  = Pages\Index.cshtml already disabled or missing"
}

if (-not (Test-Path $hostPage)) {
    throw "_Host.cshtml not found: $hostPage"
}

$content = Get-Content $hostPage -Raw

# Ensure _Host has one root page directive only.
$content = [regex]::Replace($content, '(?m)^@page\s+"/Index"\s*\r?\n', '')
$content = [regex]::Replace($content, '(?m)^@page\s+"/_Host"\s*\r?\n', '')
$content = [regex]::Replace($content, '(?m)^@page\s+"/"\s*\r?\n', '')
$content = '@page "/"' + "`r`n" + $content.TrimStart()
Set-Content $hostPage $content -Encoding UTF8
Write-Host "  - normalized Pages\_Host.cshtml route to @page \"/\""

$startup = Join-Path $root "RhymeContest.Blazor.Server\Startup.cs"
if (Test-Path $startup) {
    $s = Get-Content $startup -Raw
    # Avoid mapping Razor Pages directly if it still creates conflicts; keep fallback to _Host.
    # In most XAF Blazor projects Razor Pages are needed for _Host, so we do NOT remove MapFallbackToPage.
    $s = $s -replace 'endpoints\.MapFallbackToPage\("/_Host"\);\s*endpoints\.MapFallbackToPage\("/_Host"\);', 'endpoints.MapFallbackToPage("/_Host");'
    Set-Content $startup $s -Encoding UTF8
    Write-Host "  - checked Startup.cs fallback duplication"
}

Write-Host "Done. Now run: dotnet build"
