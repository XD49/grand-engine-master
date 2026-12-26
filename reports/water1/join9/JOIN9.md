# WATER-1 step A on the join 343d49fe9 (27 Dec, Coder 4)

- Swim gate seed 1: PASS. File: swim_seed1.txt.
- Swim gate seed 2: PASS. File: swim_seed2.txt.
- cw30 seed 1: RED at 5 and 6, as it was on both commits before the join. File: cw30_seed1.txt.
- cw30, the walk out: the same 399 m in 230 s, warmth 11 at the end, wettest 0.03, as before the join.
- cw30, why it is red: he is killed by the machines just after he picks up the felled tree, so nothing after that is tested.
- The same death by the machines was there on the commit before WATER-1. On my WATER-1 commit he froze at the same step instead.
- Not tested: his way home from the sleeper. No run has got that far, so I cannot say if it becomes a swim.
- The TIMEOUT line comes after the gate has stopped. The game went on starting over by itself until the time limit (26 restarts).
- The gate forces the clock to 12:00 and the rifle into his hands.
- Merge: the four places in CwProbe.cs were read and are right. Move, Core and Terrain are the same as in df697dd3f.
