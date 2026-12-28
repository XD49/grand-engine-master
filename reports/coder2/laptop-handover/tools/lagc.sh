S="$1"; P="D:/Game Dev/GE-coder2-loopc/GrandEngine"; U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"
tasklist | grep -qi "^Unity.exe" && { echo "a Unity is running"; exit 1; }
"$U" -batchmode -quit -projectPath "$P" -logFile "$S/lagc.log"; echo "exit $?"; grep -a "error CS" "$S/lagc.log" | sort -u | head -20; echo "error lines $(grep -ac 'error CS' "$S/lagc.log")"; date
