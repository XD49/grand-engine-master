# SNOW-EDGE-2: the slow frames after a load that are not the snow

Coder 2, 2026-12-25. Branch `survival/snow-edge-2`, cut from survival/snow-plate-1 @ 4ba53a4e1. Not merged anywhere. All from this laptop.

**Corrected after the Checker's notes (PASS WITH NOTES at f59f494db):** the "25 shaders", the first build's log, the check files, the error in the build, the walking speed, the late trees. The build itself is mended on `survival/build-1` (f592ded9f, `reports/watchbeam/build-1/BUILD-1.md`).

## Weak points first

1. **The game does not work in a normal build.** The first test build had no gun and an error every frame. Unity leaves a shader out of a build when no asset uses it, and the editor never shows this. **I wrote that 25 shaders were missing. That was wrong:** it was the number of names the code asks for. Asked in a build made the old way on `survival/build-1`, **2 of 24 names were missing** (URP Particles/Simple Lit, URP Unlit), and with them keyword sets, the wood's variants, bloom and fog. The first build's log is `build_first_broken.txt` (98,186 exceptions); I took no picture of it, `1_old_way.jpg` in build-1 shows the same fault. **Not mended on this branch:** I added the shaders for the test build only. The build numbers below are from that build.
2. **The tree mend does not make fewer slow frames.** It takes away one long frame and the missing trees. In the first second there are as many frames over 25 ms as before (no raids: 8, 6, 11 before, 15, 5, 5 now).
3. **The trees while he runs: no difference shown.** 210 m at a run, frames over 25 ms: before 16.4, 9.2, 10.1, 8.2 %; now 9.4, 8.8, 9.1, 12.4 %.
4. **The two slow things that remain in most long frames are the fire's.** I changed nothing there; my proposal is below and needs your yes.
5. The editor's night numbers move more from run to run than the limits I compared. They cannot rank the limits.
6. The build is a development build at 1280x720 without waiting for the screen, two loads for each line, one save with 16 raids. A shipping build at the director's size was not measured.
7. One unit test is red, also alone: `ForestStandTests.CostOfABurningStand`, 0.30 ms against a limit of 0.20. It times the forest fire model, which this branch does not touch. 266 of 267 pass (`checks.txt`). I did not run it on the branch underneath.
8. **All the wood is probably not drawn, or drawn wrong, in a build.** The test build prints "Trying to render a BatchRendererGroup ... Missing DOTS_INSTANCING_ON variant". `FireScene/WoodDraw.cs` is the only code of ours that draws that way, and it carries a note about this for the first player build: the project setting "BatchRendererGroup variants" must be kept. I read that, I did not look at wood in the build. The build times may be a little too good because of it. `build.jpg` shows the red error on the screen.
9. **The walk in the build is not the walk in the editor.** In the build the probe sets his place each frame at 4.5 m/s; in the editor he walks at 3 m/s. The build's is the harder one, but the two must not be compared.
10. **On a run, trees can now come later than before.** Up to 11 tree cells waited during the 210 m, none at the end; the old way never waited (`trees.txt`). **Nobody looked whether a late tree can be seen.** Trees stand up to 300 m from him.
11. **The trees were tested on one seed and at one place.** The two dear cells are at that place, so the times hold for it only.

## In a build

Frames over 25 ms, and the longest. Two loads added together.

