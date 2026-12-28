$g='D:\Game Dev\GE-play\GrandEngine'
if (Test-Path "$g\Temp\__Backupscenes") { 'in play: not closed'; exit }
Get-CimInstance Win32_Process -Filter "name='Unity.exe'" | ? { $_.CommandLine -like '*play_open.log*' -and $_.CommandLine -notlike '*batchMode*' } | % { $p=Get-Process -Id $_.ProcessId; $null=$p.CloseMainWindow(); if ($p.WaitForExit(120000)) { "closed $($p.Id)" } else { "still open $($p.Id)" } }
