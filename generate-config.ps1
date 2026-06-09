# Erzeugt Generated/AppConfig.cs aus der .env (Fallback: .env.example).
# Hält die Produktions-URL aus dem versionierten Code heraus.
$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$envFile = Join-Path $root ".env"
if (-not (Test-Path $envFile)) {
    Write-Host "Hinweis: keine .env gefunden, verwende .env.example (Platzhalter-URL)."
    $envFile = Join-Path $root ".env.example"
}

$prodUrl = "https://dashboard.example.com"
foreach ($line in Get-Content $envFile) {
    if ($line -match '^\s*PRODUCTION_BASE_URL\s*=\s*(.+?)\s*$') {
        $prodUrl = $Matches[1].Trim()
    }
}

$genDir = Join-Path $root "Generated"
if (-not (Test-Path $genDir)) { New-Item -ItemType Directory -Path $genDir | Out-Null }

$content = @"
// Automatisch von generate-config.ps1 aus .env erzeugt. Nicht versionieren, nicht bearbeiten.
namespace DashboardFlowWin;

internal static class AppConfig
{
    public const string ProductionBaseUrl = "$prodUrl";
}
"@

$target = Join-Path $genDir "AppConfig.cs"
Set-Content -Path $target -Value $content -Encoding UTF8
Write-Host "AppConfig.cs erzeugt (ProductionBaseUrl gesetzt)."
