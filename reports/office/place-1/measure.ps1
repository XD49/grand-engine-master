# PLACE-1 step 0 on this PC, one command. It changes no game file: it writes reports/office/place-1/step0_<Tag>.txt and nothing else.
#   powershell -ExecutionPolicy Bypass -File reports/office/place-1/measure.ps1 -Tag laptop
# Close the Unity editor first, and nothing heavy beside it: the times are only worth something on a quiet PC. About 5 minutes on the office PC once the project is imported.
param([string]$Tag = "laptop", [string]$Seeds = "1,2,19", [string]$Unity = "C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe")
$root = (Resolve-Path (Join-Path $PSScriptRoot "..\..\..")).Path; $project = Join-Path $root "GrandEngine"; $out = Join-Path $PSScriptRoot "step0_$Tag.txt"; $log = Join-Path ([IO.Path]::GetTempPath()) "place0_$Tag.log"
if (-not (Test-Path $Unity)) { Write-Output "Unity is not at $Unity : add -Unity with its path"; exit 2 }
$open = @(Get-Process Unity -ErrorAction SilentlyContinue).Count
if ($open -gt 0) { Write-Output "NOT STARTED: $open Unity process(es) running. Close Unity and start this again."; exit 3 }
if (Test-Path $out) { Write-Output "NOT STARTED: $out is there already. Give another -Tag."; exit 4 }
$n = 0; $load = 0; 1..8 | ForEach-Object { $n += (Get-CimInstance Win32_Processor | Measure-Object LoadPercentage -Average).Average; Start-Sleep 1 }; $load = [math]::Round($n / 8) # not Get-Counter: it fails on some PCs
Write-Output "started $(Get-Date -Format HH:mm:ss); the processor was $load % busy before"
$p = Start-Process -FilePath $Unity -PassThru -ArgumentList "-batchmode", "-nographics", "-projectPath", "`"$project`"", "-logFile", "`"$log`"", "-executeMethod", "GE.Survival.Place.EditorTools.PlaceMeasure.RunAndQuit", "-plTag=$Tag", "-plSeeds=$Seeds"
$null = $p.Handle; $p.WaitForExit()
Write-Output "ended $(Get-Date -Format HH:mm:ss), exit $($p.ExitCode), refused sheets $(@(Select-String -Path $log -Pattern 'SHEET REFUSED').Count); Unity's log: $log"
if (Test-Path $out) { Add-Content -Path $out -Encoding utf8 -Value "the processor was $load % busy before the start"; Get-Content $out } else { Write-Output "NO NUMBERS WRITTEN: look for 'error CS' or 'STOPPED' in the log"; exit 5 }
exit $p.ExitCode
