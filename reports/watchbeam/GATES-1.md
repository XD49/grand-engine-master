# GATES-1: why FreeClimb, One, MixPlay and Loop fail on 14ab78a70

Coder 2, 2026-12-24. Diagnosis only, nobody's code changed. Owners are by folder and commit name (all commits have one git author).
"Run" = I ran that old commit on this laptop; its FAIL lines, fog distances and drift times are in GATES-1_lines.txt. "Read" = from the code and commit history only.

## Not known, or weak
- Loop: the first commit is not known for the stick 4 cm under the snow, the soft rim, and the catch lines. About 25 minutes a commit to run; not done, Coder 4 has them now.
- Each old commit was run once. The drift line is a time measurement, so its window can move with the machine.
- FreeClimb: the two body-step lines (55 and 60 rock, 26.1 and 29.0 cm) were not in the parts I ran. They are in the list at 7da69ec38 (B18) already; first commit not found.
- Swarm on 14ab78a70 failed one more line than I reported before: check 2 (the rifle: 28 hits, 0 killed), besides check 5. The new code passed check 2 in its one run. It comes and goes: Coder 4 had one pass and one fail on 14ab78a70 (reports/vehicle/veh2/1_ENGINE_HEAT.md on coder4/veh-1). I will run it five times on each code.
- Swarm check 5 (the wall row) already has a corrected check in 3e588dec8 on survival/one-1, test code only. It is not on this branch, so it still fails here.

## FreeClimb (Coder 6): real faults, small; 8 lines
| Line | Since | How |
|---|---|---|
| face 90, run at it, S down: hand off 0.60 s | at or before 2309edeb3 (B24, 12-23 06:30) | run |
| 50 rock, jump 0.75 m: hand off 0.92 s | 4c93a9647 (B26 WIP, 12-23 06:46) or the merge just before it, 4c2d9d51f; not in 86a1465b9 (B25) | run |
| face 90, top, down, up again: 0.62 s | a69dfb904 (B28, 07:38); not in 5587b9d62 (B27) | run |
| faces 65, 75 + 1 m gap, 85, the same way: 0.62-0.63 s | 219e5ff20 (B31, 09:20); not in 0df5a8045 (B30) | run |
| 55 and 60 rock: body step | at or before 7da69ec38 (B18) | read |

## MixPlay (Coder 5): real faults, small, in the climb clips and their blends; 11 lines
Last pass found: 257e01fe1 (ANIM-1l, 12-20), from its commit text.
| Line | Since | How |
|---|---|---|
| wall up, foot 3.5 cm | 44a3ae6c8 (ANIM-1m, 12-22 01:05) | read |
| climb down, foot slides 8 cm | 5c0923bf4 (ANIM-1o) | read |
| to top 3.9 cm, free hang 4.1 cm | 52158a8db (ANIM-1q) | read |
| drop to free hang, foot 5.7 cm and left toe | at or before d6c35f49e (ANIM-2c); likely 944d82f73 (ANIM-2b) | run / read |
| drop 2.53 m, right hand after the out | at or before d6c35f49e (26 cm then, 19.5 cm now) | run |
| climb down, foot jumps 3.6 cm | after d6c35f49e, by 8c8b0f44a (ANIM-2f2) | run |
| climb low b, foot 3.6 cm | 41c84cb20 (ANIM-3 mantle, 12-22 22:26); not in 0cfe713f3 | run |
| climb hop, hand 12.4 cm and foot 3.7 cm | 84d9839b3 (ANIM-3 low step, 22:38); not in 41c84cb20 | run |

Coder 5's own list of the FreeClimb and MixPlay lines after the join: reports/one1/ONE-1_sha1_red_lines.md on survival/one-1.

## One (Coder 4's gate): 2 lines
- **CLEAR midday fog.** A real fault in the look, in Weather/ code. Since 2352dc6b6 (SNOW-LADDER 1, 12-13 17:19): fog 5-41 m there, 80-650 m in the commit before it. Run. Cause (read): Weather/Look/SnowIntensity.cs sets the fog from its own snow ladder and has no exception for a clear sky.
  - Where (read, not measured): that line works only while no weather sim is live, and nothing in the project ever sets one live. So it works in every scene with a OneRig: One, Loop, Siege, Swarm, Night1, Fire, Cold1, Hold and the Loop test scenes. Survival_Playground has no OneRig in its scene file.
  - In the world the director plays (Survival_Loop) the day is always the snowfall kind, so a clear midday comes only with the debug key (Alt+8). The one clear time there is dusk, about 3 minutes, meant to be "calm, clear air so the far light is seen". There the ladder asks for 45 m by night at no snow, where the clear weather itself says 80-650 m; the night look then blends in its own fog and takes over when it is full. How much of the fault shows at dusk I have not measured.
- **Drift window, slowest 1% of frames under 2 ms.** The gate passed narrowly on this laptop at the start and has failed since. Run, one try each: 1.91 ms (913568d07, pass), 2.11 (42363cd1f, 12-11 05:00, fail), 3.57 (1be71ff85, 12-11 09:45), 3.2-3.8 in all five later commits I ran, 3.10-3.37 now. So the large step came in the morning of 12-11, between 42363cd1f and 1be71ff85: the PERF-1 commits are in that window. I did not run each of them. The drift checks its clock only between pieces of work (read), so it can pass its 1.5 ms budget by one piece.

## Loop (Coder 4's gate): 3 old checks, 4 faults open, 1 time limit
Old checks, the game was changed on purpose (all read):
- "Hands only", finds 3 matches: 11d519a14 (CAMP-ANYWHERE-1, my code) starts him with 3.
- Cobbles in the open, 0: 7abc8ed3c (WOOD-PLENTY-1) set them to none. The commit says "director 12-17, via the Lead" and lists these numbers under "Lead order"; the asset is mine.
- Far ridges in fog, 100%: ccbab9943 (FAR-1, the director's decision, Coder 4) closes the fog there.

Open:
- Twig and stick 4 cm under the snow top (limit 3): passed at 7843e887e by its commit text; first failing commit not found.
- Soft rim 27 of 31 cm (limit 80%): 22 of 33 at be180724a; commit not found.
- Catch [-110]: F on the tree's end does not take it to drag. A grab fault, apart from the fire: that bearing never got to the test of catching.
- Catch, the other two bearings: dragged in and let go, not lit in 120 s. Together the gate counts 0 of 3. Called a known weak spot from the start (ecc1fd6ef: 1-2 of 3); when it became 0 is not found.
- The gate also reaches its own 1500 s limit.

## What I would do (for the Lead to decide)
1. Coder 4 updates the three old Loop checks.
2. The owner of Weather/ gives the snow ladder a clear-sky exception.
3. The climb and mix lines go to Coders 6 and 5 with the commits above.
