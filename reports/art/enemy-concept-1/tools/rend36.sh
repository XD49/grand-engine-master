#!/bin/bash
# SHEPHERD-36: stills for the v16 sheet.  bash rend36.sh <v16 play.blend> <the 35 cowl blend (head36.py WIN=0)> <rig json> <out dir>
B="/c/Program Files/Blender Foundation/Blender 5.1/blender.exe"; V="$1"; V0="$2"; J="$3"; OUT="$4"; mkdir -p "$OUT"
r(){ bl=$1; n=$2; v=$3; f=$4; res=$5; fog=$6; shift 6; env "$@" VIEW=$v RIGJSON="$J" FRAMES=$f-$f CAM=free RES=$res FOG=$fog "$B" -b "$bl" -P look35.py -- "$OUT" "$n" > "$OUT/log_$n.txt" 2>&1; }
H=HIDE=Plate_1_Hood
r "$V" f6on  0,6,0,-1.87,3.8,1.7,170   790 800,800 200 X=1 &
r "$V" f6off 0,6,0,-1.87,3.8,1.7,170   790 800,800 200 $H &
r "$V" f10on 0,10,0,-1.87,3.8,1.7,170  790 800,800 200 X=1 &
r "$V" f10off 0,10,0,-1.87,3.8,1.7,170 790 800,800 200 $H &
r "$V" qon   40,6,0,-1.87,3.8,1.7,170  790 800,800 200 X=1 &
r "$V" son   90,6,0,-1.87,3.8,3.6,170  790 800,800 200 X=1 &
wait
r "$V" soff  90,6,0,-1.87,3.8,3.6,170  790 800,800 200 $H &
r "$V" k6on  0,5.2,0,-2.67,2.63,1.7,170 712 800,800 200 X=1 &
r "$V" k6off 0,5.2,0,-2.67,2.63,1.7,170 712 800,800 200 $H &
r "$V" k10on 0,9.2,0,-2.67,2.63,1.7,170 712 800,800 200 X=1 &
r "$V" k10off 0,9.2,0,-2.67,2.63,1.7,170 712 800,800 200 $H &
r "$V" kside 90,6,0,-2.67,2.63,2.6,170  712 800,800 200 X=1 &
wait
r "$V" day10 0,10,0,-1.87,2.6,1.7,18   790 1920,1080 19 X=1 &
r "$V" back  140,5,0,-1.6,3.8,4.6,170  790 800,800 200 X=1 &
r "$V0" b_f  0,6,0,-1.87,3.8,1.7,170   790 800,800 200 X=1 &
r "$V0" b_q  40,6,0,-1.87,3.8,1.7,170  790 800,800 200 X=1 &
r "$V0" b_s  90,6,0,-1.87,3.8,3.6,170  790 800,800 200 X=1 &
wait
grep -l "Error\|Traceback" "$OUT"/log_*.txt; ls "$OUT" | grep -c png
