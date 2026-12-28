S="<scratch folder>"; W="D:/Game Dev/Grand Engine Master/GE-fable-office"; LOCK="D:/Game Dev/Grand Engine Master/.unity-lock"; cd "$S/unity"
gate() { powershell -NoProfile -Command "@(Get-CimInstance Win32_Process | Where-Object { \$_.CommandLine -like '*trunk-gate.sh*' -and \$_.Name -ne 'powershell.exe' }).Count" 2>/dev/null | tr -d '\r'; }
while true; do
  if [ "$(gate)" = "0" ] && ! tasklist | grep -qi "^Unity.exe" && mkdir "$LOCK" 2>/dev/null; then break; fi; sleep 20
done
echo "side session LAND-12K-HARD-1 (GE-fable-office), timed starts, taken $(date '+%Y-%m-%d %H:%M:%S')" > "$LOCK/owner.txt"; echo "lock taken $(date +%H:%M:%S)"
unlock() { if grep -q "LAND-12K-HARD-1" "$LOCK/owner.txt" 2>/dev/null; then rm -f "$LOCK/owner.txt"; rmdir "$LOCK"; echo "lock given back $(date +%H:%M:%S)"; fi; }
trap unlock EXIT
ST=GE.Survival.LoopScene.EditorTools.Land12kStart.RunAndQuit
one() { n=$(tasklist | grep -ci "^Unity.exe"); echo "$1: other Unity.exe before the start: $n"; bash urun.sh "$S/unity/$1.log" -executeMethod $ST -l12kOut "$S/unity/$2" $3 | grep "waited\|exit"; }
one s_today start_plain ""; one s_12k start_plain -l12kOn; one s_today_b start_plain_b ""; one s_12k_b start_plain_b -l12kOn
bash marks_off.sh
(cd "$W" && git apply "$S/unity/mend_on_443c79813.patch" && cp "$S/unity/SM.cs.used" GrandEngine/Assets/_Survival/Terrain/SM.cs && cp "$S/unity/SM.cs.meta" GrandEngine/Assets/_Survival/Terrain/SM.cs.meta) || exit 1
python marks_on.py x || exit 1
one s_12k_mended start_mended -l12kOn; one s_today_mended start_mended ""
(cd "$W" && git checkout -- GrandEngine/Assets/_Survival/Terrain GrandEngine/Assets/_Survival/World && rm -f GrandEngine/Assets/_Survival/Terrain/SM.cs GrandEngine/Assets/_Survival/Terrain/SM.cs.meta GrandEngine/Assets/_Survival/Terrain/tm.cs GrandEngine/Assets/_Survival/Terrain/tm.cs.meta; git status --short)
