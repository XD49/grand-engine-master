# urun.sh <log name> <unity args...> : waits until no other Unity.exe runs on this PC, then runs Unity in batch, no graphics, on my own worktree
UN="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"; P="D:/Game Dev/Grand Engine Master/GE-fable-office/GrandEngine"; L="$1"; shift
n=0; while tasklist 2>/dev/null | grep -qi "^Unity.exe"; do sleep 20; n=$((n+20)); done
echo "waited $n s for other Unity runs; start $(date +%H:%M:%S)"
"$UN" -batchmode -nographics -projectPath "$P" -logFile "$L" "$@"; echo "exit $? at $(date +%H:%M:%S)"
