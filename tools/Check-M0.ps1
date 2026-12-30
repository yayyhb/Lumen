param(
    [switch]$RequireUnity,
    [string]$EditorPath,
    [switch]$IncludeIOS,
    [switch]$IncludeAndroid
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
    $pipeline = 'Assets/Settings/PC_RPAsset.asset'
    $renderer = 'Assets/Settings/PC_Renderer.asset'
    foreach ($file in $versionFile,'Packages/manifest.json','Packages/packages-lock.json',$pipeline,$renderer,'ProjectSettings/QualitySettings.asset') {
        if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing $file" }
    }
    $manifest = (Get-Content Packages/manifest.json -Raw | ConvertFrom-Json).dependencies
    $lock = (Get-Content Packages/packages-lock.json -Raw | ConvertFrom-Json).dependencies
    foreach ($package in 'com.unity.render-pipelines.universal','com.unity.inputsystem') {
        $locked = $lock.$package.version
        if (!$locked -or $locked -ne $manifest.$package) { throw "Check $package manifest and lock versions" }
        Write-Output "PASS $package $locked"
    }

    function Get-LumenAssetGuid([string]$Path) {
        if ((Get-Content "$Path.meta" -Raw) -notmatch '(?m)^guid: ([0-9a-f]{32})\s*$') { throw "Missing GUID for $Path" }
        return $Matches[1]
    }
    $quality = Get-Content ProjectSettings/QualitySettings.asset -Raw
    if ($quality -notmatch '(?m)^    Standalone: (\d+)\s*$') { throw 'Standalone quality missing' }
    $index = [int]$Matches[1]
    $profiles = $quality -split '(?m)^  - serializedVersion:'
    $pc = $profiles[$index + 1]
    $pipelineGuid = Get-LumenAssetGuid $pipeline
    if ($pc -notmatch '(?m)^    name: PC\s*$' -or $pc -notmatch "customRenderPipeline: .*guid: $pipelineGuid,") {
        throw 'Standalone must select the PC quality profile and pipeline'
    }
    $asset = Get-Content $pipeline -Raw
    $rendererGuid = Get-LumenAssetGuid $renderer
    if ($asset -notmatch "(?m)^  m_RendererDataList:\r?\n  - .*guid: $rendererGuid," -or
        $asset -notmatch '(?m)^  m_DefaultRendererIndex: 0\s*$') { throw 'Review PC default renderer' }
    Write-Output 'PASS Standalone PC quality, URP asset and default renderer'
    if (!$RequireUnity -and !$IncludeIOS -and !$IncludeAndroid) {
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
        $windows = Join-Path $player 'WindowsStandaloneSupport'
        $x64 = 'Variations\win64_player_nondevelopment_mono'
        foreach ($file in 'UnityEditor.WindowsStandalone.Extensions.dll',"$x64\WindowsPlayer.exe","$x64\UnityPlayer.dll") {
            if (!(Test-Path -LiteralPath (Join-Path $windows $file) -PathType Leaf)) { $missing += "WindowsStandaloneSupport\$file" }
        }
        if ($IncludeAndroid) {
            $android = Join-Path $player 'AndroidPlayer'
            foreach ($file in 'UnityEditor.Android.Extensions.dll','SDK\platform-tools\adb.exe','NDK\source.properties','OpenJDK\bin\javac.exe') {
                if (!(Test-Path -LiteralPath (Join-Path $android $file) -PathType Leaf)) { $missing += "AndroidPlayer\$file" }
            }
            if (!(Test-Path Assets/Settings/Mobile_RPAsset.asset -PathType Leaf)) { $missing += 'Mobile_RPAsset.asset' }
        }
        if ($IncludeIOS -and !(Test-Path (Join-Path $player 'iOSSupport') -PathType Container)) {
            $missing += 'iOSSupport'
        }
    }
    if ($missing.Count) { throw "Missing: $($missing -join ', ')" }
    Write-Output "PASS Windows x64 Mono player files at $windows"
    if ($IncludeAndroid) { Write-Output "PASS Android module file checks at $android" }
    if ($IncludeIOS) { Write-Output 'PASS iOS module directory check' }
} finally { Pop-Location }
