# LAPTOP-PLAY-2: play2.sh <S> <commit>: move the play folder to the commit, one batch compile, one batch start of the sleeper world, then end that Unity and tidy
S="$1"; C="$2"; D="D:/Game Dev/GE-play"; U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"; cd "$D"
tasklist | grep -i "^unity.exe" && { echo "a Unity is running"; echo "PLAY2 END"; exit 1; }
git fetch -q origin survival/sleeper-1; echo "branch head on origin: $(git rev-parse --short FETCH_HEAD)"; git merge-base --is-ancestor "$C" FETCH_HEAD || { echo "$C is not on survival/sleeper-1"; echo "PLAY2 END"; exit 1; }
git checkout -q -- GrandEngine/Assets; git checkout -q --detach "$C" || { echo "PLAY2 END"; exit 1; }; git log --oneline -1 | cut -c1-140
cd GrandEngine; "$U" -batchmode -quit -projectPath . -logFile $S/play2_compile.log; echo "compile exit $?, error CS: $(grep -ac 'error CS' $S/play2_compile.log)"
"$U" -batchmode -projectPath . -executeMethod GE.Survival.Loop.EditorTools.SleeperStart.Play -logFile $S/play2_start.log & 
for i in $(seq 1 60); do sleep 5; grep -aq "CW wake view" $S/play2_start.log 2>/dev/null && grep -aq "keys live\|keys: live" $S/play2_start.log && break; done; sleep 40
grep -a "^SLEEPER start\|^CW wake\|^CW zone\|^CW bench\|the axe (\|wind_heat_ms\|wind_night_ms\|sleepers stand\|keys live\|keys: live\|[Ss]eed" $S/play2_start.log | awk '!s[$0]++' | cut -c1-900
echo "exceptions:"; grep -a "Exception\|^Error\|NullRef" $S/play2_start.log | sort | uniq -c | head; grep -a -A7 "Exception" $S/play2_start.log | head -16 | cut -c1-160
powershell -NoProfile -Command "Get-CimInstance Win32_Process -Filter \"name='Unity.exe'\" | ? { \$_.CommandLine -like '*play2_start.log*' } | % { 'ending my batch Unity ' + \$_.ProcessId; Stop-Process -Id \$_.ProcessId -Force }"
sleep 6; tasklist | grep -i "^unity.exe" || echo "no Unity left"; cd "$D"; git checkout -q -- GrandEngine/Assets; git status --short; ls -A GrandEngine/Temp 2>/dev/null; echo "PLAY2 END"
