# bash build.sh <scratch folder> [names]: maps, Eevee render, png/.  Small: under two minutes
set -e; S=$1; shift; cd "$(dirname "$0")"; A=../../../ArtSource/UI/Hud3D; rm -rf "$S/dm" "$S/dr"
python dial.py "$S/dm" "$@"
"/c/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup -P $A/v02/render_hud.py -- "$S/dm" "$S/dr" 2>&1 | grep -E "Error|line [0-9]+," || true
python $A/v03/finish.py "$S/dr"
