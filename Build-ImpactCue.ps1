[CmdletBinding()]
param([string]$SptRoot)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

function Fail([string]$Message) { Write-Host "[ERROR] $Message" -ForegroundColor Red; exit 1 }
function Info([string]$Message) { Write-Host "[INFO] $Message" -ForegroundColor Cyan }
function Ok([string]$Message) { Write-Host "[OK] $Message" -ForegroundColor Green }

function Resolve-SptRoot([string]$Requested) {
    if (![string]::IsNullOrWhiteSpace($Requested)) {
        $candidate = $Requested.Trim().Trim('"').Trim("'")
        try { $candidate = (Resolve-Path -LiteralPath $candidate).ProviderPath }
        catch { Fail "SPT root not found: $candidate" }
        if (Test-Path -LiteralPath (Join-Path $candidate 'BepInEx\core\BepInEx.dll')) { return $candidate }
        Fail "Not an SPT root: $candidate"
    }

    $candidates = @(
        $PSScriptRoot,
        (Split-Path -Parent $PSScriptRoot)
    ) | Select-Object -Unique

    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path -LiteralPath (Join-Path $candidate 'BepInEx\core\BepInEx.dll'))) {
            return (Resolve-Path -LiteralPath $candidate).ProviderPath
        }
    }

    Fail 'SPT root was not detected. Extract the ImpactCue-Source folder directly into your SPT root, or run Build-ImpactCue.ps1 -SptRoot D:\SPT'
}

$SptRoot = Resolve-SptRoot $SptRoot

Write-Host 'ImpactCue-UI-MOD 1.4.8 - standalone SPT 4.1.5 build'
Info "SPT root: $SptRoot"
Info 'Runtime dependencies: BepInEx + Harmony + EFT/Unity assemblies only.'
Info 'KmyTarkovApi: NOT USED'
Info 'GamePanelHUD: NOT USED'

$sourceDir = Join-Path $PSScriptRoot 'Source'
$project = Join-Path $sourceDir 'ImpactCue-UI-MOD.csproj'
if (!(Test-Path -LiteralPath $project)) { Fail "Project missing: $project" }

$required = @(
    'BepInEx\core\BepInEx.dll',
    'BepInEx\core\0Harmony.dll',
    'EscapeFromTarkov_Data\Managed\Assembly-CSharp.dll',
    'EscapeFromTarkov_Data\Managed\UnityEngine.dll',
    'EscapeFromTarkov_Data\Managed\UnityEngine.CoreModule.dll',
    'EscapeFromTarkov_Data\Managed\UnityEngine.IMGUIModule.dll',
    'EscapeFromTarkov_Data\Managed\UnityEngine.TextRenderingModule.dll'
)
foreach ($relative in $required) {
    $full = Join-Path $SptRoot $relative
    if (!(Test-Path -LiteralPath $full)) { Fail "Required SPT file missing: $full" }
}

$forbidden = @('KmyTarkovApi', 'GamePanelHUDCore', 'GamePanelHUDHit', 'GamePanelHUDKill')
$sourceFiles = Get-ChildItem -LiteralPath $sourceDir -Recurse -File | Where-Object { $_.Extension -in @('.cs','.csproj') }
foreach ($file in $sourceFiles) {
    $text = Get-Content -LiteralPath $file.FullName -Raw
    foreach ($token in $forbidden) {
        if ($text -match [regex]::Escape($token)) {
            Fail "Forbidden dependency token '$token' found in source: $($file.FullName)"
        }
    }
}
Ok 'Standalone dependency guard passed.'

$dotnet = (Get-Command dotnet.exe -ErrorAction SilentlyContinue).Source
if (!$dotnet) {
    $candidate = Join-Path $env:ProgramFiles 'dotnet\dotnet.exe'
    if (Test-Path -LiteralPath $candidate) { $dotnet = $candidate }
}
if (!$dotnet) { Fail 'dotnet SDK not found.' }
Info "dotnet: $dotnet"

$backupRoot = Join-Path $SptRoot '_ImpactCue_Backups'
$pluginDir = Join-Path $SptRoot 'BepInEx\plugins\ImpactCue-UI-MOD'
New-Item -ItemType Directory -Path $backupRoot -Force | Out-Null
if (Test-Path -LiteralPath $pluginDir) {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $backup = Join-Path $backupRoot "ImpactCue-UI-MOD-$stamp"
    Copy-Item -LiteralPath $pluginDir -Destination $backup -Recurse -Force
    Ok "Existing ImpactCue backed up: $backup"
}

