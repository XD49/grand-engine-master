# after the wood pile runs: branch 30's whole swings (seed 1-5), then the ground snow's tests with all snow, core, fire tests
S="$1"; R="D:/Game Dev/GE-coder2-loopc"; U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"; cd "$R"
until grep -q "CRIB14 END" $S/crib14.out && ! tasklist | grep -qi "^unity.exe"; do sleep 15; done; sleep 4
clean(){ cd "$R"; git checkout -q -- GrandEngine/Assets reports GrandEngine/ProjectSettings; }
clean; git checkout -q --detach survival/crib-1 && { git log --oneline -1; bash $S/cribrun3.sh $S n15 "ACribBurnsDown" "" "" "" | cut -c1-200; grep -a "^SWING\|SEED 4 PIECE" $S/crib1/n15/r.log | awk '!s[$0]++' | cut -c1-700; }
clean; git checkout -q --detach survival/roof-1 && { git log --oneline -1; cd GrandEngine
"$U" -batchmode -projectPath . -runTests -testPlatform EditMode -assemblyNames "GE.Survival.FireScene.Tests;GE.Survival.Fire.Tests;GE.Survival.Snow.Tests;GE.Survival.Core.Tests" -testResults "$S/ground1.xml" -logFile $S/ground1.log >/dev/null 2>&1; echo "exit $?"
grep -a "error CS" $S/ground1.log | sort -u | head; grep -o '<test-run [^>]*' $S/ground1.xml | grep -o 'total.*skipped="[0-9]*"'; grep -o '<test-case [^>]*result="Failed"' $S/ground1.xml | grep -o ' name="[^"]*"'; grep "<message>" $S/ground1.xml | sort -u | cut -c1-400; grep -ao "^ROOF1 ground.*" $S/ground1.log | sort -u; }
clean; git status --short | grep -v "^??" | head -5; git checkout -q --detach survival/fire-words-1; echo "MID END"
