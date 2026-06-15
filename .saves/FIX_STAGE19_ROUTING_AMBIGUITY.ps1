param(
    [string]$Root = (Get-Location).Path
)

Write-Host "RhymeContest routing ambiguity fix:" $Root

$pages = Join-Path $Root "RhymeContest.Blazor.Server\Pages"
$host = Join-Path $pages "_Host.cshtml"
$index = Join-Path $pages "Index.cshtml"
$indexDisabled = Join-Path $pages "Index.cshtml.disabled"

if (-not (Test-Path $pages)) {
    throw "Pages folder not found: $pages"
}

# 1) Disable legacy Index.cshtml because it conflicts with _Host/fallback on '/'.
if (Test-Path $index) {
    if (Test-Path $indexDisabled) {
        Remove-Item $indexDisabled -Force
    }
    Rename-Item $index $indexDisabled
    Write-Host "  - disabled Pages\Index.cshtml -> Pages\Index.cshtml.disabled"
} else {
    Write-Host "  - Pages\Index.cshtml already disabled or missing"
}

# 2) Keep _Host as the Blazor host page, but remove root Razor Page route duplication.
#    Fallback route in Startup.cs will still serve it for '/', '/arena/1', etc.
if (Test-Path $host) {
    $text = Get-Content $host -Raw -Encoding UTF8
    $old = $text

    # Replace first @page "/" directive with @page "/_Host".
    $text = [regex]::Replace($text, '(^\s*@page\s+"/")', '@page "/_Host"', 1, [System.Text.RegularExpressions.RegexOptions]::Multiline)

    if ($text -ne $old) {
        Set-Content $host $text -Encoding UTF8
        Write-Host "  - changed Pages\_Host.cshtml route: @page \"/\" -> @page \"/_Host\""
    } else {
        Write-Host "  - Pages\_Host.cshtml route already safe or no @page \"/\" found"
    }
} else {
    throw "_Host.cshtml not found: $host"
}

Write-Host "Done. Now run: dotnet restore --no-cache; dotnet build; dotnet run --project .\RhymeContest.Blazor.Server\RhymeContest.Blazor.Server.csproj"