$legacyPluginDir = Join-Path $SptRoot 'BepInEx\plugins\Dizzlow-ImpactCue'
if (Test-Path -LiteralPath $legacyPluginDir) {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $legacyBackup = Join-Path $backupRoot "Dizzlow-ImpactCue-$stamp"
    Copy-Item -LiteralPath $legacyPluginDir -Destination $legacyBackup -Recurse -Force
    Remove-Item -LiteralPath $legacyPluginDir -Recurse -Force
    Ok "Legacy ImpactCue folder backed up and removed: $legacyBackup"
}

Info 'Building ImpactCue-UI-MOD against this SPT installation...' 
& $dotnet build $project -c Release --nologo "/p:SptPath=$SptRoot"
if ($LASTEXITCODE -ne 0) { Fail "Build failed with exit code $LASTEXITCODE" }

$dll = Join-Path $sourceDir 'bin\Release\netstandard2.1\ImpactCue-UI-MOD.dll'
if (!(Test-Path -LiteralPath $dll)) { Fail "Build completed but DLL was not found: $dll" }

# Install runtime plugin: DLL only. No source is copied into BepInEx.
New-Item -ItemType Directory -Path $pluginDir -Force | Out-Null
Copy-Item -LiteralPath $dll -Destination (Join-Path $pluginDir 'ImpactCue-UI-MOD.dll') -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README.md') -Destination (Join-Path $pluginDir 'README.md') -Force
Ok "Installed runtime plugin: $pluginDir"

$releaseRoot = Join-Path $SptRoot '_ImpactCue-UI-MOD-Release'
$releaseStage = Join-Path $releaseRoot 'release-stage'
$sourceStage = Join-Path $releaseRoot 'source-stage'
$releaseZip = Join-Path $releaseRoot 'ImpactCue-UI-MOD-1.4.8.zip'
$sourceZip = Join-Path $releaseRoot 'ImpactCue-UI-MOD-1.4.8-Source.zip'

New-Item -ItemType Directory -Path $releaseRoot -Force | Out-Null
Remove-Item -LiteralPath $releaseStage -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath $sourceStage -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath $releaseZip -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath $sourceZip -Force -ErrorAction SilentlyContinue

# ---------------- Release ZIP ----------------
$releasePlugin = Join-Path $releaseStage 'BepInEx\plugins\ImpactCue-UI-MOD'
New-Item -ItemType Directory -Path $releasePlugin -Force | Out-Null
Copy-Item -LiteralPath $dll -Destination (Join-Path $releasePlugin 'ImpactCue-UI-MOD.dll') -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README.md') -Destination (Join-Path $releasePlugin 'README.md') -Force

Compress-Archive -Path (Join-Path $releaseStage '*') -DestinationPath $releaseZip -Force

# ---------------- Source ZIP ----------------
$sourcePackage = Join-Path $sourceStage 'ImpactCue-UI-MOD-1.4.8-Source'
New-Item -ItemType Directory -Path $sourcePackage -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Source') -Destination (Join-Path $sourcePackage 'Source') -Recurse -Force
foreach ($doc in @('README.md','.gitignore','Build-ImpactCue.ps1','BUILD_IMPACTCUE.bat')) {
    $src = Join-Path $PSScriptRoot $doc
    if (Test-Path -LiteralPath $src) { Copy-Item -LiteralPath $src -Destination (Join-Path $sourcePackage $doc) -Force }
}
# Strip build products from source package if the source tree has already been built.
Remove-Item -LiteralPath (Join-Path $sourcePackage 'Source\bin') -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath (Join-Path $sourcePackage 'Source\obj') -Recurse -Force -ErrorAction SilentlyContinue
Compress-Archive -Path $sourcePackage -DestinationPath $sourceZip -Force

$releaseHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $releaseZip).Hash
$sourceHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $sourceZip).Hash
"$releaseHash  ImpactCue-UI-MOD-1.4.8.zip" | Set-Content -LiteralPath (Join-Path $releaseRoot 'ImpactCue-UI-MOD-1.4.8.sha256.txt') -Encoding ASCII
"$sourceHash  ImpactCue-UI-MOD-1.4.8-Source.zip" | Set-Content -LiteralPath (Join-Path $releaseRoot 'ImpactCue-UI-MOD-1.4.8-Source.sha256.txt') -Encoding ASCII

Ok 'Build and packaging complete.'
Write-Host ''
Write-Host '=== END-USER / MOD UPLOAD ZIP ===' -ForegroundColor Green
Write-Host $releaseZip
Write-Host 'Contains: BepInEx runtime DLL + README.md. NO SOURCE.'
Write-Host ''
Write-Host '=== DEVELOPER SOURCE ZIP ===' -ForegroundColor Cyan
Write-Host $sourceZip
Write-Host 'Contains: source code + project/build files + README.md. NO COMPILED DLL.'
