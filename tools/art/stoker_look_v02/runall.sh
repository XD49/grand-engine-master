#!/bin/bash
# renders every MOB-LOOK-2 still, one Blender job at a time (home PC rule), then grades them.
# usage: bash runall.sh <outdir>
O="$1"; B="C:/Program Files/Blender Foundation/Blender 5.1/blender.exe"; H="$(cd "$(dirname "$0")" && pwd)"
mkdir -p "$O/post"
for lk in friendly diesel tragic; do
  for sh in turn edge night frozen walk0 walk1 walk2 walk3; do
    SAMPLES=${SAMPLES:-24} "$B" -b --python "$H/stoker2.py" -- $sh $lk "$O" 2>&1 | grep -E "Error|Traceback|line [0-9]+,"
  done
done
for sh in fog25 fog38; do SAMPLES=${SAMPLES:-24} "$B" -b --python "$H/stoker2.py" -- $sh all "$O" 2>&1 | grep -E "Error|Traceback"; done
python -I -X utf8 "$H/post.py" "$O" "$O/post" > /dev/null
echo ALL DONE
