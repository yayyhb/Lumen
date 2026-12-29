param(
    [switch]$RequireUnity,
    [string]$EditorPath,
    [switch]$IncludeIOS
)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $root = git rev-parse --show-toplevel
    if ($LASTEXITCODE -ne 0 -or (Resolve-Path $root).Path -ne $PWD.Path) { throw 'Wrong Git root' }
    $readme = Get-Content README.md -Raw -Encoding UTF8
    $links = [regex]::Matches($readme, '\]\((?!https?://)([^)#]+)')
    $files = @('AGENTS.md','START_HIER.md','LUMEN_Codex_Master_Prompt.md','LUMEN_Game_Design_Document.md','LUMEN_Technik_und_Entwicklungsplan.md')
    foreach ($link in $links) { $files += $link.Groups[1].Value }
    foreach ($file in $files) {
        if (!(Test-Path -LiteralPath $file -PathType Leaf) -or !(Get-Item $file).Length) { throw "Missing or empty $file" }
    }
    foreach ($file in 'Library/a','Builds/a.apk','Temp/a','.env','key.jks','Logs/a') {
        git check-ignore -q --no-index -- $file
        if ($LASTEXITCODE -ne 0) { throw "Ignore rule missing for $file" }
    }
    foreach ($file in 'Assets/a.cs.meta','Assets/a.cs','Packages/manifest.json','Packages/packages-lock.json','ProjectSettings/ProjectVersion.txt') {
        git check-ignore -q --no-index -- $file
        if ($LASTEXITCODE -ne 1) { throw "Check tracking for $file" }
    }
    Write-Output "PASS Git root, documents, $($links.Count) README links, 11 Git rules"
    $versionFile = 'ProjectSettings/ProjectVersion.txt'
    foreach ($file in $versionFile,'Packages/manifest.json','Packages/packages-lock.json','Assets/Settings/Mobile_RPAsset.asset','ProjectSettings/QualitySettings.asset') {
        if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing $file" }
    }
    $package = 'com.unity.render-pipelines.universal'
    $requested = (Get-Content Packages/manifest.json -Raw | ConvertFrom-Json).dependencies.$package
    $locked = (Get-Content Packages/packages-lock.json -Raw | ConvertFrom-Json).dependencies.$package.version
    if (!$locked -or $locked -ne $requested) { throw 'Check URP manifest and lock versions' }
    Write-Output "PASS project files and URP $locked"
    if (!$RequireUnity -and !$IncludeIOS) {
        Write-Output 'Local editor and build modules not checked'
        exit 0
    }
    $missing = @()
    if ((Get-Content $versionFile -Raw) -notmatch '(?m)^m_EditorVersion: (6000\.7\.\d+f\d+)\s*$') { throw 'Review Unity project version' }
    $version = $Matches[1]
    if (!$EditorPath) {
        $EditorPath = "$env:ProgramFiles\Unity\Hub\Editor\$version\Editor\Unity.exe"
    }
    if (!$EditorPath -or !(Test-Path -LiteralPath $EditorPath -PathType Leaf)) { $missing += "Unity.exe ($version)" }
    else {
        $actual = ((Get-Item -LiteralPath $EditorPath).VersionInfo.ProductVersion -split '_')[0]
        if ($actual -notlike $version) { throw "Editor $actual does not match $version" }
        Write-Output "Editor $actual at $EditorPath"
        $player = Join-Path (Split-Path $EditorPath) 'Data\PlaybackEngines'
        $android = Join-Path $player 'AndroidPlayer'
        foreach ($file in 'UnityEditor.Android.Extensions.dll','SDK\platform-tools\adb.exe','NDK\source.properties','OpenJDK\bin\javac.exe') {
            if (!(Test-Path -LiteralPath (Join-Path $android $file) -PathType Leaf)) { $missing += "AndroidPlayer\$file" }
        }
        if ($IncludeIOS -and !(Test-Path (Join-Path $player 'iOSSupport') -PathType Container)) {
            $missing += 'iOSSupport'
        }
    }
    if ($missing.Count) { throw "Missing: $($missing -join ', ')" }
    Write-Output "PASS Android module file checks at $android"
    if ($IncludeIOS) { Write-Output 'PASS iOS module directory check' }
} finally { Pop-Location }
