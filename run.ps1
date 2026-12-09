# Собирает и запускает приложение. ASCII only.
$ErrorActionPreference = "Stop"
Set-Location -Path $PSScriptRoot

$project = Join-Path $PSScriptRoot "BikeShop\BikeShop.csproj"
$exe = Join-Path $PSScriptRoot "BikeShop\bin\Release\net8.0-windows\BikeShop.exe"

if (-not (Test-Path $exe)) {
    dotnet build $project -c Release
}

& $exe
