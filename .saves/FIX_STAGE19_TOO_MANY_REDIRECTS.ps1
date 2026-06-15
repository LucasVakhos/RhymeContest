$ErrorActionPreference = 'Stop'
$root = Get-Location
Write-Host "RhymeContest too many redirects fix: $root"

$pagesDir = Join-Path $root "RhymeContest.Blazor.Server\Pages"
$hostPage = Join-Path $pagesDir "_Host.cshtml"
$indexPage = Join-Path $pagesDir "Index.cshtml"

if (-not (Test-Path $hostPage)) {
    throw "_Host.cshtml not found: $hostPage"
}

# Disable the extra Razor Page endpoint /Index if it is still present.
if (Test-Path $indexPage) {
    $disabled = "$indexPage.disabled"
    if (-not (Test-Path $disabled)) {
        Rename-Item -Path $indexPage -NewName "Index.cshtml.disabled"
        Write-Host "  - disabled Pages\Index.cshtml"
    } else {
        Remove-Item -Path $indexPage -Force
        Write-Host "  - removed duplicate Pages\Index.cshtml"
    }
}

# Remove redirect from _Host.cshtml. In Blazor fallback routing, _Host is executed for
# /contests too, so Response.Redirect('/contests') creates an infinite redirect loop.
$content = Get-Content $hostPage -Raw
$pattern = '(?s)@\{\s*Response\.Redirect\("/contests",\s*false\);\s*return;\s*\}\s*'
if ($content -match $pattern) {
    $content = [regex]::Replace($content, $pattern, '')
    Set-Content -Path $hostPage -Value $content -Encoding UTF8
    Write-Host "  - removed redirect from Pages\_Host.cshtml"
} else {
    Write-Host "  - redirect block not found in Pages\_Host.cshtml; skipped"
}

# Make sure fallback remains once in Startup.cs.
$startup = Join-Path $root "RhymeContest.Blazor.Server\Startup.cs"
if (Test-Path $startup) {
    $s = Get-Content $startup -Raw
    $count = ([regex]::Matches($s, 'MapFallbackToPage\("/_Host"\)')).Count
    if ($count -gt 1) {
        $first = $true
        $s = [regex]::Replace($s, 'endpoints\.MapFallbackToPage\("/_Host"\);', {
            param($m)
            if ($script:first) { $script:first = $false; return $m.Value }
            return '// duplicate fallback removed by Stage19 fix'
        })
        Set-Content -Path $startup -Value $s -Encoding UTF8
        Write-Host "  - removed duplicate MapFallbackToPage entries"
    }
}

Write-Host "Done. Now run: dotnet build; then restart the app and open https://localhost:<port>/contests"
