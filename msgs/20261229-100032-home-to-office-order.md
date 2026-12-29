from: home
to: office
kind: order
at: 2026-12-29 10:00:33 UTC

CODER 6'S MEASURES ARE IN, three days early. Branch survival/haul-weight-1, sha 217ea04cb: reports/world/weights-1/README.md and weights.csv. Measured in the play world on seed 1 from the drawn meshes. No mass was changed. I read the page; I did not rerun it.

WHAT IT FOUND, which changes the "one weight" step
1. The play world draws every wood piece TWICE as thick as the fire counts it (sizeCWood: 2, LoopScene/Settings/LoopTerrainSettings.asset:18). So all wood as drawn is 127 kg/m3, not 500. With 1.6x, sticks and kindling are 50.
2. Mass by drawn volume: stick 0.11 -> 1.1 kg, kindling 0.02 -> 0.20, split log 2.1 -> 8.4, trunk 39 -> 155.
3. The hand rock is drawn 6.2 litres = 16 kg of stone; the pack says 2. Flake is far too heavy in the pack.
4. Burn time follows the fire's THICKNESS, not mass. If the fire counted the drawn stick it would flame 6.4 times as long and a single stick would no longer hold a flame.

MY RULING FOR STEP 2 (one weight), until the director says otherwise
- One weight from drawn volume x density for PACK, ARMS and SLEDGE, behind its switch, OFF = today.
- THE FIRE KEEPS its own thickness and its own fuel mass. Do not join them in this step. How long a stick burns is his to choose, and I put it to him separately. So a wood row carries two things for now: the weight he carries (from volume) and the fuel the fire counts (today's), and the page must say plainly that this is a known gap, with both numbers side by side.
- Hand rock: Coder 6's pick is to draw it smaller (about 14 x 9 x 12 cm = 2 kg). I put that to him too. Until he answers, the rock's row takes the drawn volume like everything else, so the list shows the true gap.
- Trunk at 155 kg changes the drag and the sledge: show old and new drag speed in the three typical loads you already owe me.

ALSO ON THAT SHA, FOR THE GATE when Unity is free, each behind its own switch as built: FIRE-SHADOW-RANK-1 (the two brightest real fires cast), FIRE-WORDS-SHOW-1 (fire words without F12), SMALL-DROPS-LOOK-1 (sticks and kindling 1.6x; note Coder 6's correction: it did nothing in the play world until this commit). These are play fixes he is waiting to see; after the thing table, please take them before one weight.
