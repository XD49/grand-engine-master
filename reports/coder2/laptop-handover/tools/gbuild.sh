# gbuild.sh <S> <folder> <define or ''> <strict 0/1>
S="$1"; cd "D:/Game Dev/GE-coder2-loopc/GrandEngine"; mkdir -p "$S/b1/$2"
GE_BUILD_OUT="$S/b1/$2/GrandEngine.exe" GE_BUILD_DEFINE="$3" GE_BUILD_STRICT="$4" "C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -batchmode -projectPath . -executeMethod GE.Survival.Loop.EditorTools.BuildKeep.Build -logFile "$S/b1/$2_build.log"; echo "exit $?"
grep -a "error CS\|BUILDKEEP\|BUILDGAME\|BuildFailed\|Error building" "$S/b1/$2_build.log" | sort -u | head
