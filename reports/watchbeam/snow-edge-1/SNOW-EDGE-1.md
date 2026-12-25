# SNOW-EDGE-1: the two snow fixes from LOAD-1, and a limit on the loading time

Coder 2, 2026-12-25. Branch `survival/snow-edge-1`, cut from survival/foot-prints-1 @ 4d639d942 (129d2f449 is underneath). Not merged anywhere. All numbers from this laptop, in the editor. The Checker passed fixes 1 and 2 with three notes; they are mended here. The speed and the limit passed too, with notes, at 8275a3a32. New since then: smooth frames after a load (e383e694a), passed by the Checker at 0e64df285 with three notes, mended here.

## Weak points first

1. **"No frame over 25 ms after a load" is not reached.** With no raid at all, 2 to 5 % of the frames from 1 to 10 s after a load are already over 25 ms, and the worst in the first second is 54 to 66 ms. With raids by day it is now 3 to 10 % (16 raids were 33 to 34 %).
2. **Walking off at night is the weakest case:** with the tracks of 16 raids, 31 % of the frames from 1 to 10 s are over 25 ms (67 % before), the middle one 21 to 23 ms. I have no night run without tracks, so I cannot say how much of it is the snow. **After 10 s it is worse than before:** the slow frames go on for the whole 25 s measured, where they used to thin out.

   | night, walks off: frames over 25 ms | before | now, two runs |
   |---|---|---|
   | 0 to 1 s | 100 % | 41, 39 % |
   | 1 to 3 s | 100 % | 23, 18 % |
   | 3 to 6 s | 100 % | 31, 30 % |
   | 6 to 10 s | 37 % | 36, 39 % |
   | **10 to 15 s** | **9 %** | **29, 23 %** |
   | **15 to 25 s** | **6 %** | **14, 13 %** |
   | all 25 s | 25 % | 24, 22 % |

   So over the 25 s the slow frames are nearly as many as before. They are spread out, not gone.

   Standing still at night is also worse after 10 s (10 to 15 s: 4 % before, 10 and 9 % now; 15 to 25 s: 3 % before, 8 and 7 % now), but much better over all 25 s (22 % before, 9 and 8 % now).
3. **The first second still has single long frames:** worst 54 to 95 ms with raids by day, 55 to 67 ms at night (65 to 170 ms before). The highest three are 95 ms (8 raids, walking off), 89 ms (4 raids) and 73 ms (8 raids); with no raid 54 to 66 ms.
4. **The picture stands longer after the key, and "under 3 s" is no longer kept by day:** 8 raids 3.0 to 3.1 s, 16 raids 3.1 to 3.2 s, about 0.2 s more than the good runs before. All pieces within 60 m all round are now drawn at once, not only those he sees: 5,850 with 16 raids, not 4,100. That is what stops the 900-piece frame when he turns or walks. `LoadSeeM` is the number to lower if the time matters more.
5. **Far tracks come much later than the 8 s you accepted:** 16 raids by day about 20 s after the load, 8 raids 4 to 7 s, standing or walking. In the loads with the test's own look on, which makes every frame slower, it was longer: 8 raids up to 12.8 s, 16 raids 55 s when he runs off at 5 m/s, and more than 60 s (the test stops there) when he stands or turns. At night some still wait after 25 s; the night fog hides them. Until then the plain ground stands there, not a slab. In the held picture 399 and 585 of 921,600 pixels change with 16 raids (from 12 m higher 573 and 768; one place and one direction).
6. The 60 m, 3 ms, 2 ms and 21 ms are my choices, tried on this laptop only.
7. **Saves from before fix 2 still load, but their soft edges stay lost.** Old prints come back as trail, as they did. Nothing can tell afterwards which were edges. Tested by taking the mark out of a saved page, not with an old save file.
8. **Fix 1, the limit and the smooth frames work only for the crash world's way of loading** (the ground window's load). The older small-valley load (`OneSave.Read`) does not announce a load, so it draws as before.
9. **Walking back to old tracks is not changed.** Measured on the old code only. The pieces wait 5 to 13 s, but the tracks are 190 m or more away by then. Nearer than 150 m the longest wait was 0.8 s, and those pieces can be fresh snowfall as well as old tracks.
10. The loading run ends PASSED or FAILED (slabs in view, pieces nearer than 58 m missing). It does not fail on the time or on slow frames.
11. Not run: a build, and the join with survival/sleeper-1 or the map.

## Fix 2: the soft edge keeps its mark (230677aa5)

A footprint has a soft edge that is drawn but is not trail. The mark for it was not kept with the land. When the land left and came back, or a save was loaded, the edge counted as trodden path.

| | before | after |
|---|---|---|
| Old code, he walks off until the land has left, and back, day | 75 | 5 |
| The same, night | 33 | 0 |
| Old code, trail gate: land gone and back / save and load | 25 | 0 / 0 |
| **With the fix**, trail gate: land gone and back / save and load | 25 | **25 / 25** |
| **With the fix**, save and load, day / night | 72 / 101 | **72 / 101** |

