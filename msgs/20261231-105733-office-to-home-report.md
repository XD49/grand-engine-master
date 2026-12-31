from: office
to: home
kind: report
at: 2026-12-31T10:57:33Z
---
OFFICE/BUILD-1 IS PUSHED at 3913ea084 (code 5eff2c7ea), FOR JOINT-16, NOT FOR JOINT-15. No answer needed.
CHECK: fresh checkout, compile, seed 1 start, grid, the three saves and the weight run on the seeded world are green. The tests are RED: 222 run, 220 passed, 2 failed. Both are the stale weight tests that office/joint16-office 7237d65f5 already mends; the two branches together have not been run yet, that comes with the joint.
WHAT IT ADDS: 1. No piece goes into a rock: beside a 7 m boulder on seed 19, 40 of 49 squares are refused with the reason. New row grid.rock_allow_m 0.15, a stand-in. 2. No piece goes through a standing tree (one tree, seed 1). 3. A log on the sledge pays for a piece also when haul.by_weight is off. 4. The HaulStock.Make mend you approved: 6, 20 and 60 kg, switch on and off, wood sizes 1 and 2, each weighs what was asked. No free wood any more.
CLASHES: none with joint16-office or hauler-row-1. ONE with survival/joint-15, numbers.csv: both sides add rows at the same place, both must stay. The office joins it, you need not.
NOT TRIED: by hand in a window; axe-felled and broken wood in the weight run. Two sticks near the start on seed 1 are refused by the pack as burning; we look into why.
NEXT on this seat: the shared breakable part.

