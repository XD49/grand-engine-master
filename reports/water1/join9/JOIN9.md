# WATER-1 step A on the join 343d49fe9 (27 Dec, Coder 4)

- Swim gate seed 1: PASS. File: swim_seed1.txt.
- Swim gate seed 2: PASS. File: swim_seed2.txt.
- cw30 seed 1: RED at 5 and 6, the same two as on both commits before the join. File: cw30_seed1.txt.

## cw30

The walk out is the same as before the join: 399 m in 230 s, warmth 11 at the end, wettest 0.03.
Then he fells a tree, takes it, and dies on the way to the fire.

| Commit | Cause, by the raw log | From taking the tree to death, real time | The gate's own time in line 5 | Restarts in the log |
|---|---|---|---|---|
| 3c907c0f7, before WATER-1 | the machines tore him down | 12.4 s | 27 s | 21 |
| 37435edc8, WATER-1 | he froze | 16.9 s | 22 s | 19 |
| 343d49fe9, the join | the machines tore him down | 0.8 s | 5 s | 26 |

- On the join he dies earlier than in both older runs. I have not traced why.
- It is one run on each commit, so I cannot say if the earlier death is chance or comes with the join.
- The raw lines and the restart counts are in cw30_deaths.txt. The gate's own file says only "the world started over".
- The TIMEOUT line comes after the gate has stopped. The game went on starting over by itself until the time limit.
- cw30 does not reach his way home on any of the three commits.
- The same crossing is in the swim gate (rows 18 and 19): on the join he swims it and is out after 30.8 s, put there by the gate and without the core.
- FORCED in cw30: the clock at 12:00, the rifle in his hands.

## The merge

The four places in CwProbe.cs were read and are right. Move, Core and Terrain are the same as in df697dd3f.
