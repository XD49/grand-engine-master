# bash run.sh <out dir> <shots> [save]
cd "$(dirname "$0")"; "/c/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup -P fortress_scene.py -- $1 $2 $3 </dev/null 2>&1 | grep -E "Traceback|Error|line |SEED|under" | head -40
