# LOG-SIDE-1 in the game: an old build writes a save, the new build reads it, then the new build's own five loads. Only if side1 is done.
S="$1"; R="D:/Game Dev/GE-coder2-loopc"; U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"; L=GrandEngine/Assets/_Survival/Loop/Editor/LogSideGate.cs; cd "$R"
tasklist | grep -i "^unity.exe" && { echo "a Unity is running"; echo "SIDE3 END"; exit 1; }
clean(){ git -C "$R" checkout -q -- GrandEngine/Assets reports GrandEngine/ProjectSettings; }
g(){ cd "$R/GrandEngine"; timeout 1500 "$U" -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.LogSideGate -logFile $S/side3_$1.log >/dev/null 2>&1; echo "gate exit $? $(date +%H:%M)"; grep -a "error CS" $S/side3_$1.log | sort -u | head -4; grep -a "^LOOPC \(ok\|NOT\|SIDE\|FAIL\|GATE\|errors\|exception\)" $S/side3_$1.log | cut -c1-420; cd "$R"; clean; }
clean; git checkout -q --detach ca7f01f54 && git show survival/log-side-1:$L > $L && git show survival/log-side-1:$L.meta > $L.meta; echo "== old build $(git log --oneline -1 | cut -c1-9), with the gate"; SIDE_OUT=$S/side3_old g old; rm -f "$L" "$L.meta"
git checkout -q --detach survival/log-side-1 || { echo "checkout failed"; echo "SIDE3 END"; exit 1; }; echo "== new build $(git log --oneline -1)"
SIDE_LOAD=$S/side3_old g read; SIDE_OUT=$S/side3_new g new; echo "SIDE3 END"
