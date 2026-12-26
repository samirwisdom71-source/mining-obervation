<#
.SYNOPSIS
  Configure IIS for Mining Observatory on Windows Server.

.DESCRIPTION
  Creates two IIS sites:
    - MiningObservatory-API  → http://127.0.0.1:5000  (internal)
    - MiningObservatory-Web  → https://fmo.fnrc.gov.ae (public)

  Run as Administrator on the Windows Server after copying publish artifacts.

.PARAMETER ApiPath
  Physical path to published MiningObservatory.API (default: C:\inetpub\mining-observatory\api)

.PARAMETER WebPath
  Physical path to published MiningObservatory.Web (default: C:\inetpub\mining-observatory\web)

.PARAMETER HostName
  Public hostname (default: fmo.fnrc.gov.ae)

.PARAMETER HttpsPort
  HTTPS port for the public site (default: 443)

.PARAMETER CertificateThumbprint
  SSL certificate thumbprint for HTTPS binding. If omitted, only HTTP:80 is configured.

.EXAMPLE
  .\setup-iis.ps1 -CertificateThumbprint "ABC123..."
#>

[CmdletBinding()]
param(
    [string]$ApiPath = "C:\inetpub\mining-observatory\api",
    [string]$WebPath = "C:\inetpub\mining-observatory\web",
    [string]$HostName = "fmo.fnrc.gov.ae",
    [int]$HttpsPort = 443,
    [string]$CertificateThumbprint = "",
    [string]$ApiSiteName = "MiningObservatory-API",
    [string]$WebSiteName = "MiningObservatory-Web",
    [string]$ApiPoolName = "MiningObservatoryApiPool",
    [string]$WebPoolName = "MiningObservatoryWebPool",
    [string]$ApiInternalUrl = "http://127.0.0.1:5000"
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

function Assert-Admin {
    $principal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
    if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw "Run this script as Administrator."
    }
}

function Ensure-Module {
    if (-not (Get-Module -ListAvailable -Name WebAdministration)) {
        throw "IIS WebAdministration module not found. Install IIS with Management Tools."
    }
    Import-Module WebAdministration
}

function Ensure-PathExists([string]$Path, [string]$Label) {
    if (-not (Test-Path $Path)) {
        throw "$Label not found: $Path`nCopy publish artifacts first (see build-release.ps1)."
    }
}

function New-AppPoolIfMissing([string]$Name) {
    if (-not (Test-Path "IIS:\AppPools\$Name")) {
        Write-Host "Creating App Pool: $Name"
        New-WebAppPool -Name $Name | Out-Null
    }
    Set-ItemProperty "IIS:\AppPools\$Name" -Name managedRuntimeVersion -Value ""
    Set-ItemProperty "IIS:\AppPools\$Name" -Name startMode -Value "AlwaysRunning"
}

function Remove-SiteIfExists([string]$Name) {
    if (Test-Path "IIS:\Sites\$Name") {
        Write-Host "Removing existing site: $Name"
        Remove-Website -Name $Name
    }
}

function Grant-AppPoolAccess([string]$Path, [string]$PoolName) {
    $identity = "IIS AppPool\$PoolName"
    Write-Host "Granting Modify to $identity on $Path"
    icacls $Path /grant "${identity}:(OI)(CI)M" /T | Out-Null
}

function Enable-ArrProxy {
    Write-Host "Enabling ARR reverse proxy (server level)"
    try {
        Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST" -Filter "system.webServer/proxy" -Name "enabled" -Value $true
    }
    catch {
        Write-Warning @"
Application Request Routing (ARR) may not be installed.
Install from: https://www.iis.net/downloads/microsoft/application-request-routing
Also install URL Rewrite: https://www.iis.net/downloads/microsoft/url-rewrite
Without ARR, API proxy rules on the Web site will not work.
"@
    }
}

Assert-Admin
Ensure-Module

Ensure-PathExists $ApiPath "API publish folder"
Ensure-PathExists $WebPath "Web publish folder"

