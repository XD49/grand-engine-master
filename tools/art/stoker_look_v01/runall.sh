#!/bin/bash
# renders every MOB-LOOK-1 shot into $1 (raw), then posts into $1/post
O="$1"; B="C:/Program Files/Blender Foundation/Blender 5.1/blender.exe"; cd "$(dirname "$0")"; mkdir -p "$O/post"
for st in friendly diesel tragic; do for sh in main front side carry sit frozen kin; do
  "$B" -b --python stoker.py -- $sh $st "$O" 2>&1 | grep -E "Error|Traceback|line [0-9]+,|SHOT"; done; done
for sh in main kin; do "$B" -b --python stoker.py -- $sh mix "$O" 2>&1 | grep -E "Error|Traceback|SHOT"; done
for sh in lineup fog25 fog38; do "$B" -b --python stoker.py -- $sh all "$O" 2>&1 | grep -E "Error|Traceback|SHOT"; done
python -I -X utf8 post.py "$O" "$O/post" | tail -1
echo ALLDONE
