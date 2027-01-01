#!/bin/bash
# renders every blockout view used by the sheets into ../work (not in git)
B="/c/Program Files/Blender Foundation/Blender 5.1/blender.exe"
O="$(cd .. && pwd -W)/work"; mkdir -p ../work
r(){ "$B" -b -P blockout.py -- $1 $2 $3 "$O/$1_$2_$3.png" $4 $5 $6 2>&1 | grep -E "Error|Traceback" ; }
for v in front side back; do r bell stand $v 1200 2.4 1.0; r shep stand $v 1200 3.6 1.6; done
for p in walk closed flare climb; do r bell $p side 800 2.4 1.0; done
r bell dead side 800 2.4 1.0
r shep bare front 1200 3.6 1.6; r shep bare side 1200 3.6 1.6; r shep bare back 1200 3.6 1.6
r shep raise side 1200 4.4 2.0; r shep strike side 1200 4.4 2.0; r shep breast_off front 1200 3.6 1.6
r scene_bell walk tq 1536 6.0 1; r scene_shep raise tq 1536 9.5 1
echo done
