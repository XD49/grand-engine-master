#!/usr/bin/env bash
# WX-2 (Coder 3): find-home stills (clear noon/night 30 m; blizzard day/night x lit/out x 40/30/20/15/10 m), batch Unity.
#   bash tools/coder/wx2_stills.sh "<path to Unity.exe>" [extra Unity args, e.g. -wx2tag off -wx2knob wx_fire_cue_on=0]
# Bootstrap reloads knobs.csv at Play, so this sets ring1_art_base 1 in the file for the run and puts the file back after.
set -e
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; K="$ROOT/GrandEngine/Assets/_Game/Resources/Data/knobs.csv"
UNITY="${1:?give the Unity.exe path}"; shift
cp "$K" "$K.wx2bak"
trap 'cp "$K.wx2bak" "$K"; rm -f "$K.wx2bak"' EXIT
python - "$K" <<'PY'
import sys; p=sys.argv[1]; b=open(p,"rb").read()
assert b"\r\nring1_art_base,0," in b; open(p,"wb").write(b.replace(b"\r\nring1_art_base,0,", b"\r\nring1_art_base,1,"))
PY
"$UNITY" -batchmode -projectPath "$ROOT/GrandEngine" -executeMethod GrandEngine.Look.Wx2Tools.Stills "$@" -logFile "$ROOT/GrandEngine/Logs/wx2_stills.log" || true
grep "WX2" "$ROOT/GrandEngine/Logs/wx2_stills.log" || true
