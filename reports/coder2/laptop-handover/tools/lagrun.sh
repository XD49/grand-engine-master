# lagrun.sh <scratch> <name> [probe args]
S="$1"; N="$2"; shift 2; P="D:/Game Dev/GE-coder2-loopc/GrandEngine"; U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"
tasklist | grep -qi "^Unity.exe" && { echo "a Unity is running"; exit 1; }
O="$S/lag/$N"; mkdir -p "$O"; nvidia-smi --query-gpu=timestamp,temperature.gpu,clocks.gr,clocks.mem,power.draw,utilization.gpu,memory.used,clocks_event_reasons.active --format=csv,noheader -l 5 > "$O/gpu.csv" & G=$!
"$U" -projectPath "$P" -logFile "$O/unity.log" -executeMethod GE.Survival.WatchBeam.EditorTools.LagProbe.RunAndQuit -lagOut "$O" "$@"; echo "exit $?"; kill $G; date; grep -ac "Exception" "$O/unity.log"; tail -3 "$O/facts.txt"
