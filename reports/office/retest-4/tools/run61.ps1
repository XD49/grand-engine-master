# OFFICE-RETEST-4: one windowed Unity start on GE-play-office (detached at the office/retest-4 commit), with the outside pictures.
# run61.ps1 <tag> <seed> <flags...>   env: CW61_MODE, CW61_FULL, CW61_FPS are passed through to Unity
param([string]$tag, [int]$seed, [Parameter(ValueFromRemainingArguments = $true)][string[]]$flags)
$u = "C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe"
$proj = '"D:\Game Dev\Grand Engine Master\GE-play-office\GrandEngine"'
$o = "D:\Game Dev\Grand Engine Master\office-runs\retest4"; New-Item -ItemType Directory -Force $o | Out-Null
$log = "$o\$tag.log"
$env:CW61_TAG = $tag
$g = Start-Process powershell -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', '"D:\Game Dev\Grand Engine Master\office-runs\grab61.ps1"', $tag) -WindowStyle Hidden -PassThru
$a = @('-projectPath', $proj, '-executeMethod', 'GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit') + $flags + @('-cwSeed', "$seed", '-logFile', "`"$log`"")
$t0 = Get-Date
$p = Start-Process $u -ArgumentList $a -PassThru
if (-not $p.WaitForExit(70 * 60 * 1000)) { Stop-Process -Id $p.Id -Force; "HUNG > 70 min, stopped my Unity" | Add-Content "$o\summary.txt" }
Start-Sleep 3; if (-not $g.HasExited) { Stop-Process -Id $g.Id -Force }
$res = (Select-String $log -Pattern 'CWPROBE RESULT' | Select -Last 1).Line
"$tag | seed $seed | $($flags -join ' ') | mode $env:CW61_MODE full $env:CW61_FULL | exit $($p.ExitCode) | $([int]((Get-Date) - $t0).TotalSeconds) s | $res" | Add-Content "$o\summary.txt"
