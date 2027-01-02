#!/bin/bash
# SHEPHERD-35: all stills for the sheets.  bash rend35.sh <folder with g1/optB.blend and g2/optB.blend> <rig json> <out dir>
B="/c/Program Files/Blender Foundation/Blender 5.1/blender.exe"; K="$1"; J="$2"; OUT="$3"; mkdir -p "$OUT"
r(){ d=$1; n=$2; v=$3; f=$4; res=$5; fog=$6; shift 6; env "$@" VIEW=$v RIGJSON="$J" FRAMES=$f-$f CAM=free RES=$res FOG=$fog "$B" -b "$K/g$d/optB.blend" -P look35.py -- "$OUT" "${d}${n}" > "$OUT/log_$d$n.txt" 2>&1; }
H=HIDE=Plate_1_Hood
for d in 1 2; do
 r $d f6on  0,6,0,-1.87,3.8,1.7,170   790 800,800 200 X=1 &
 r $d f6off 0,6,0,-1.87,3.8,1.7,170   790 800,800 200 $H &
 r $d f10on 0,10,0,-1.87,3.8,1.7,170  790 800,800 200 X=1 &
 r $d f10off 0,10,0,-1.87,3.8,1.7,170 790 800,800 200 $H &
 r $d qon   40,6,0,-1.87,3.8,1.7,170  790 800,800 200 X=1 &
 r $d qoff  40,6,0,-1.87,3.8,1.7,170  790 800,800 200 $H &
 wait
 r $d son   90,6,0,-1.87,3.8,3.6,170  790 800,800 200 X=1 &
 r $d soff  90,6,0,-1.87,3.8,3.6,170  790 800,800 200 $H &
 r $d under 12,3,0,-1.87,3.8,2.5,90   790 800,800 200 X=1 &
 r $d mount 35,2.2,0,-1.87,3.8,4.5,90 790 800,800 200 $H &
 r $d mside 100,2.4,0,-1.95,3.8,3.9,90 790 800,800 200 $H &
 r $d k6on  0,5.2,0,-2.67,2.63,1.7,170 712 800,800 200 X=1 &
 wait
 r $d k6off 0,5.2,0,-2.67,2.63,1.7,170 712 800,800 200 $H &
 r $d k10on 0,9.2,0,-2.67,2.63,1.7,170 712 800,800 200 X=1 &
 r $d kside 90,6,0,-2.67,2.63,2.6,170  712 800,800 200 X=1 &
 r $d day10 0,10,0,-1.87,2.6,1.7,18   790 1920,1080 19 X=1 &
 r $d ngt10 0,10,0,-1.87,2.6,1.7,18   790 1920,1080 19 NIGHT=1 GLOW=-0.06,30,0.04 &
 r $d ngt6  0,6,0,-1.87,3.8,1.7,170   790 800,800 200 NIGHT=1 GLOW=-0.06,30,0.04 &
 wait
done
grep -l "Error\|Traceback" "$OUT"/log_*.txt; ls "$OUT" | grep -c png
