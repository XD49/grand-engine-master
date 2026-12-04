#!/bin/sh
# Animation reference workflow v01, round 2 prompts (smash2, walk2, idle2, hit2). Each clip is one ComfyUI job under 14 min.
cd "$(dirname "$0")"
for job in "smash2 threeqc 109 73" "smash2 threeqc 110 73" "walk2 threeqc 111 49" "hit2 threeqc 112 49" "idle2 threeqc 113 49"; do
  set -- $job; python comfy_wan_ref_v01.py $1 $2 $3 $4 480 30 2>&1 | grep -E "DONE|FAILED|TIMEOUT|exists|Error"
done
echo BATCH_END