- On the old code the stored depth was the same at every point; only the mark was lost. The 5 left by day are new edges, made on his way back (pressed points rose from 135 to 141).
- With the fix 0 of 90,601 points read another depth after a load.
- `TrailWorldGate` (Coder 5's): its two soft-edge lines were notes that could not go red. They are real checks now. On the old code the gate fails on exactly these two lines (`trail_old_red.txt`), with the fix it passes (`trail_both.txt`).
- New unit test `WatchBeam/Tests/SnowEdgeSaveTests.cs`: one print and a path walked four times, each through a save and through land that leaves, and a page without the mark. 147 of 147 pass (Core, Move and this; `unit_tests.txt`). **It should move later into `Core/Tests/WindowShiftTests.cs`.**

## Fix 1: after a load every snow piece is drawn in the loading frame (757d421aa)

The limit below replaces the way this is done. These numbers are fix 1 alone, before it.

From the key until every trodden piece is drawn:

| tracks in the save | pieces | without fix 1 | with fix 1 |
|---|---|---|---|
| no raid, day | 28 | 2.2 s | 2.1 to 2.3 s |
| four raids, day | 4,400 | 18.3 to 18.7 s | **3.8 s** |
| those four raids' tracks, later at night | 6,000 | 32.1 s | **4.1 to 4.3 s** |
| four more raids at night | 7,300 / 6,600 | 56.8 s | **4.9 s** |

- One frame after the load 0 pieces wait, in all 20 loads. Before, up to 7,011 did.
- In the timing file the third row is called "night, no raid". The day's tracks were still there, so that name is wrong.
- The 57 s is longer than the 22 to 23 s in LOAD-1.md, because this run carries the day's tracks into the night.
- The last row's two runs did not have the same number of pieces (7,288 and 6,627).

`load_day_before_and_first_picture.jpg`: top, before the save; bottom, **the first picture drawn after the load** (about 1.8 s after the load call returns; this page wrongly said 1 s after the load). Day, snowfall, after four raids of 80 machines sent by the test.

**Four dead trees are missing in that lower picture.** They are not lost: `cap_trees_before_first_3s.jpg` shows the same view before the save, in the first picture (trees missing) and 3 s later (all back). The trees are put back over some frames after a load (TerrainTrees, not my file, not changed).

## Speed: a snow piece is worked out faster (3edb91436)

0.364 ms a piece before, 0.111 ms now. 4,095 test pieces, 465,300 points: every number of the meshes is the same (`speed_same_pieces.txt`).

## The limit: near pieces in the loading frame, far ones after it (270daa347)

- Within 60 m, all he sees is drawn in the loading frame, and all within 20 m round him. What the night fog hides wholly counts as not seen.
- If he turns, near pieces that come into view are drawn before that picture is shown.
- Farther off, the ground is not dropped until its pieces are ready.
- The rest come at 8 ms a frame, nearest first.

How long the picture stands, from the key, three loads in each run (stands still twice, turns once round):

| tracks in the save | pieces | run 1 | run 2 | run 3 | drawn in the loading frame |
|---|---|---|---|---|---|
| no raid, day | 28 | 2.1 to 2.2 s | 2.2 to 3.2 s | 2.1 to 2.2 s | 28 |
| 4 raids, day | 4,400 | 2.4 to 2.5 s | 2.9 to 3.4 s | 2.4 to 2.5 s | 2,200 |
| **8 raids, day** | 7,600 | **2.8 to 2.9 s** | **3.4 to 3.7 s** | **2.8 to 2.9 s** | 4,100 |
| **16 raids, day** | 14,400 | **2.9 to 3.0 s** | **3.0 to 3.3 s** | **2.9 to 3.0 s** | 4,100 |
| the 16 raids' tracks, night | 16,000 | 3.0 to 3.4 s | 2.6 to 2.7 s | 2.5 to 2.6 s | 1,200 |

- **It stops growing:** 16 raids have twice the pieces of 8, and the same number is drawn in the loading frame, because only so many fit within 60 m.
- Run 1 is from before the night fog counted, so its night row is older code. Runs 2 and 3 are the code as committed.
- Slabs in view 0, and pieces missing nearer than 58 m 0, in every picture of every load. The old way in the same runs: up to 10,092 slabs in view by day.
- Time stopped at the first picture, then every piece drawn, and the two compared (pixels that differ by more than 6 of 255, run 3): 4 raids 74, 8 raids 173, 16 raids 588, night 0. The old way: 3,500, 7,480, 8,238, 159. So the check can see a fault. The same moment drawn twice is the same picture in every case but one: in the 588 picture it already differs by 118.
- `cap_16_raids_old_first_whole.jpg`: top, the old way's first picture, with slabs; middle, the first picture now; bottom, every piece drawn. Day, the weather as it was, tracks from raids sent by the test.
- Trail gate passes (soft edges 25 / 25 / 25, `trail_cap.txt`), 147 of 147 unit tests.

## Smooth frames after a load (e383e694a)

This replaces the first, second and fourth point of the list above.

What made the frames slow, measured part by part:

- **Up to 90 ms in one frame: the graphics card.** A new piece went to the card only when it was first seen, so thousands went in the frame he first turned or walked. Now each goes when it is drawn, the near ones in the loading frame.
- **Up to 950 pieces drawn in one frame** when the view changed just after the load. Now all within 60 m round him is drawn in the loading frame, seen or not.
- **8 ms a frame for the far pieces**, with the joining into sheets (up to 6 ms) and the redrawing of the ground on top. Now 3 ms at most, less after a slow frame, and the joining gets another frame. The search for tiles to join goes on over several frames.
- A far piece he walks up to does not wait: it gets a share of the time, however slow the frames are. My first version lacked this and failed the test (pieces missing nearer than 58 m when he ran off at 5 m/s).

Frames after a load. "Before" is one run of the code at f6069ff13 with the same measuring; "now" is two runs of the committed code. Walking off is 3 m/s from the first frame.

| | worst in the first second, before | now | over 25 ms from 1 to 10 s, before | now | middle frame 1 to 3 s, before | now |
|---|---|---|---|---|---|---|
| no raid, stands | 57 ms | 66, 54 | 2 % | 4, 2 % | 13 ms | 15, 14 |
| no raid, walks off | 61 ms | 64, 61 | 2 % | 5, 4 % | 15 ms | 16, 16 |
| 4 raids, stands | 65 ms | 89, 72 | 5 % | 7, 3 % | 20 ms | 21, 17 |
| 4 raids, walks off | 154 ms | 70, 69 | 6 % | 8, 4 % | 22 ms | 22, 19 |
| 8 raids, stands | 144 ms | 56, 73 | 6 % | 3, 3 % | 24 ms | 20, 19 |
| 8 raids, walks off | 170 ms | 57, 95 | 7 % | 6, 7 % | 21 ms | 22, 22 |
| **16 raids, stands** | 157 ms | 54, 68 | **34 %** | **4, 6 %** | 34 ms | 19, 20 |
| **16 raids, walks off** | 162 ms | 59, 58 | **33 %** | **10, 8 %** | 33 ms | 24, 21 |
| **night, 16 raids' tracks, stands** | 70 ms | 55, 61 | **72 %** | **7, 8 %** | 29 ms | 18, 18 |
| **night, walks off** | 70 ms | 67, 63 | **67 %** | **31, 31 %** | 30 ms | 22, 21 |

With 4 raids it is no better than before, except the worst frame when he walks off. With 8 raids, walking off, the share of slow frames is no better either (7 % before, 6 and 7 % now); only its worst frame is shorter.

The lines "a worst one" in the logs name the parts of the frame beside it: the length and the parts are one frame apart. The lengths, the shares and the averages are right.

How long the picture stands (stands still twice, turns once round, goes off at 5 m/s):

| tracks in the save | run 1 | run 2 | drawn in the loading frame |
|---|---|---|---|
| 4 raids, day | 2.8 to 2.9 s | 2.7 to 2.8 s | 4,250 |
| 8 raids, day | 3.0 to 3.1 s | 3.0 to 3.1 s | 5,700 |
| 16 raids, day | 3.1 to 3.2 s | 3.1 to 3.2 s | 5,850 |
| the 16 raids' tracks, night | 2.6 to 2.8 s | 2.7 to 2.8 s | 2,550 |

- In every picture of every load, also running off at 5 m/s: slabs in view 0, missing nearer than 58 m 0. The old way in the same runs shows up to about 10,000 slabs.
- The frame times that stand in the `NEARLOAD` lines are higher (up to 137 ms): there the test looks at every waiting piece in every picture. Judge frames by the `FRAMES` lines.
- `spread_16_raids_old_first_whole.jpg`: top, the old way's first picture, with slabs; middle, the first picture now; bottom, every piece drawn. What comes late is the fine lines on the far hilltop. Day, the weather as it was, tracks from raids sent by the test.
- 147 of 147 unit tests, trail gate passes (soft edges 24 / 24 / 24, `trail_spread.txt`), compile clean.

## Taking one without the other

- The smooth frames are the top code commit and come out alone. The lines below about the limit are from before it.

- The limit comes out once the smooth frames are out.
- The speed commit comes out alone without a clash; compiled without it before the smooth frames, 0 errors (`compiles.txt`), not since, and not run in the game.
- Fix 2 comes out without a clash; not compiled again since the limit.
- **Fix 1 can no longer come out alone:** the limit replaces its lines, so take the smooth frames and the limit out first. That fix 1 alone compiles was checked earlier, but I kept no log of it.

## Files

`Core/SnowPrints.cs` and `Core/PrintSheets.cs` (your grant). `Loop/Editor/TrailWorldGate.cs` (two lines). `WatchBeam/Tests/` new. `WatchBeam/Editor/WatchBeamTools.cs`: `LoadTimesAndQuit`, the timing run; `BackAndQuit` is the walk away and back. Logs of the three runs: `cap_run1_before_night_change.txt`, `cap_run2.txt`, `cap_run3.txt`. The smooth frames: `frames_before.txt`, `spread_run1.txt`, `spread_run2.txt`.
