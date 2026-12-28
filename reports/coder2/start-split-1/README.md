# START-SPLIT-1: the black start, and what is left of the slow frame
Laptop, in the editor, seed 1, 28 Dec, `survival/lag-mend-1` with B and C on. Report only: nothing in the game is changed.

## Weak points first
- All in the editor, not in a built game. Two starts and two Alt+R restarts in all.
- One start had an extra 4.0 s frame right after the cover rocks were laid (black frame 9 of `plain_facts.txt`). It did not come in the other three. Cause not found.
- The parts inside the land and the crash site are read from the game's own log times and the profiler, not from timers inside the code.

## The black, by part (seconds)
| part | first start | first start, profiler on | Alt+R | Alt+R, profiler on |
|---|---|---|---|---|
| whole black | 46.5 | 45.5 | 37.9 | 40.2 |
| land and scene load (`TerrainOne.Awake`: 18.5 of 20.9, 17.6 of 18.7) | 21.4 | 20.9 | 18.5 | 18.7 |
| hull night: floor, gaps, wood, search places | 5.1 | 5.9 | 4.8 | 5.5 |
| cover rocks | 4.6 | 4.7 | 4.5 | 4.5 |
| crash laid, most of it the two burn scars on the ground | 3.3 | 3.3 | 2.7 | 2.9 |
| the extra seen once, right after the rocks | 4.0 | - | - | - |
| last check before the picture (`CrashWatchRestart`) | 1.6 | 1.6 | 1.8 | 1.7 |
| the rest: many frames of 0.1 to 1.2 s | 6.5 | 9.1 | 5.6 | 6.9 |

Inside the land (first start): valley map 10.2, the rest of the ground 3.2, river surface 2.0, far land 1.3, near ground 0.4.
**The three biggest:** 1. the land, 17 to 18 s, over half of it the valley map; 2. the hull night, 5 to 6 s; 3. the cover rocks, 4.5 to 4.7 s.
The land is made from the seed alone, and Alt+R makes the same land again.

## The frame after B and C
Row 1 and the "next" line come from a run with temporary timers (not committed), the others from the run without them.
Night, about 1,180 pieces of wood. Mean 37 to 41 ms at F3 with the profiler off; its frame below is 43 to 49 ms, so read the parts as shares.
| | ms a frame at F3 |
|---|---|
| 1. The fire's heat step | 5.5 to 6.1 |
| 2. Fixed steps of the wood (`WoodFireRig.FixedUpdate`) | 4.3 to 4.4 |
| 3. Drawing the picture (camera, main thread) | 3.7 to 4.7 |
| 4. Near ground surface (`GroundChunks`) | 2.5 to 2.9 |
| 5. Physics | 2.5 to 2.6 |

Next: showing the fires 2.1, hands 1.8, snow 1.7, aim 1.3, wood drawing 1.2. The editor itself adds 2.8.
All the wood's own work together (1, 2, and the fire's part of "next") is 18 to 20 ms, still the largest share.
