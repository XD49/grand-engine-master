# walk.sh <S> <build folder> <out folder> <minutes> [more args]
S="$1"; B="$2"; O="$3"; M="$4"; shift 4; mkdir -p "$S/b1/$O"; cd "$S/b1/$B"
timeout 1500 ./GrandEngine.exe -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -logFile "$S/b1/$O/player.log" -gewalk "$S/b1/$O" -geMinutes $M -geNames "$S/b1/shaders.txt" "$@"; echo "== $O run exit $?"; sed '/^materials alive/,$d' "$S/b1/$O/facts.txt" | cut -c1-900
