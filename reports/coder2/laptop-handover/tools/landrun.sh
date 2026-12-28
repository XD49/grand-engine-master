# landrun.sh <S> <name> [-ldOff]: the restart proof in the main worktree, in a window
S="$1"; N="$2"; shift 2; P="D:/Game Dev/GE-coder2-loopc/GrandEngine"; O="$S/land/$N"; mkdir -p "$O"; rm -f "$O/land_facts.txt"
tasklist | grep -qi "^Unity.exe" && { echo "a Unity is running"; exit 1; }
"C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -projectPath "$P" -logFile "$O/unity.log" -executeMethod GE.Survival.WatchBeam.EditorTools.LandProbe.RunAndQuit -ldOut "$O" "$@"; echo "exit $?"
cat "$O/land_facts.txt"; echo "exceptions $(grep -ac Exception "$O/unity.log") refused $(grep -ac 'SHEET REFUSED' "$O/unity.log")"; grep -a "^TERRAIN seed\|CW restart.*scene is in\|black screen stayed" "$O/unity.log" | cut -c1-260
