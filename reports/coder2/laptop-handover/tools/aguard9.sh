S="$1"; W="$(cygpath -w "$S")"; ps() { powershell -NoProfile -ExecutionPolicy Bypass -File "$W\\$1"; }
B="D:/Game Dev/GE-play/GrandEngine/Temp/__Backupscenes"
guard() { while kill -0 $1 2>/dev/null; do sleep 10; i=$(ps idle.ps1 | tr -d '\r'); [ -n "$i" ] && [ "$i" -lt 25 ] && { echo "input seen at $(date +%T): my run ends"; touch $S/came_back; ps endmine.ps1; sleep 4; return; }; done; }
job() { n="$1"; shift; [ -f $S/came_back ] && { echo "$n not run"; return; }; "$@" > $S/$n.out 2>&1 & p=$!; guard $p; echo "== $n"; cut -c1-300 $S/$n.out | head -${H:-12}; sleep 5; }
rm -f $S/came_back
n=0; while :; do i=$(ps idle.ps1 | tr -d '\r'); [ -n "$i" ] && [ "$i" -ge 600 ] && [ ! -d "$B" ] && break; n=$((n+1)); [ $n -gt 700 ] && { echo "never idle"; exit; }; sleep 20; done
echo "idle at $(date)"
[ -d "$B" ] && { echo "HE IS IN PLAY"; exit; }
ps closeplay.ps1
tasklist | grep -qi "^Unity.exe" && { echo "a Unity still runs"; exit; }
T="D:/Game Dev/GE-play/GrandEngine/Temp"
stale() { [ -d "$T/__Backupscenes" ] && ! tasklist | grep -qi "^Unity.exe" && mv "$T/__Backupscenes" "$S/stale_backup_$(date +%H%M%S)"; }
C=$2; P="D:/Game Dev/GE-coder2-loopc/GrandEngine/Assets/_Survival/WatchBeam/Editor/LandProbe.cs"
bash $S/sw.sh $C --detach
# one Alt+R in place of three: a local edit of the probe, taken back below
sed -i 's/if (round == 4) break;/if (round == 2) break;/; s/loads == 4 \&\& CrashWatchRestart.Count == 3/loads == 2 \&\& CrashWatchRestart.Count == 1/; s/LandKeep.Reused == 3/LandKeep.Reused == 1/' "$P"
git -C "D:/Game Dev/GE-coder2-loopc" diff --stat -- GrandEngine/Assets | cat
job t_compile bash $S/lagc.sh $S
grep -q "error lines 0" $S/t_compile.out && H=60 job t_land bash $S/landrun.sh $S trial
git -C "D:/Game Dev/GE-coder2-loopc" checkout -q -- GrandEngine/Assets GrandEngine/ProjectSettings reports
if [ ! -f $S/came_back ] && grep -q "done, code 0, 0 failed" $S/t_land.out && grep -q "refused 0" $S/t_land.out; then
echo "== move"; bash $S/move1t.sh $S $C 2>&1 | grep -v "VBCS\|\.jpg" | cut -c1-260
else echo "NOT MOVED"; ps openplay.ps1; fi
date; echo GUARDED END
