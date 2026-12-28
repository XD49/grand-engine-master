S="$1"; D="D:/Game Dev/GE-play/GrandEngine"; L=$S/play3_start.log; rm -f $L; cd "$D"
tasklist | grep -qi "^unity.exe" && { echo "a Unity is running"; exit 1; }
"C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -batchmode -projectPath . -executeMethod GE.Survival.Loop.EditorTools.SleeperStart.Play -logFile $L & u=$!
for i in $(seq 1 60); do sleep 5; kill -0 $u 2>/dev/null || break; grep -aq "CW wake view" $L 2>/dev/null && grep -aq "keys live\|keys: live" $L && break; done; sleep 40
echo "at $(git rev-parse --short HEAD); keys live $(grep -ac 'keys: live\|keys live' $L); SHEET REFUSED $(grep -ac 'SHEET REFUSED' $L); error CS $(grep -ac 'error CS' $L); exceptions $(grep -ac 'Exception' $L)"; grep -a "sleepers stand" $L | head -1; grep -a "Exception" $L | sort | uniq -c | head -5 | cut -c1-200
powershell -NoProfile -Command "Get-CimInstance Win32_Process -Filter \"name='Unity.exe'\" | ? { \$_.CommandLine -like '*play3_start.log*' } | % { Stop-Process -Id \$_.ProcessId -Force }"; sleep 6
