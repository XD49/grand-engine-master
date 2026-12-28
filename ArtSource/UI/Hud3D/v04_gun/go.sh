# bash go.sh <scratch folder>: model, render, export the gun block pieces
set -e -o pipefail; S=$1; rm -rf $S/h4 $S/r4; python pieces4.py $S/h4; "/c/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup -P ../v02/render_hud.py -- $S/h4 $S/r4 2>&1 | { grep -E "Error|line [0-9]+," || true; }; python ../v03/finish.py $S/r4
