# VEH-1: four test vehicles, the sledge, and the ground redraw

Coder 4, 12-24. Branch `coder4/veh-1`. Gaps first. Every number names the commit it was measured on.

## What is not good

**Towing**
1. The hauler stops after 23 m on 12 degrees and the truck after 32 m with the sledge.
   - Hauler: it can push 1500 N and the slope, the snow and the sledge ask 1922 N (`4e54d2746`).
   - Truck: it has no grip for 43.4 of 45 s (`a9ee86ea0`, `tow.txt`). On `4e54d2746` it stopped after 24 m.
   - The cause is the vehicles' numbers, not the hitch. The hitch was never more than 4.1 cm apart.
   - The hauler is the one meant for towing. This needs a decision: about 2530 N and grip 0.9 for the hauler, or the load on the sledge made lighter, or accept it. I changed nothing.
2. The scout and the crawler tow over the same land for 45 s without a stop.

**Slopes** (`4e54d2746`, without the sledge)
3. The truck does not get up 15 or 16 degrees of loose snow. It gets 11 to 12 m of 29.
4. Only the crawler and the truck get up 25 degrees packed. Only the crawler gets up 25 degrees loose. Nothing gets up 35.

**Frame time**
5. Parts do not lower the worst frame at 60 cm (`4799d7679`, `pair.txt`): 69.3, 65.9 and 53.3 ms with parts; 35.7, 38.8 and 95.4 before.
   - Spreading the marks over frames gives 38.2, 39.9 and 21.9. That is on by default.
   - Spreading does not make the work less. The mean stays about as before.
6. One frame of 437.9 ms is not explained (375.9 ms of it counted as snow work) (`4799d7679`, 30 cm, part 3).
7. One frame of 272.9 ms is not explained either (`d455cb8d0`, Play 2, 60 cm, ruts only). The panel showed it as 82.1.
8. It happens on the last commit too: 493.4 ms, 60 cm, ruts only, Play 1 (`4e54d2746`). The most snow work in one frame of that run was 371.0 ms.
   - In Play 2 a frame of 440.8 ms came with no snow marks at all. The game's own work in it was 3.8 ms. So stops of this size happen without the snow.
   - Other Unity programs were running. That makes a stop by the PC the likely cause of all four. I have not proved it for the three that count snow work.
9. All frame times come from a busy PC. A quiet run is still owed.

**Not finished**
10. It is not on the one rig yet. He sits in a stand-in crouch, with the old body, without the pack and the HUD. The final sitting pose needs the roof check again.
11. The hulls are Art's grey ones.
12. The truck reaches 13.3 m/s; the plan says 10.
13. Ice does not lower the top speed. It only takes grip away when pulling off and turning.
14. The first 0.25 s after E is logged, not judged: his head may be inside the roof while he climbs in.
15. In the slalom the crawler wedges on a post for 20 s. The bot steers badly there. No person has tried it.
16. A ground shift that is not a whole number of pieces would redraw before the hidden prints are moved. The game shifts only by whole pages, so it does not happen today.

## The ground redraw, which every scene shares

The audit draws each piece again as a whole and compares it with what is on screen.

| World | Commit | Pieces compared | Heights past the limit | Worst height | Allowed there | Worst cover | Allowed there | Squares folded otherwise | of them past the limit |
|---|---|---|---|---|---|---|---|---|---|
| Crash world, he walks 62 m | `8970db18d` | 12214 | 0 | 8.92 mm, 39.8 m away | 13.1 mm | 0.223, 39.8 m away | 0.301 | 52 | **48** |
| Crash world, he walks 377 m | `d056a6759` | 8875 | 0 | 8.94 mm, 76.6 m away | 13.1 mm | 0.223, 39.8 m away | 0.301 | 90 | **57**, worst 76.1 mm, 121.4 m away |
| Siege | `8970db18d` | 11397 | 0 | 27.29 mm, 73.6 m away | 40.1 mm | 0.163, 74.0 m away | 0.551 | 3789 | 0 |
| Siege, again | `8970db18d` | 7606 | 0 | 9.30 mm, 31.9 m away | 20.1 mm | 0.083, 32.1 m away | 0.228 | 1363 | 0 |
| Siege, the older run | `4e54d2746` | 9933 | 0 | 18.05 mm | not saved | 0.126 | not saved | 2212 | not saved |
| Vehicle, two Plays | `4e54d2746` | 821762 | 0 | 0.00 mm | | 0 | | 0 | 0 |
| Climb | `4e54d2746` | 328397 | 0 | 0.00 mm | | 0 | | 0 | 0 |

