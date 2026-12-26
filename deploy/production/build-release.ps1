# Build publish artifacts for fmo.fnrc.gov.ae (Windows)
# Publishes: MiningObservatory.API + MiningObservatory.Web (Razor/Blazor)
# Run from repository root: .\deploy\production\build-release.ps1

$ErrorActionPreference = "Stop"

$Root = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$BackRoot = Join-Path $Root "MiningObservatoryBack-main\MiningObservatoryBack-main"
$ApiProject = Join-Path $BackRoot "MiningObservatory.API\MiningObservatory.API.csproj"
$WebProject = Join-Path $BackRoot "MiningObservatory.Web\MiningObservatory.Web.csproj"
$OutDir = Join-Path $PSScriptRoot "artifacts"

Write-Host "==> Cleaning output folder"
if (Test-Path $OutDir) { Remove-Item -Recurse -Force $OutDir }
New-Item -ItemType Directory -Force -Path (Join-Path $OutDir "api"), (Join-Path $OutDir "web") | Out-Null

Write-Host "==> Publishing API (Release)"
dotnet publish $ApiProject -c Release -o (Join-Path $OutDir "api") /p:EnvironmentName=Production

Write-Host "==> Publishing Web - Razor/Blazor (Release)"
dotnet publish $WebProject -c Release -o (Join-Path $OutDir "web") /p:EnvironmentName=Production

Write-Host ""
Write-Host "Done. Artifacts:"
Write-Host "  API:  $(Join-Path $OutDir 'api')"
Write-Host "  Web:  $(Join-Path $OutDir 'web')"
