param([switch]$RequireUnity, [string]$EditorPath)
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
    if (!$RequireUnity) { Write-Output 'Unity checks skipped'; exit 0 }
    $missing = @()
    $versionFile = 'ProjectSettings/ProjectVersion.txt'
    foreach ($file in $versionFile,'Packages/manifest.json','Packages/packages-lock.json') {
        if (!(Test-Path $file -PathType Leaf)) { $missing += $file }
    }
    if (!(Test-Path Assets -PathType Container)) { $missing += 'Assets' }
    $version = '6000.3.*'
    if (Test-Path $versionFile) {
        if ((Get-Content $versionFile -Raw) -notmatch '(?m)^m_EditorVersion: (6000\.3\.\d+f\d+)\s*$') { throw 'Review Unity version against 6.3 LTS baseline' }
        $version = $Matches[1]
    }
    if (!$EditorPath) {
        $EditorPath = Get-ChildItem "$env:ProgramFiles\Unity\Hub\Editor\$version\Editor\Unity.exe" -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
    }
    if (!$EditorPath -or !(Test-Path -LiteralPath $EditorPath -PathType Leaf)) { $missing += "Unity.exe ($version)" }
    else {
        $player = Join-Path (Split-Path $EditorPath) 'Data\PlaybackEngines'
        foreach ($module in 'AndroidPlayer','AndroidPlayer\SDK','AndroidPlayer\NDK','AndroidPlayer\OpenJDK','iOSSupport') {
            if (!(Test-Path (Join-Path $player $module) -PathType Container)) { $missing += $module }
        }
    }
    if ($missing.Count) { throw "Missing: $($missing -join ', ')" }
    $package = 'com.unity.render-pipelines.universal'
    $requested = (Get-Content Packages/manifest.json -Raw | ConvertFrom-Json).dependencies.$package
    $locked = (Get-Content Packages/packages-lock.json -Raw | ConvertFrom-Json).dependencies.$package.version
    if (!$locked -or $locked -ne $requested) { throw 'Check URP manifest and lock versions' }
    Write-Output "PASS file checks: project $version, URP $locked, modules at $player"
} finally { Pop-Location }
