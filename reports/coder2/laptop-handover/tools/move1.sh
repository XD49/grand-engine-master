S="$1"; C="$2"; W="$(cygpath -w "$S")"; ps() { powershell -NoProfile -ExecutionPolicy Bypass -File "$W\\$1"; }; T="D:/Game Dev/GE-play/GrandEngine/Temp"
[ -d "$T/__Backupscenes" ] && { echo "HE IS IN PLAY"; exit; }
ps closeplay.ps1; tasklist | grep -qi "^Unity.exe" && { echo "still open, stopped"; exit; }
bash $S/play2.sh $S $C
[ -d "$T/__Backupscenes" ] && ! tasklist | grep -qi "^Unity.exe" && mv "$T/__Backupscenes" "$S/stale_backup_$(date +%H%M%S)"
grep -ac "SHEET REFUSED" $S/play2_start.log | sed 's/^/SHEET REFUSED lines: /'
ps openplay.ps1; [ -d "$T/__Backupscenes" ] && echo "IN PLAY after" || echo "not in Play after"; git -C "D:/Game Dev/GE-play" log --oneline -1 | cut -c1-80; date; echo MOVE END
