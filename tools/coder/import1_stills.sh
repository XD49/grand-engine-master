#!/usr/bin/env bash
# IMPORT-1 (Coder 3): the START-1 stills again with Art's ART-2 models, at noon with the weather on, plus the look round from the
# dying fire (N/E/S/W and toward the nearest ore patch). Batch Unity.
#   bash tools/coder/import1_stills.sh "<path to Unity.exe>" [stem, default ../reports/playtest/2026-12-09_import1_]
# Bootstrap reloads knobs.csv at Play, so this sets ring1_art_props 1 in the file for the run and puts the file back after.
set -e
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; K="$ROOT/GrandEngine/Assets/_Game/Resources/Data/knobs.csv"
UNITY="${1:?give the Unity.exe path}"; STEM="${2:-../reports/playtest/2026-12-09_import1_}"
cp "$K" "$K.i1bak"
trap 'cp "$K.i1bak" "$K"; rm -f "$K.i1bak"' EXIT
python - "$K" <<'PY'
import sys; p=sys.argv[1]; b=open(p,"rb").read()
assert b"\r\nring1_art_props,0," in b; open(p,"wb").write(b.replace(b"\r\nring1_art_props,0,", b"\r\nring1_art_props,1,"))
PY
"$UNITY" -batchmode -projectPath "$ROOT/GrandEngine" -executeMethod GrandEngine.EditorTools.Start1Tools.Run -s1out "$STEM" -s1look -logFile "$ROOT/GrandEngine/Logs/import1_stills.log" || true
grep "START1 STILLS\|IMPORT-1\|error CS\|Exception" "$ROOT/GrandEngine/Logs/import1_stills.log" | head -40 || true
