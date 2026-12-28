$g='D:\Game Dev\GE-play\GrandEngine'; $p=Start-Process 'C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe' -ArgumentList '-projectPath',"`"$g`"",'-logFile',"`"$g\Logs\play_open.log`"" -PassThru
for($i=0;$i -lt 60;$i++){Start-Sleep 5; $p.Refresh(); if($p.MainWindowTitle -like 'GrandEngine - *'){break}}; Start-Sleep 10
"id $($p.Id) title $($p.MainWindowTitle); error CS $((Select-String -Path "$g\Logs\play_open.log" -Pattern 'error CS|Safe Mode').Count); in play $(Test-Path "$g\Temp\__Backupscenes")"; $null=(New-Object -ComObject WScript.Shell).AppActivate($p.Id)
