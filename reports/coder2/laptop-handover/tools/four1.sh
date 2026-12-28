# four-log fires, the last two rounds of the wide set, only the two counts the game makes. four1.sh <S> <part>
S="$1"; k="$2"; R="D:/Game Dev/GE-coder2-loopc"; U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"; cd "$R"
tasklist | grep -i "^unity.exe" && { echo "a Unity is running"; echo "FOUR END"; exit 1; }
git checkout -q -- GrandEngine/Assets reports GrandEngine/ProjectSettings; git checkout -q --detach survival/fire-words-1 || { echo "FOUR END"; exit 1; }; echo "PART $k $(date +%H:%M) $(git log --oneline -1)"
cd GrandEngine; TWO_GAPS=two TWO_ONLY=wide TWO_PART=$k timeout 4500 "$U" -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireTwoLogsGate -logFile $S/four1_$k.log >/dev/null 2>&1; echo "gate exit $? $(date +%H:%M)"
grep -a "error CS\|LOOPC FAIL\|LOOPC GATE\|TWO WIDE\|TWO ROLL\|TWO MOVES\|TWO STEP\|TWO SLOW\|^Exception\|NullRef" $S/four1_$k.log | cut -c1-500; cd ..; git checkout -q -- GrandEngine/Assets reports; echo "FOUR END"
