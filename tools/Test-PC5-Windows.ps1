[CmdletBinding()]
param([ValidateRange(2,4)][int]$Players=2, [switch]$RestartHost, [switch]$NileBuild)

$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$player=if ($NileBuild) { 'Builds\Windows-M6-Koop\LUMEN.exe' } else { 'Builds\Windows-PC5\LUMEN.exe' }
$exe=(Resolve-Path -LiteralPath (Join-Path $root $player)).Path
$id=[Guid]::NewGuid().ToString('N')
$folder=Join-Path $root "Logs\PC5-$id"
[void](New-Item -ItemType Directory -Path $folder)
Write-Output "PC5 player logs: $folder"

function Start-AllianceTestPlayer([int]$Seat,[string]$LogName) {
    $log=Join-Path $folder $LogName
    $arguments=@('-batchmode','-force-d3d11','-screen-fullscreen','0','-screen-width','640','-screen-height','360',
        '-logFile',('"{0}"' -f $log),'-lumenPc5Check',$id,$Seat,$Players)
    Start-Process -FilePath $exe -WindowStyle Hidden -ArgumentList $arguments -PassThru
}

$processes=@()
$restarted=$false
$checkpoint=Join-Path $folder 'checkpoint'
try {
    if ($RestartHost) { [void](New-Item -ItemType File -Path (Join-Path $folder 'interrupt')) }
    for ($i=0; $i -lt $Players; $i++) {
        $name=if ($RestartHost -and $i -eq 0) { 'original-host.log' } else { "seat$i.log" }
        $processes+=Start-AllianceTestPlayer $i $name
    }
    $limit=[DateTime]::UtcNow.AddSeconds(240)
    while ($true) {
        if ($RestartHost -and !$restarted -and [System.IO.File]::Exists($checkpoint)) {
            # Only the host created above for this test session may be interrupted.
            $original=$processes[0]
            if ($original.HasExited) { throw 'Test host exited before interruption' }
            $original.Kill()
            $original.WaitForExit()
            $processes[0]=Start-AllianceTestPlayer 0 'seat0.log'
            Write-Output "PC5 interrupted test host $($original.Id), replacement $($processes[0].Id)"
            $original.Dispose()
            $restarted=$true
        }
        $running=0
        foreach ($p in $processes) {
            if (!$p.HasExited) { $running++ }
            elseif ($p.ExitCode -ne 0) { throw "Player $($p.Id) exited with code $($p.ExitCode). Check $folder" }
        }
        if (!$running) { break }
        if ([DateTime]::UtcNow -gt $limit) { throw "Player test timeout. Check $folder" }
        Start-Sleep -Milliseconds 100
    }
    if ($RestartHost -and (!$restarted -or
        !(Select-String -LiteralPath (Join-Path $folder 'seat0.log') -Pattern '^PC5 PLAYER recovered after host termination' -Quiet) -or
        !(Select-String -LiteralPath (Join-Path $folder 'seat1.log') -Pattern '^PC5 PLAYER recovered in-flight shipment once' -Quiet))) {
        throw "Host recovery not verified. Check $folder"
    }
    for ($i=0; $i -lt $Players; $i++) {
        $log=Join-Path $folder "seat$i.log"
        if (!(Select-String -LiteralPath $log -Pattern "^PC5 PLAYER PASS seat=$i " -Quiet) -or
            (Select-String -LiteralPath $log -Pattern 'PC5 PLAYER FAIL|Exception:|Assertion failed|PC5 save:' -Quiet)) {
            throw "Player test failed. Check $log"
        }
        Select-String -LiteralPath $log -Pattern '^PC5 PLAYER' | ForEach-Object { $_.Line }
    }
    Write-Output "PC5 PASS $Players Windows players on loopback"
}
finally {
    foreach ($p in $processes) {
        if (!$p.HasExited) { $p.Kill(); $p.WaitForExit() }
        $p.Dispose()
    }
    # Remove only invitations for this unique, closed test session.
    for ($i=1; $i -lt $Players; $i++) {
        foreach ($file in "first$i","first$i.tmp","resume$i","resume$i.tmp") {
            [System.IO.File]::Delete((Join-Path $folder $file))
        }
    }
}
