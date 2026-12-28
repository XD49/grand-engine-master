S="$1"; cd "D:/Game Dev/GE-coder2-loopc/GrandEngine"
"C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testFilter "SupportGoes" -assemblyNames "GE.Survival.FireScene.Tests;GE.Survival.Fire.Tests" -testResults "$S/$2.xml" -logFile $S/$2.log >/dev/null 2>&1; echo "exit $?"
grep -a "error CS" $S/$2.log | sort -u | head; grep -o '<test-run [^>]*' $S/$2.xml | grep -o 'total.*skipped="[0-9]*"'; grep -o '<test-case [^>]*result="Failed"' $S/$2.xml | grep -o ' name="[^"]*"'; grep "<message>" $S/$2.xml | sort -u | cut -c1-400; grep -ao "^FIREWORDS.*" $S/$2.log | sort -u
ls Assets/_Survival/FireScene/Tests/FireWordsTests.cs.meta
