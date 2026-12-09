<#
.SYNOPSIS
    Builds an unsigned MSIX of a widget family member (Task Timer Widget) for the sandbox UI tests (MEW-5).

.DESCRIPTION
    The member's manifest gets the "unsigned package" publisher for this build only (restored afterwards), so the
    package installs in Windows Sandbox with Add-AppxPackage -AllowUnsigned. The package is self-contained (.NET and
    Windows App SDK inside) because the sandbox has no network to install frameworks.

.PARAMETER MemberRepository
    The member's repository; defaults to TaskTimerWidget next to this repository.

.PARAMETER OutputDirectory
    Where the package folder is written; defaults to tmp\member-msix.

.PARAMETER StoreCopy
    Builds the member as the Store builds it (its Store identity, Windows App SDK from the Store, not self-contained)
    and signs it with the local test certificate, to try the exact Store package on this PC before submitting. Use
    with -Version so that the Store's own release replaces it later.

.PARAMETER Version
    Overrides the package version for this build only.

.PARAMETER LocalSigned
    Builds a copy to try on this PC instead of the sandbox package: Windows here does not install an unsigned package
    that the hub opens through a protocol. The copy is named MelihCelenk.TaskTimerWidget.Dev (so it installs next to
    the Store app and never replaces it), carries the Store publisher and is signed with the local test certificate
    that scripts/sign-local-test.ps1 creates and that must be trusted on this PC.

.EXAMPLE
    pwsh scripts/build-member-msix.ps1
    pwsh scripts/build-member-msix.ps1 -MemberRepository ..\TaskTimerWidget
    pwsh scripts/build-member-msix.ps1 -LocalSigned
#>
[CmdletBinding()]
param(
    [string] $MemberRepository = "",
    [string] $OutputDirectory = "",
    [switch] $LocalSigned,
    [switch] $StoreCopy,
    [string] $Version = ""
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
if (-not $MemberRepository) { $MemberRepository = Join-Path (Split-Path -Parent $repoRoot) "TaskTimerWidget" }
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $repoRoot "tmp\member-msix" }
$OutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory, (Get-Location).Path)
$project = Join-Path $MemberRepository "src\TaskTimerWidget\TaskTimerWidget.csproj"
if (-not (Test-Path $project)) { throw "Family member project not found: $project" }

# The same unsigned-package publisher as this app's development manifest.
$unsignedPublisher = "CN=TaskTimerWidget, OID.2.25.311729368913984317654407730594956997722=1"

Remove-Item -Recurse -Force $OutputDirectory -ErrorAction SilentlyContinue
$env:DOTNET_CLI_UI_LANGUAGE = "en"
$manifestPath = Join-Path (Split-Path -Parent $project) "Package.appxmanifest"
# Kept as bytes so the restore keeps the file exactly as it was (byte order mark included).
$originalManifest = [System.IO.File]::ReadAllBytes($manifestPath)
try {
    [xml] $manifest = [System.IO.File]::ReadAllText($manifestPath)
    if ($Version) {
        $manifest.Package.Identity.Version = $Version
    }

    if ($StoreCopy) {
        # The manifest already carries the Store identity; it is kept as it is.
        $identity = Get-Content (Join-Path $repoRoot "src\MyEverythingWidget.App\StoreIdentity.json") -Raw | ConvertFrom-Json
    }
    elseif ($LocalSigned) {
        $identity = Get-Content (Join-Path $repoRoot "src\MyEverythingWidget.App\StoreIdentity.json") -Raw | ConvertFrom-Json
        $manifest.Package.Identity.Name = $manifest.Package.Identity.Name + ".Dev"
        $manifest.Package.Identity.Publisher = $identity.publisher
        $manifest.Package.Properties.DisplayName = $manifest.Package.Properties.DisplayName + " (dev)"
    }
    else {
        $manifest.Package.Identity.Publisher = $unsignedPublisher
    }
    $manifest.Save($manifestPath)

    $selfContained = if ($StoreCopy) { "false" } else { "true" }
    dotnet publish $project `
        -c Release -r win-x64 -p:Platform=x64 `
        -p:SelfContained=$selfContained `
        -p:WindowsAppSDKSelfContained=$selfContained `
        -p:GenerateAppxPackageOnBuild=true `
        -p:AppxBundle=Never `
        -p:AppxPackageSigningEnabled=false `
        -p:AppxSymbolPackageEnabled=false `
        -p:AppxPackageDir="$OutputDirectory\" `
        --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { throw "Member MSIX publish failed with exit code $LASTEXITCODE" }
}
finally {
    [System.IO.File]::WriteAllBytes($manifestPath, $originalManifest)
}

$package = Get-ChildItem -Path $OutputDirectory -Recurse -Filter "*.msix" | Select-Object -First 1
if (-not $package) { throw "No .msix produced under $OutputDirectory" }
if ($LocalSigned -or $StoreCopy) {
    $signTool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\signtool.exe" -ErrorAction SilentlyContinue |
        Sort-Object FullName | Select-Object -Last 1 -ExpandProperty FullName
    if (-not $signTool) { throw "signtool.exe not found; install the Windows SDK." }
    $certificate = Get-ChildItem Cert:\CurrentUser\My | Where-Object { $_.Subject -eq $identity.publisher -and $_.HasPrivateKey } |
        Select-Object -First 1
    if (-not $certificate) { throw "Local test certificate not found; run scripts/sign-local-test.ps1 first." }
    & $signTool sign /fd SHA256 /sha1 $certificate.Thumbprint $package.FullName | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "signtool failed with exit code $LASTEXITCODE" }
}

Write-Host "==> Member package: $($package.FullName)"
$package.FullName