| | first second | 1 to 10 s | 10 to 25 s | middle frame |
|---|---|---|---|---|
| day, no raids, stands | 3 of 170, 34 ms | **0 of 1839**, 21 ms | 0 of 2929, 23 ms | 10 ms |
| day, no raids, walks | 2 of 156, 27 ms | 6 of 1647, 31 ms | 13 of 2583, 50 ms | 11 ms |
| day, 16 raids, stands | 10 of 107, 40 ms | 21 of 1199 (1.8 %), 39 ms | 3 of 3292, 28 ms | 10 ms |
| day, 16 raids, walks | 8 of 119, 34 ms | 9 of 1524, 31 ms | 7 of 3415, 44 ms | 9 ms |
| night, no tracks, stands | 4 of 146, 40 ms | **0 of 1606**, 22 ms | 0 of 2634, 23 ms | 11 ms |
| night, no tracks, walks | 5 of 144, 33 ms | 6 of 1528, 32 ms | 7 of 2524, 30 ms | 11 ms |
| night, 16 raids, stands | 12 of 104, 36 ms | 12 of 1193 (1.0 %), 33 ms | 11 of 2705, 66 ms once | 12 ms |
| night, 16 raids, walks | 4 of 124, 31 ms | 26 of 1182 (2.2 %), 42 ms | 22 of 2511 (0.9 %), 44 ms | 12 ms |

- So most of what I reported from the editor (2 to 5 % without raids, up to 31 % at night) is not there in a build. The snow's own share at night, walking, 1 to 10 s, is the difference between 0.4 and 2.2 %.
- The picture stands 2.0 to 2.2 s at a load without raids, 2.5 to 3.1 s with 16.
- The first frame after the load is counted here from the game's own clock. With the recorder on, the whole frame is 58 to 75 ms.

`build.jpg` is a frame from it. `build.txt` has every line.

## What the slow frames are, by name

From Unity's own recorder, in the build (`build_by_name.txt`) and the editor (`frames_by_name.txt`):

| when | what | ms |
|---|---|---|
| first frame after the load | the fire's Update (not its lights and flames, as this page first said: a load keeps those; see FIRE-LOAD-1 on survival/fire-load-1) | 19 to 24, and 5 to 10 for adding components |
| | the far land | 7 to 10 |
| | the skirts of the ground | 2 |
| 0.1 s, with raids | waiting for the graphics card | up to 32 |
| often at 2, 4, 6 and 8 s | the fire's Update | 9 to 17, sometimes 3 to 5 more for memory clean-up |
| 1 to 10 s | new ground pieces and their colliders | 3 to 8 |
| now and then, night, walking | `SnowRig.Update` (not looked into) | 18 to 20 |
| 0.2 s, before the mend | the trees | 35 to 42 (editor) |

The trees no longer appear.

## The trees: mended (84017f13b)

- **Cause:** of 289 tree cells, one takes 17 to 18 ms and one 2.5 ms; all the others together about 4 ms. They ask whether there is water within 2 m, and the question was asked twice.
- **Now:** each cell is asked once and remembered. On a load all cells are laid inside the loading frame, before the first picture. On a walk they are asked in the background and laid nearest first, 3 trees a frame.
- **First picture after a load:** 12 of 12 trees in view; before, 9 of 12 (`trees_first_picture.jpg`; look at the left).
- **Longest frame in the first 2 s, editor, three loads each:** no raids 55, 60, 70 ms before, 46, 31, 37 now. 16 raids 60, 64, 63 before, 43, 53, 46 now.
- The same 73 trees, none missing, none moved.
- It costs 5.5 to 7.8 ms inside the loading frame. The first load of a session, with nothing remembered, takes longer, up to about 25 ms.
- `OldWay` on `TerrainTrees` lays them the old way, for comparing only.

## The fire: timed, nothing changed

Editor, `fire.txt`. The model steps ten times a second.

| | save with no raids: 96 pieces, 10 fires | save with 16 raids: 67 pieces, 2 fires |
|---|---|---|
| frame without a step | 2.2 ms | 1.1 ms |
| frame with a step | 6.9 ms | 2.4 ms |
| of the step: heat from piece to piece | 3.2 | 0.3 |
| **every 2 s after a load: wind rays** | **28 places in one frame, 3.8 to 6.9 ms** | **29 to 31 places in one frame, 4.2 to 7.8 ms** |

