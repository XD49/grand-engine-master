#!/usr/bin/env bash
# LOOK-3 (Coder 3): wash before/after stills (wash 0 and 1 x noon/night x close/wide/raider 14 m/chimney), batch Unity.
#   bash tools/coder/look3_stills.sh "<path to Unity.exe>" [extra Unity args, e.g. -l3tag try -l3knob ring1_look_wash_lift=0.08]
# Bootstrap reloads knobs.csv at Play, so this sets ring1_art_base 1 in the file for the run and puts the file back after.
set -e
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; K="$ROOT/GrandEngine/Assets/_Game/Resources/Data/knobs.csv"
UNITY="${1:?give the Unity.exe path}"; shift
cp "$K" "$K.l3bak"
trap 'cp "$K.l3bak" "$K"; rm -f "$K.l3bak"' EXIT
python - "$K" <<'PY'
import sys; p=sys.argv[1]; b=open(p,"rb").read()
assert b"\r\nring1_art_base,0," in b; open(p,"wb").write(b.replace(b"\r\nring1_art_base,0,", b"\r\nring1_art_base,1,"))
PY
"$UNITY" -batchmode -projectPath "$ROOT/GrandEngine" -executeMethod GrandEngine.Look.Look3Tools.Stills "$@" -logFile "$ROOT/GrandEngine/Logs/look3_stills.log" || true
grep "L3" "$ROOT/GrandEngine/Logs/look3_stills.log" || true
