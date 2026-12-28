S="$1"; R="D:/Game Dev/GE-coder2-loopc"; cd "$R"
clean() { git -C "$R" checkout -q -- GrandEngine/Assets reports; }
clean; git checkout -q --detach survival/roof-1 || { echo "GROUND3 END"; exit 1; }; git log --oneline -1
A=$(grep -o 'assemblyNames[ =]*"[^"]*"' $S/mid.sh | head -1 | sed 's/.*"\(.*\)"/\1/'); echo "tests: $A"
cd GrandEngine; "C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -assemblyNames "$A" -testResults $S/ground3.xml -logFile $S/ground3.log; echo "exit $?"
grep -o 'total="[0-9]*" passed="[0-9]*" failed="[0-9]*"' $S/ground3.xml | head -1; grep -o '<test-case [^>]*result="Failed"' $S/ground3.xml | grep -o ' name="[^"]*"'; grep -ao "^ROOF1 ground.*" $S/ground3.log | sort -u; cd ..; clean
bash $S/gbuild.sh $S groof4 GE_BUILDWALK 0 | grep -v memorysetup
[ -f $S/b1/groof4/GrandEngine.exe ] && bash $S/walk.sh $S groof4 ground_walk2 19 -geGround | grep "exit\|GROUND\|errors and" | cut -c1-600
cat $S/b1/ground_walk2/ground.txt 2>/dev/null; clean; echo "GROUND3 END"
