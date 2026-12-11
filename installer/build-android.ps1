<#
.SYNOPSIS
  Builds the signed Android release of Happy Cooking (arm64 + x64): an AAB for
  Google Play and an APK for direct install. -Install puts the APK on a connected
  device (approving vendor install prompts automatically) and starts the game.

.DESCRIPTION
  The signing keystore is never stored in the repo. Pass its details as
  parameters, environment variables (HC_KEYSTORE, HC_KEY_ALIAS, HC_KEY_PASS),
  or a KEY=VALUE file with those three entries via -KeyFile.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File installer/build-android.ps1 -KeyFile C:\path\happycooking.keystore.txt

  Output: artifacts/android/HappyCooking-<version>-android.aab (upload to Play Console)
          artifacts/android/HappyCooking-<version>-android.apk (sideload / GitHub release)
#>
param(
    [string]$Version = "",
    [int]$VersionCode = 0,
    [string]$KeyFile = "",
    [string]$Keystore = $env:HC_KEYSTORE,
    [string]$Alias = $env:HC_KEY_ALIAS,
    [string]$Password = $env:HC_KEY_PASS,
    [switch]$Install
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

# Defaults come from Directory.Build.props (<Version>, <AndroidVersionCode>).
[xml]$props = Get-Content (Join-Path $root "Directory.Build.props")
if (-not $Version) { $Version = ($props.Project.PropertyGroup.Version | Select-Object -First 1) }
if ($VersionCode -le 0) { $VersionCode = [int]($props.Project.PropertyGroup.AndroidVersionCode | Select-Object -First 1) }
$publish = Join-Path $root "artifacts\publish\android"
$output = Join-Path $root "artifacts\android"

if ($KeyFile) {
    foreach ($line in Get-Content $KeyFile) {
        $k, $v = $line -split "=", 2
        switch ($k.Trim()) {
            "HC_KEYSTORE" { $Keystore = $v.Trim() }
            "HC_KEY_ALIAS" { $Alias = $v.Trim() }
            "HC_KEY_PASS" { $Password = $v.Trim() }
        }
    }
}

if (-not $Keystore -or -not (Test-Path $Keystore) -or -not $Alias -or -not $Password) {
    throw "Signing keystore not configured. Create one with keytool and pass -KeyFile, or set HC_KEYSTORE/HC_KEY_ALIAS/HC_KEY_PASS."
}

Write-Host "==> Publishing Android $Version ($VersionCode)"
if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }
dotnet publish (Join-Path $root "src\HappyCooking.Android") -c Release -o $publish `
    -p:ApplicationDisplayVersion=$Version -p:ApplicationVersion=$VersionCode `
    -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=$Keystore -p:AndroidSigningKeyAlias=$Alias `
    -p:AndroidSigningKeyPass=$Password -p:AndroidSigningStorePass=$Password
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

New-Item -ItemType Directory -Force $output | Out-Null
$results = @()
foreach ($ext in "apk", "aab") {
    $file = Get-ChildItem $publish -Filter "*-Signed.$ext" | Select-Object -First 1
    if (-not $file) { throw "No signed .$ext was produced." }
    $target = Join-Path $output "HappyCooking-$Version-android.$ext"
    Copy-Item $file.FullName $target -Force
    $results += Get-Item $target
}
$results | Format-Table Name, @{ Name = "MB"; Expression = { [math]::Round($_.Length / 1MB, 1) } }

if ($Install) {
    $apkPath = Join-Path $output "HappyCooking-$Version-android.apk"
    python -I (Join-Path $PSScriptRoot "android-autoapprove.py") $apkPath
    if ($LASTEXITCODE -ne 0) { throw "Install failed." }
    $adb = Join-Path $env:LOCALAPPDATA "Android\Sdk\platform-tools\adb.exe"
    & $adb shell monkey -p com.syubadubin.happycooking -c android.intent.category.LAUNCHER 1 | Out-Null
}
