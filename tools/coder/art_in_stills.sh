#!/usr/bin/env bash
# ART-IN-1 (Coder 3): the home base stills with Art's five models on (noon + night, wide + close), batch Unity, hidden window.
#   bash tools/coder/art_in_stills.sh "<path to Unity.exe>" [bilinear]   (bilinear: the same shots with ring1_art_bilinear 1, named ..._bilinear_...)
# Bootstrap reloads knobs.csv at Play, so this sets ring1_art_base 1 in the file for the run and puts the file back after.
set -e
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; K="$ROOT/GrandEngine/Assets/_Game/Resources/Data/knobs.csv"
UNITY="${1:?give the Unity.exe path}"
cp "$K" "$K.art1bak"
trap 'cp "$K.art1bak" "$K"; rm -f "$K.art1bak"' EXIT
python - "$K" <<'PY'
import sys; p=sys.argv[1]; b=open(p,"rb").read()
assert b"\r\nring1_art_base,0," in b; open(p,"wb").write(b.replace(b"\r\nring1_art_base,0,", b"\r\nring1_art_base,1,"))
PY
"$UNITY" -batchmode -projectPath "$ROOT/GrandEngine" -executeMethod GrandEngine.Look.ArtIn1Tools.Stills ${2:+-art1bilinear} -logFile "$ROOT/GrandEngine/Logs/art1_stills.log" || true
grep "ART1" "$ROOT/GrandEngine/Logs/art1_stills.log" || true