# Upload folders + logs
foreach ($sub in @("wwwroot\uploads", "logs")) {
    foreach ($root in @($ApiPath, $WebPath)) {
        $dir = Join-Path $root $sub
        if (-not (Test-Path $dir)) {
            New-Item -ItemType Directory -Path $dir -Force | Out-Null
        }
    }
}

# web.config templates
Copy-Item (Join-Path $ScriptDir "api.web.config") (Join-Path $ApiPath "web.config") -Force
Copy-Item (Join-Path $ScriptDir "web.web.config") (Join-Path $WebPath "web.config") -Force

# appsettings.Production.json — copy example if missing
$apiSettings = Join-Path $ApiPath "appsettings.Production.json"
if (-not (Test-Path $apiSettings)) {
    Copy-Item (Join-Path $ScriptDir "api.appsettings.Production.json.example") $apiSettings
    Write-Warning "Created $apiSettings — edit secrets before going live."
}

$webSettings = Join-Path $WebPath "appsettings.Production.json"
if (-not (Test-Path $webSettings)) {
    Copy-Item (Join-Path $ScriptDir "web.appsettings.Production.json.example") $webSettings
    Write-Warning "Created $webSettings — edit secrets before going live."
}

Enable-ArrProxy

# App pools
New-AppPoolIfMissing $ApiPoolName
New-AppPoolIfMissing $WebPoolName

# API site (internal)
Remove-SiteIfExists $ApiSiteName
Write-Host "Creating API site: $ApiSiteName → $ApiInternalUrl"
New-Website -Name $ApiSiteName `
    -PhysicalPath $ApiPath `
    -ApplicationPool $ApiPoolName `
    -Port 5000 `
    -HostHeader "127.0.0.1" | Out-Null

# Web site (public)
Remove-SiteIfExists $WebSiteName
Write-Host "Creating Web site: $WebSiteName → $HostName"

if ($CertificateThumbprint) {
    New-WebSite -Name $WebSiteName `
        -PhysicalPath $WebPath `
        -ApplicationPool $WebPoolName `
        -Port $HttpsPort `
        -HostHeader $HostName `
        -Ssl | Out-Null

    Push-Location "IIS:\SslBindings"
    try {
        if (-not (Test-Path "0.0.0.0!$HttpsPort!$HostName")) {
            New-Item "0.0.0.0!$HttpsPort!$HostName" -Value $CertificateThumbprint | Out-Null
        }
    }
    finally {
        Pop-Location
    }

    # HTTP → HTTPS redirect
    Write-Host "Add HTTP:80 binding manually or via URL Rewrite if needed."
}
else {
    Write-Warning "No certificate thumbprint — creating HTTP site on port 80 only."
    New-Website -Name $WebSiteName `
        -PhysicalPath $WebPath `
        -ApplicationPool $WebPoolName `
        -Port 80 `
        -HostHeader $HostName | Out-Null
}

Grant-AppPoolAccess $ApiPath $ApiPoolName
Grant-AppPoolAccess $WebPath $WebPoolName

# Enable WebSocket protocol feature for the Web site
Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$WebSiteName" `
    -Filter "system.webServer/webSocket" -Name "enabled" -Value $true

# Start sites
Start-Website -Name $ApiSiteName
Start-Website -Name $WebSiteName

Write-Host ""
Write-Host "IIS setup complete."
Write-Host "  API (internal): $ApiInternalUrl"
Write-Host "  Web (public):   https://$HostName/"
Write-Host "  Swagger:        https://$HostName/swagger/index.html"
Write-Host ""
Write-Host "Next steps:"
Write-Host "  1. Edit appsettings.Production.json in both api and web folders"
Write-Host "  2. Ensure SQL Server database MiningObservatoryV1 exists"
Write-Host "  3. Install .NET 9 Hosting Bundle if not already installed"
Write-Host "  4. Test: Invoke-WebRequest https://$HostName/health/ready"
