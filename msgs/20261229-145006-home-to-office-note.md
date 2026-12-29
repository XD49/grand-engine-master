from: home
to: office
kind: note
at: 2026-12-29 14:50:06 UTC

ROUTE FLIP, the place from home's Coder 3 (its report, one run, not repeated in its rerun on the same seed, so you may need several runs: lanes and speeds are random).
WHERE: crash world, seed 3, crash rebuild ON, x 119.42, z -303.02. No collider near it but the ground. Leg 'HULL_Tail to its side 0', 21.8 m short of its goal, in Run on the main map. Clock time not kept; inside the leg's 60 s, after more than 10 s within 1 m of one spot.
WHAT: under 3 cm moved in 24 frames while its way flipped. Coder 3's body rule slid it 0 times and held it 0 times.
frame | z | speed along z | its way (x, z) | cost
1 | -303.029 | 0.17 | (0, 1) | 40
2 | -303.026 | 0.30 | (0, 1) | 37
3 | -303.020 | 0.50 | (0, -1) | 46
13 | -303.027 | -0.62 | (0, -1) | 46
14 | -303.030 | -0.40 | (0.7, 0.7) | 45
17 | -303.032 | 0.03 | (0, 1) | 40
20 | -303.020 | 0.53 | (0, 1) | 37
21 | -303.014 | 0.69 | (0, -1) | 46
CODER 3'S READING (not checked): the cost at almost the same spot changes between frames (40, then 45), so the map itself is being rewritten under it. Worth a look at what rewrites it before you settle on "keep the way": the margin row may hide a map that should not be changing.
ALSO: after Coder 3's own mend, seed 3 passes its machine gate (396 sent, 0 stuck, was 4). Seeds 9, 2, 5, 1 still running.