**Cause of the 2 s beat:** `GridWoodSnow.RayCached` keeps the wind shelter of each square metre for 2 s. A load asks all of them in the same step, so they all run out together, again and again. Without a load before it they are partly spread, but one step still took 13 ms for 18 places.

**What I would do, first one first:**

1. **Spread the wind rays.** Renew a few places each step before they run out, so none is ever older than 2 s, as now. The work is the same. **The result is not exactly the same:** a place would be read at another moment within its 2 s, so when the wind turns or a wall goes up it is noticed at a slightly different time. With steady wind and walls it is equal. I would prove that by running both side by side on one save and comparing the wood and the "lasts the night" answer.
2. **Leave the heat step alone for now.** Spreading it over frames needs a frozen copy of the wood, and he can move wood in between. That is more risk than its 3 ms is worth.
3. The first frame after a load (19 to 24 ms) is the fire building its objects. It could be done inside the loading frame, as with the trees. The picture would then stand that much longer.

FireScene is not my folder. Say yes to 1, 3, both or neither.

## Night, 10 to 25 s: keep the limit at 3 ms

Frames over 25 ms, editor, one run each (`night_limits.txt`). Order of the bands: 0 to 1, 1 to 3, 3 to 6, 6 to 10, 10 to 15, 15 to 25 s.

| | stands | walks |
|---|---|---|
| no tracks at all | 17, 7, 3, 5, 4, 5 % | 33, 10, 6, 8, 10, 9 % |
| 16 raids, 3 ms (first) | 37, 5, 4, 6, 3, 2 | 38, 13, 8, 7, 4, 4 |
| 16 raids, 1.5 ms | 43, 9, 4, 2, 4, 3 | 51, 33, 23, 11, 9, 7 |
| 16 raids, 0.75 ms | 13, 4, 5, 4, 4, 4 | 30, 12, 18, 33, 12, 6 |
| 16 raids, 3 ms (again, last) | 15, 6, 8, 5, 5, 6 | 22, 7, 27, 26, 15, 7 |

- The two runs at 3 ms differ more than the limits do, so no lower limit is shown to be better.
- After 10 s the night without any track is about as slow as with 16 raids. That stretch is not the spread of the far pieces.
- With the lower limits the far tracks were not all laid after 25 s.

## The shaders in a build

The parts of the game that made errors in the first build: the hold marks and the gun (`HoldRig`, `LoopGun`, mine), the flames (`FireView`), the near haze and snow streaks (`SnowIntensity`, `SnowStreaks`) and the night look (`LookTest`). What was really missing is in BUILD-1's page.

**What I proposed** (done since on `survival/build-1`, the second way): put the shaders on the project's "Always Included Shaders" list, or one small asset that refers to them. The second keeps the build smaller. It is a project-wide change, so it is your call who does it. `ProbeBuild` can then check it: it builds, runs and counts the errors. The wood (weak point 8) needs its own setting, also project-wide.

## Smaller things

- `FloorTune` (mine) searched the whole scene about once a second for a siege panel this world does not have. It now stops after three tries. The floor gate passes and its sliders still come up.
- `WorldHud` (Coder 6) and `FireLampShadows` (Coder 3) also search the whole scene about once a second. Small in the build (0.5 ms). Not touched.

## Checks

Compile 0 errors. Trail gate passes (soft edges 25 / 25). Floor gate passes. Load test passes. The lines are in `checks.txt`. Build: 0 errors in the editor's build step. When running: 0 exceptions, **but not 0 errors: the probe counts exceptions only, and the wood's drawing logs an error** (weak point 8). Unit tests 266 of 267, see weak point 7.

## Files

- `Terrain/TerrainTrees.cs` (your grant): one commit.
- `Loop/Siege/FloorTune.cs`: one commit.
- Measuring only: `WatchBeam/Editor/` (`FrameNames`, `PartTimes`, `ProbeBuild`, `WatchBeamTools`) and `WatchBeam/BuildProbe/`, which is compiled only for a test build.
