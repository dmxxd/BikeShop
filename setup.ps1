# Создаёт базу данных и собирает проект. ASCII only.
$ErrorActionPreference = "Stop"
Set-Location -Path $PSScriptRoot

$sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
if (-not $sqlcmd) {
    $candidate = "C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\180\Tools\Binn\SQLCMD.EXE"
    if (Test-Path $candidate) { $sqlcmd = $candidate }
    else { $sqlcmd = "sqlcmd" }
}

if ($sqlcmd -is [string]) { $cmd = $sqlcmd } else { $cmd = $sqlcmd.Source }
& $cmd -S ".\SQLEXPRESS" -E -C -f 65001 -i (Join-Path $PSScriptRoot "database.sql")

$project = Join-Path $PSScriptRoot "BikeShop\BikeShop.csproj"
dotnet build $project -c Release

Write-Host "Done. Now run run.ps1"
