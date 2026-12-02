#!/bin/sh
# Animation reference workflow v01: the batch of Wan clips after the two smash tests (s101, s102). Each clip is one ComfyUI job under 14 min.
cd "$(dirname "$0")"
for job in "smash threeqc 103 81" "smash sidec 104 81" "walk threeqc 105 49" "idle threeqc 106 49" "hit threeqc 107 49" "death threeqc 108 73"; do
  set -- $job; python comfy_wan_ref_v01.py $1 $2 $3 $4 480 30 2>&1 | grep -E "DONE|FAILED|TIMEOUT|exists|Error"
done
echo BATCH_END
