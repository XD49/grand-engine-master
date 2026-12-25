# SNOW-EDGE-1: the two snow fixes from LOAD-1

Coder 2, 2026-12-25. Branch `survival/snow-edge-1`, cut from survival/foot-prints-1 @ 4d639d942 (129d2f449 is underneath). Not merged anywhere. All numbers from this laptop, in the editor.

## Weak points first

1. **The load gets longer when there are many tracks, and the picture stands still for that time.** After four raids 2.2 to 3.8 s. With about eight raids' tracks 4.9 s, which is over the 4.1 to 4.6 s you accepted. It grows with the number of trodden pieces: about 0.4 s for each 1,000. There is no upper limit in the code.
2. **Saves from before fix 2 still load, but their soft edges stay lost.** Old prints come back as trail, as they did. Nothing can tell afterwards which were edges. Tested by taking the mark out of a saved page, not with an old save file.
3. **Fix 1 works only for the crash world's way of loading** (the ground window's load). The older small-valley load (`OneSave.Read`) does not announce a load, so it draws as before.
4. **Walking back to old tracks is not changed.** Measured on the old code only. The pieces wait 5 to 13 s, but the tracks are 190 m or more away by then. Nearer than 150 m the longest wait was 0.8 s, and those pieces can be fresh snowfall as well as old tracks.
5. Fix 1 has no gate that can go red. The timing run prints how many pieces still wait one frame after the load, and somebody has to read it.
6. Not run: a build, and the join with survival/sleeper-1 or the map.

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
- New unit test `WatchBeam/Tests/SnowEdgeSaveTests.cs`: one print and a path walked four times, each through a save and through land that leaves, and a page without the mark. 147 of 147 pass (Core, Move and this). **It should move later into `Core/Tests/WindowShiftTests.cs`.**

## Fix 1: after a load every snow piece is drawn in the loading frame (757d421aa)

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

`load_day_before_and_1s_after.jpg`: top, before the save; bottom, 1 s after the load. Day, snowfall, after four raids of 80 machines sent by the test.

## Taking one without the other

Each fix is its own commit. Either one comes out of the branch without a clash. Fix 1 alone also compiles. I did not run fix 1 alone in the game. After the timing runs I moved fix 1's three lines lower in the file so the two do not touch; the code is the same, and compile and unit tests were run again after that.

## Files

`Core/SnowPrints.cs` (your grant). `Loop/Editor/TrailWorldGate.cs` (two lines). `WatchBeam/Tests/` new. `WatchBeam/Editor/WatchBeamTools.cs`: `LoadTimesAndQuit`, the timing run; `BackAndQuit` is the walk away and back.
