# SNOW-EDGE-1: the two snow fixes from LOAD-1, and a limit on the loading time

Coder 2, 2026-12-25. Branch `survival/snow-edge-1`, cut from survival/foot-prints-1 @ 4d639d942 (129d2f449 is underneath). Not merged anywhere. All numbers from this laptop, in the editor. The Checker passed fixes 1 and 2 with three notes; they are mended here. The speed and the limit passed too, with notes, at 8275a3a32.

## Weak points first

1. **By day, tracks farther than 60 m still arrive late.** Until a far piece is ready the plain ground stands there, not a slab, and the thin trail appears on it up to 7 to 8 s after the load (16 raids). In the held picture at most 588 of 921,600 pixels change (0.06 %; from a camera 12 m higher 893; one place and one direction in each run), mostly fine lines on a far hillside: `cap_16_raids_old_first_whole.jpg`. So "no piece he can see may arrive late" holds within 60 m, not beyond.
2. **"Under 3 s" held by day in two runs of three.** In run 2, 9 of the 12 day loads stood 3.0 s or longer: 16 raids 3.0 to 3.3 s, 8 raids 3.4 to 3.7 s, two loads with 4 raids 3.4 and 3.0 s, and one with no raid 3.2 s. The drawing takes at most 0.70 s of the loading frame by day; the time over 3 s comes from the load itself, which I did not change: 2.1 to 2.95 s in run 2 against 1.9 to 2.2 s in the others. I do not know why it was slow. With 16 raids the good runs are at 2.85 to 2.97 s, so there is little room.
3. **After the load the frames are slow for a while:** middle 34 to 55 ms standing still, the worst 193 ms, until the last piece is drawn: 1 to 2 s with 4 raids, 2 to 4 s with 8, 7 to 8 s with 16, about 10 s at night. Turning at once: up to 629 pieces in one frame, 83 ms.
4. The 60 m, 20 m and 8 ms are my choices.
5. **Saves from before fix 2 still load, but their soft edges stay lost.** Old prints come back as trail, as they did. Nothing can tell afterwards which were edges. Tested by taking the mark out of a saved page, not with an old save file.
6. **Fix 1 and the limit work only for the crash world's way of loading** (the ground window's load). The older small-valley load (`OneSave.Read`) does not announce a load, so it draws as before.
7. **Walking back to old tracks is not changed.** Measured on the old code only. The pieces wait 5 to 13 s, but the tracks are 190 m or more away by then. Nearer than 150 m the longest wait was 0.8 s, and those pieces can be fresh snowfall as well as old tracks.
8. The loading run now ends PASSED or FAILED (slabs in view, pieces nearer than 58 m missing). It does not fail on the time.
9. Not run: a build, and the join with survival/sleeper-1 or the map.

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

## Taking one without the other

- The limit is the top commit and comes out alone.
- The speed commit comes out alone without a clash; compiled without it, 0 errors (`compiles.txt`), not run in the game.
- Fix 2 comes out without a clash; not compiled again since the limit.
- **Fix 1 can no longer come out alone:** the limit replaces its lines, so take the limit out first. That fix 1 alone compiles was checked earlier, but I kept no log of it.

## Files

`Core/SnowPrints.cs` (your grant). `Loop/Editor/TrailWorldGate.cs` (two lines). `WatchBeam/Tests/` new. `WatchBeam/Editor/WatchBeamTools.cs`: `LoadTimesAndQuit`, the timing run; `BackAndQuit` is the walk away and back. Logs of the three runs: `cap_run1_before_night_change.txt`, `cap_run2.txt`, `cap_run3.txt`.
