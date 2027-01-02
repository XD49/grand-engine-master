#!/bin/bash
# SHOULDER-PAD full chain: build pads on the newest suit -> cloth spike fix -> pad weight fit -> checks -> renders (Mixamo + game poses).
# Usage: bash shoulder_pad_chain.sh <tag>   (writes wr2/p17/Suit_<tag>.blend, renders to wr1/<tag>)
set -e; T=$1; B="/c/Program Files/Blender Foundation/Blender 5.1/blender.exe"; U="$(cd "$(dirname "$0")" && pwd)"; W="D:/Game Dev/art-out/body-own-1"
cd "$W"
"$B" -b hands1/Suit_bh1.blend -P "$U/shoulder_pad_restore.py" -- "$W/wr2/p15/Suit_ch5.blend" "$W/wr2/handover_ch" "$W/wr2/p17" 2>&1 | grep -E "LEATHER|^PAD|Error|Trace"
"$B" -b wr2/p17/Suit_pd1.blend -P "$U/shoulder_cloth_fix.py" -- "$W/wr2/p17/Suit_pd1c.blend" 2>&1 | grep -E "CLOTHFIX pass|Error|Trace" | cut -c1-200
"$B" -b wr2/p17/Suit_pd1c.blend -P "$U/shoulder_pad_fit.py" -- "$W/wr2/p17/Suit_$T.blend" 2>&1 | grep -E "FIT|Error|Trace"
"$B" -b wr2/p17/Suit_$T.blend -P "$U/shoulder_pad_check.py" -- $T 2>&1 | grep -E "PADCHK|PADGAP|Error|Trace"
"$B" -b wr2/p17/Suit_$T.blend -P "$U/shoulder_cloth_spikes.py" 2>&1 | grep -E "SPIKE|Error|Trace"
WR_TILE=49.2 WR_WEAVE=.25 WR2_DIR="$W/wr2/p17" WR_VARS=w2_256 WR_OUT=$T "$B" -b wr2/p17/Suit_$T.blend -P "$U/render_shoulder.py" -- "$W/wr1" 2>&1 | grep -E "Error|Trace" || true
WR_TILE=49.2 WR_WEAVE=.25 WR2_DIR="$W/wr2/p17" WR_VARS=w2_256 WR_OUT=${T}u "$B" -b wr2/p17/Suit_$T.blend -P "$U/render_shoulder_up.py" -- "$W/wr1" 2>&1 | grep -E "Error|Trace" || true
echo CHAIN DONE $T