`8970db18d` is `4e54d2746` with a fuller audit. Only the audit's own code changed.

**Not good:** in the crash world 48 folded squares are past the limit. The worst middle is 44.8 mm off, 20.4 m from him, where 13.1 mm is allowed. On the 377 m walk it is 57 squares, the worst 76.1 mm off, 121.4 m from him.
- Their corners are all within the limit. Only the fold differs, so there is no hole.
- The rule that decides when to redraw looks at corners only. It is the same rule as on `c48cb579a`, before VEH-1, so I expect the old way to do the same. I read that in the code; the audit cannot measure the old way.
- I did not fix it.

**Does the part redraw change how he walks?** I checked, because the first real walk was only 62 m.
- 160 s walks: 62, 326, 17 and 377 m with parts; 377, 377, 377 and 194 m the old way.
- 50 s walks, eight each: six of eight went the full 109 m with parts, seven of eight the old way.
- He freezes on open snow with W held in two of those eight with parts and one of eight the old way. It happens both ways, so parts are not the only cause. Whether it is the bot's keys or the game is **not known**.
- **On `14ab78a70`, the game before VEH-1, he stops dead too:** 4 of 16 walks came short (33, 37, 42 and 83 m), the other twelve went the full 109 m. So VEH-1 did not bring the freeze. The cause is still not known. "The old way" above is a switch inside the new code.
- One of two more audited walks went 377 m, on `d056a6759`: 0 heights past the limit. The other stopped after 9 m.
- The sample is small. It cannot rule out that parts make it a little more frequent.
- The ground he stands on was at most 20 mm off the snow data, the same both ways (1728 points each).

What the audit's numbers mean:
- **Height.** How far a point on screen is from where a fresh whole redraw puts it. Allowed: 3 mm near him, growing to 30 mm where the fog ends, plus 10 mm for snow that drifts and is not marked yet.
- **Quads split otherwise.** A small ground square is two triangles. The fold can run along either diagonal. When it runs along the other one, the middle of the square sits a little higher or lower. It is too much when that middle is off by more than the height limit at that distance.
- **Cover.** How white a point is, 0 to 1. Allowed: 0.05 near him, growing to 0.5 in the fog, plus what 10 mm of drift does to it. More than that near him would be a visible pale or dark patch.

Other proof, all on `4e54d2746`:
- Pictures, part against whole, three scenes: 2 of 255 different at most (`final/looks.txt`).
- Core tests: 88 of 88, with the 1 km jump (`final/tests.txt`). Without the fix the jump tests fail.
- Dig gate: passed. Its first Play compared 1727 pieces. Its second Play redrew nothing, so its 0 is no proof.

## The gates

| Gate | Result | Saved in `final/` |
|---|---|---|
| Vehicle, all of it, two Plays | passed, 5345 s | `vehicle.txt` |
| Siege, in a window | passed: core taken, escaped in 44 s, 0 deaths. **Later runs mostly failed**, see below | `siege.txt` |
| Dig | passed | `dig3.txt` |
| Core tests | 88 of 88 | `tests.txt` |
| Climb | **failed, 8 lines** | `climb.txt` |

All on `4e54d2746`.

The siege gate on `8970db18d`: 1 of 5 passed with parts, 1 of 3 the old way (`walk.txt`). Every failure is the same line: the bot dies on the run home, 35 m from the sleeper. The Checker found the same death at 35 m before this work: 2 of 4 passed on `97ec2849f` and on `219e5ff20` (`reports/raid-fix-1/GATES.md`). So this gate is not a safe yes or no for anybody today.

The 8 climb lines are the same, word for word, as on `c48cb579a`, before VEH-1. They are old faults: a hand off the rock for 0.6 to 0.9 s, and the body's step jumping 26 to 29 cm at the top of 55 and 60 degrees. I did not fix them.

## For whoever joins this

Touched in `Core/GroundChunks.cs`: PartRebuilds, Box, touched, whole, Grow, Kept, KeptOf, Keep, Drop, LookNow, CompareKept, MarkBox, SetCollideOnFirm, Touch, Hide, OnShifted, OnRegionChanged, Edge, OwnMoved, Moved, Recheck, Remember, OnCellChanged, Mark, Rebuild, HideIn, TrianglesInto, ApplyTo, FillPart, Clear.
The old way is one switch: `GroundChunks.WholePieces`, or start with `GROUND_OLD=1`. The audit: `GROUND_AUDIT=<file>`.
