param(
    [string]$EnvFile = '.env.local'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$envPath = Join-Path $root $EnvFile
if (-not (Test-Path $envPath)) { throw "Missing local environment file: $envPath" }

$connection = $null
foreach ($raw in Get-Content -LiteralPath $envPath) {
    $line = $raw.Trim()
    if (-not $line -or $line.StartsWith('#')) { continue }
    $index = $line.IndexOf('=')
    if ($index -lt 1) { continue }
    if ($line.Substring(0, $index).Trim() -eq 'ConnectionStrings__DefaultConnection') {
        $connection = $line.Substring($index + 1).Trim()
        break
    }
}
if (-not $connection) { throw 'ConnectionStrings__DefaultConnection is missing from the local env file.' }

# SQL Server is published on a dedicated host port; the API container uses the db hostname.
$connection = $connection -replace 'Server=db,1433', 'Server=localhost,14333'

$project = Join-Path $root 'backend/ECommerceApp.Infrastructure/ECommerceApp.Infrastructure.csproj'
$startup = Join-Path $root 'backend/ECommerceApp.API/ECommerceApp.API.csproj'

& dotnet ef database update --project $project --startup-project $startup --connection $connection
if ($LASTEXITCODE -ne 0) { throw "dotnet ef database update failed with exit code $LASTEXITCODE" }

Write-Host 'Local database migrations applied.'
