S="<scratch folder>"; W="D:/Game Dev/Grand Engine Master/GE-fable-office"; LOCK="D:/Game Dev/Grand Engine Master/.unity-lock"; cd "$S/unity"
gate() { powershell -NoProfile -Command "@(Get-CimInstance Win32_Process | Where-Object { \$_.CommandLine -like '*trunk-gate.sh*' -and \$_.Name -ne 'powershell.exe' }).Count" 2>/dev/null | tr -d '\r'; }
while true; do if [ "$(gate)" = "0" ] && ! tasklist | grep -qi "^Unity.exe" && mkdir "$LOCK" 2>/dev/null; then break; fi; sleep 20; done
echo "side session LAND-12K-HARD-1 (GE-fable-office), twin check, taken $(date '+%Y-%m-%d %H:%M:%S')" > "$LOCK/owner.txt"; echo "lock taken $(date +%H:%M:%S)"
unlock() { if grep -q "LAND-12K-HARD-1" "$LOCK/owner.txt" 2>/dev/null; then rm -f "$LOCK/owner.txt"; rmdir "$LOCK"; echo "lock given back $(date +%H:%M:%S)"; fi; }
trap unlock EXIT
FL=GE.Survival.Terrain.EditorTools.FableLandCheck.RunAndQuit
bash urun.sh "$S/unity/t_off.log" -executeMethod $FL -flcOut "$S/unity/hash_twin_define_off.txt" -flcSeeds 1,2,3,4,5,6,7,8 -flcModes off,on
T="$W/GrandEngine/Assets/_Survival"; echo "-define:LAND_STRICT" > "$T/Terrain/csc.rsp"; echo "-define:LAND_STRICT" > "$T/World/csc.rsp"
bash urun.sh "$S/unity/t_on.log" -executeMethod $FL -flcOut "$S/unity/hash_twin_define_on.txt" -flcSeeds 1,2,3,4,5,6,7,8 -flcModes off,on
rm -f "$T/Terrain/csc.rsp" "$T/Terrain/csc.rsp.meta" "$T/World/csc.rsp" "$T/World/csc.rsp.meta"
