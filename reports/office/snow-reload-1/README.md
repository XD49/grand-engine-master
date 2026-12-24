# OFFICE-SNOW-RELOAD-1: the snow on a page filled by the ground window

Branch `office/snow-reload-1`, cut from `survival/sleeper-1` @ `e8fe272f207489f9d02cc9201f0e4211b46eb08b`. The game-code change was granted by Dopamine Factory for this fault only. The Lead read the cause and said go ahead (12-25).

These runs are bug checks. They say nothing about whether the cold is fair.

Three commits, so that the fix can be taken alone:

1. **the fix:** `Terrain/GroundWindow.cs` and its edit-mode test `Terrain/Tests/PageReturnTests.cs`;
2. **test prints only:** `CrashWatch/Editor/CwProbeSnow.cs` (`-cwSnowTrace`) and `CwProbeWalk.cs` (the core-home walk from office/corehome-1, which the trace rides on);
3. **this report**, with the traces, the stills and the test results.

## Weak points first

- **Three seeds for the field proof, one of them proves nothing.** Seed 1 (two pairs) and seed 3 show the fault on the walk home and its end with the fix; seed 2 never walks over the bare land on the way home. The edit-mode tests cover every point of a whole 512 m window of the loop scene's land, seed 1 only.
- **The test's "the feet read" is the plain rule** (loose + pressed / 0.4 where no fine print is trodden), with the density copied into the test as a number. The Terrain tests cannot reach `MoveBody`. The test compares before with after, so it still holds if the density changes.
- **The clear still pair is staged: he was placed there.** For `stills/pond_placed_*.png` he is put 35 m from a bare patch with the game's own teleport (`Walker.Teleport`), not walked. The walk still (window move 7) shows the bare land only faintly. The counts are the proof; the stills are pictures.
- **Found, not fixed (outside this brief):**
  - the soles leave no fine print the walk can read in the crash world;
  - on a steep terrain face the walk turns into 35 s of free climbing, and the speed number reads 4 to 9 m/s there while he makes about 0.4 m/s (the hill, 293 to 303 m out). Nothing in the crash world that a player sees or hears reads it there, so it is only a wrong reading in our log.
  Both are below.
- **An old save can still bring bare land back (from the code, not run).** A page he changed is saved with its loose and packed snow (`GroundData.Page.Loose/Packed`, kept when `Changed`), and `GroundData.ImportPage` writes them back over the fresh fill. A page he changed while it was bare (without the fix) was saved bare, so it loads bare even with the fix: the fix mends fresh fills, not the snow already saved.

## The cause, with its values

**`GroundWindow.Make` kept each point's snow share (the shore's snow lip) only on the water points of a page that holds some water. Every dry point on such a page got share 0.** FillPage writes born snow = `BornSnow × share` and crust = born snow × `PackedShare`, so those points got **no born snow and no crust**.

- The first fill through `Generate` → `TerrainGen.SetPoint` asks `ValleyMap.WaterLevel` for each point and gets the real share: 1 away from water, less on a shore lip. A load (`Jump`) fills through `Generate` too, so a loaded save was right.
- **Smaller, the same code:** on a page with no water, `m.S` was never made, so a dry shore-lip point got share 1, more snow than its lip.

**What it did, at footstep 82 of the way home (crumb 21 of the way out; crumbs 9 and 15 read the same):**

| when | packedGen (crust) | snowGen (born snow) | pressed by walking | loose | packed | the feet read |
|---|---|---|---|---|---|---|
| start (generator: born 0.350, crust 0.150, crust share 0.429) | 0.150 | 0.350 | 0.000 | 0.200 | 0.150 | 0.20 |
| after his walk out, just before the page leaves | 0.150 | 0.350 | 0.044 | 0.090 | 0.194 | 0.20 |
| right after the page comes back, **without the fix** | **0.000** | **0.000** | **0.194** | 0.090 | 0.194 | **0.58** |
| right after the page comes back, **with the fix** | 0.150 | 0.350 | 0.044 | 0.090 | 0.194 | 0.20 |

- The page stores the packed snow and puts it back correctly (0.194 m). What is lost is the separate crust record (`packedGen`). With the crust's record at 0, all the packed snow counted as his own pressing: 0.09 + 0.194 / 0.4 = 0.58 m.
- Both pairs of runs give these values to the third decimal.

**It is not only on the way back. FillPage also makes every page first reached on foot, and the game's first window comes through it too.** Dry land (no water, not rock) with no born snow, in the whole window:

| when (seed 1, the same walk) | without the fix | with the fix |
|---|---|---|
| start | 48,161 | 3,428 |
| 1 s after window move 1 (out) | 41,106 | 4,043 |
| move 2 / 3 (out) | 17,979 / 17,550 | 3,984 / 3,555 |
| move 4 / 5 (out, at the sleeper) | 30,809 / 30,518 | 4,884 / 4,593 |
| move 6 / 7 / 8 / 9 (home) | 52,563 / 61,134 / 83,170 / 106,297 | 4,884 / 3,555 / 3,984 / 4,043 |

- With the fix, what is left (about 3,400 to 4,900 points of 670,000 to 860,000) is the shore lip's own share at the water's edge. The new test shows FillPage now gives exactly what `Generate` gives there.
- Without the fix, the count grows on the way home: each kept page that comes back adds to the first fill's loss.
- **Coder 3's point (1.5, -135.7)** and 4 points 1 m apart towards the crash: normal at the start and at +5 s in both runs (crust 0.150, born 0.350, loose 0.200, pressed 0, the feet read 0.20). The creep there at the start is not snow. Without the fix, the same fault hit it after its page came back (572 s): base 0/0, the feet read 0.58.
- **Still** (window move 7, on the way home, the nearest bare point 2 m from him): `stills/move7_bare_compare.png`, cut from `stills/before_move7.png` and `stills/after_move7.png`. Without the fix, the ground past the pond, left of the dark dome, is patchier. The difference is faint at this distance.

## The change, file by file

- **`Terrain/GroundWindow.cs`**, `Make()` only:
  - The snow share is kept for every point (dry land too), as `Generate` → `SetPoint` reads it.
  - `m.S` stays null while every share is 1. The first point whose share is not 1 makes it, filled with 1, and every point's share is written from then on.
  - The water arrays (`m.W`, `m.I`) are unchanged.
  - Everything stays local to the page being made (Make runs on worker threads).
  - No numbers changed. GroundData and the save format (`GroundData.Page`, PageVersion 1) are untouched, so old saves load as before.
- **`Terrain/Tests/PageReturnTests.cs`** (new). It runs on the loop scene's own land (`LoopTerrainSettings.asset`, seed 1, the game's 16 × 16-page window). Each check compares, point by point: ground, kind, ice, water, born snow, born crust, loose and packed. The window must hold all three kinds of page: with water, dry with a shore lip, plain dry.
  - `ARefilledPageHasTheFirstFillsBornSnowAndCrust`: every page out of the window and back (FillPage), against the first fill (`Generate`).
  - `AFirstFilledPageIsWhatTheGeneratorGives`: the window moved onto new land (FillPage, first time), against a load at the same place (`Jump` → `Generate`).
  - `AWalkedPageLeavesAndComesBackTheSame`: 4 dry points with a born crust, on a page with water, walked on (0.11 m loose pressed into 0.044 m packed). Loose, packed, pressed by walking and what the feet read must be unchanged after both ways back:
    - walking back (Shift);
    - a save written, the window moved away, the save loaded (`Jump`).

## Test results

Edit-mode tests in `GE.Survival.Core.Tests`, `GE.Survival.Terrain.Tests`, `GE.Survival.Move.Tests` and `GE.Survival.Snow.Tests`, on e8fe272f2:

| | total | passed | failed |
|---|---|---|---|
| without the fix (the new tests added) | 214 | 211 | **3, all of them new** |
| with the fix | 214 | 214 | 0 |

Without the fix:
- **Walked back:** pages with water 88, points that differ 152,566 (first: born snow 0.350 → 0.000). Dry pages with a shore lip 4, points that differ 275 (born snow 0.322 → 0.350). Plain dry pages 164, points that differ 0.
- **First reached on foot:** pages with water 24, points that differ 69,745. Dry pages with a shore lip 4, points that differ 7,494 (born snow 0.197 → 0.350). Plain dry pages 228, points that differ 0.
- **Walked point:** "walked back, point (128, 0): pressed by walking, expected 0.044, but was 0.194".

With the fix, every kind of page differs at 0 points. No old test changed (all 211 pass both times).

## The same walk without the fix and with it

Seed 1, noon, e8fe272f2, the same bot run (`-cw30 -cwHome -cwRun 3 -cwSnowTrace`). Out: 363 m to the sleeper. Home: by his own footsteps, 104 of them. First pair: `reload_e8_*`.

| | without the fix | with the fix |
|---|---|---|
| feet read at footsteps 82 / 88 / 94, on the way out | 0.20 / 0.20 / 0.20 m | 0.20 / 0.20 / 0.20 m |
| feet read there on the way home | **0.58 / 0.58 / 0.58 m** | 0.20 / 0.20 / 0.20 m |
| control, footstep 60 (never out of the window), out / home | 0.20 / 0.20 m | 0.20 / 0.20 m |
| speed at footsteps 82 / 88 / 94 on the way home | 0.70 / 0.66 / 0.43 m/s | 2.12 / 1.72 / 1.44 m/s |
| the last 90 m (footsteps 78 to 104): time, mean speed, mean loose under him | 107 s, 0.70 m/s, 0.55 m | 41 s, 1.82 m/s, 0.20 m |
| crumbs reading 0.45 m or more after their page came back | 16 (crumbs 3 to 23) | 0 |
| map points down by more than 0.1 m, 1 s after window moves 6 / 7 | 130 / 279 | 16 / 28 (his own path) |

The second pair (`reload2_*`, with the new prints) gives the same depths at the same points, and the walk home took 260 s without the fix against 201 s with it. All four runs got home with the core, 0 failed.

**Seeds 2 and 3 (Lead, Dopamine Factory), on e8fe272f2, without and with 129d2f449; depth only.**

| | seed 2 without | seed 2 with | seed 3 without | seed 3 with |
|---|---|---|---|---|
| bare dry land at the start (no born snow; no water, not rock) | 23,337 | 3,832 | 31,717 | 2,399 |
| bare dry land after the window moves, lowest to highest | 35,605 to 67,652 | 3,832 to 10,949 | 45,065 to 145,794 | 2,196 to 3,126 |
| the feet at crumbs 9 / 15 / 21 / 43, out | 0.20 / 0.20 / 0.20 / 0.13 | the same | 0.14 / 0.14 / 0.12 / 0.14 | the same |
| the same crumbs, home | 0.20 / 0.20 / 0.20 / 0.13 | the same | 0.14 / 0.14 / 0.12 / 0.14 | the same |
| home samples reading 0.45 m or more (of all home samples) | 0 of 165, deepest 0.21 | 0 of 164, deepest 0.21 | **91 of 227, deepest 0.58** | 0 of 179, deepest 0.20 |
| home footsteps 70 to 86 of 108 (about 74 to 127 m from the crash) | - | - | **0.52 to 0.58 m**, mostly 0.6 to 0.8 m/s (95 readings, median 0.74, lowest 0.35) | 0.18 to 0.20 m, 0.85 to 3.3 m/s (36 readings, median 1.9) |
| the same stretch on the way out (crumbs 24 to 38) | - | - | 0.20 m | 0.20 m |

- **Seed 2 does not test the fault.** Without the fix, no point he walks home over reads deep: the bare land there lies off his path. So seed 2 proves little about the walk; its bare-land counts still show the fault at the start.
- **Seed 3 tests it and shows the same as seed 1:** a stretch that read 0.20 m on the way out reads 0.52 to 0.58 m on the way home without the fix, and 0.18 to 0.20 m with it. The 4 crumbs read here lie off that stretch, so they read the same both ways.
- All four runs got home with the core, 0 failed. Traces: `traces/seed{2,3}_{before,after}.txt`.

**The pond still pair (Lead), with him placed: `stills/pond_placed_side_by_side.png`.**
- **How:** seed 1, new game at 12:05, e8fe272f2, then the same run with 129d2f449. After 8 s he is placed with the game's own teleport (`Walker.Teleport`) at (-97, 7.5, -308), 35 m from the patch at (-111, -276), on the side away from the pond. Then 12 s of waiting, until the ground window has made no move for 8 s: one move, in both. Then a fixed test camera at (-104.8, 15.1, -290.6) looking at (-115.4, 5.6, -266.8), field of view 55, 1920x1080, no HUD. Clock 12:12 in both. The same place, camera, hour and wait in both. No picture brightened or edited.
- **The data first:** the patch is inside the drawn 128 m (35 m from him). Within 15 m of its middle: 2,822 dry points; without the fix 2,690 have no born snow (mean 0.016 m), with it 0 (mean 0.350 m; loose at the middle 0.200 m). Dry points in view with no born snow: 6,563 → 617.
- **The picture:** without the fix the near field below the pond is flat bare ground, grey against the snow across the water; with the fix it is snow like the rest. 69,662 of 129,600 sampled pixels changed (against 18 in the first try, when the patch was outside the drawn range).
- **Earlier tries, kept for the record:** with him at the start the patch was 189 m out and drawn as far land, so the pair looked the same; a patch within 95 m of the start had only 12 bare points.

## Read, not changed

**The hill, 285 to 312 m out (every 0.5 s, `ODD` lines; runs `hill_after`, `hill2_after` and `hill3_after`, all with the fix):**
- It is the same with and without the fix, so it is not this fault.
- **Readings that stand still there, so not proved:** from 189 to 224 s his slope (28°), fall line (39°) and snow (loose 0.12, packed 0.02) never change while he rises 11 m. They are frozen readings, not the ground he is on.
- **He is on the free climber.** From 188.8 s to 223.8 s `FreeClimber.OnWall` is true (the face angle on the wall, from the free climber's note: 29 to 50° in `hill2_after`, 16 of 70 readings under 40°; 29 to 49° in `hill3_after`, 16 of 70 under 40°, and its `FaceDeg` field 31 to 48°), `Mix.Climbing` is true, the walk rules are off (`FreeClimber.cs:298`, rules "none") and the only holder of his walk's speed share is `MixClimber.climbKey` at 0.00 (`MixClimber.cs:74`). No act, no cold hold, no knock-down, `Held` false.
- **It is no boulder.** Nothing solid but the terrain's own ground is within 2 m at any sample.
- **The climb does not restart (corrected, and run).** In `hill3_after` `FreeClimber.Attaches` reads 1 in all 71 samples on the wall (188.8 to 223.8 s), and `OnWall` stays true: he attaches once. The climb clock (`MixBody.ClimbTime`) reads 0.0 because the free climber hands the body its held climb pose again every frame (`FreeClimber.Place`, the `Mix.Climb(held, ...)` calls), by design. My first reading, "a climb that keeps restarting", was wrong.
- So the hill is 35 s of free climbing up a face of terrain of about 29 to 50° (about a quarter of the readings under 40°) that he walked into holding W. He rises about 11 m, his stamina runs down (11 → 1) and its cap falls from 96 to 82 as he tops out (224.3 s, a moment in the air, then Rubble and frozen soil). Whether a walk into that slope should start a free climb is a design question, not shown to be a fault.
- **The speed number there (Walker.Speed, 4.4 to 8.8 m/s):** `Walker.cs:193` sets it from the CharacterController's last velocity. On the wall his own walk is 0 (flatVel 0.00) and so is the walk's downward push (vy 0.00), so it is not "the push into the slope". The controller's velocity reads 3.5 to 7.9 m/s up and 4.6 to 8.8 m/s back from the wall, while he makes about 0.4 m/s. The climber places him each frame by teleport (`FreeClimber.Tp` → `MixClimber.OwnMove` → `Walker.Teleport`), and the speed is a leftover of the controller's velocity, not his progress. Exactly where that value comes from is not traced.
- What reads `Walker.Speed` (game code): the camera's head bob (`Move/WalkPlay/WalkPlayFeel.cs:42`) and the "moving" breath (`WalkPlayFeel.cs:111`); the cold body's walking/running state (`FireScene/ColdBody.cs:110`), whose running warmth cost (`Fire/Cold.cs:75`) the shipped zero rule bypasses (`ColdBody.cs:119`); the old body's gait (`Anim/BodyRig.cs`, not used in the crash world); the dev sole meter and speed label (`Anim/AnimRig.cs:294, 309`); the foot pins (`Anim/Mix/MixBody.cs:227`, only when not climbing). Footsteps count distance (`Camp/LoopSfx.cs:70`), not speed; no machine hearing and no stamina rule reads it. - **What is live in the crash world (`hill3_after`, every sample on the wall):** no `WalkPlayCam` in the scene, so no head bob; the WalkPlay host that would add it also adds the breath sound (`WalkPlayHost.cs:91-92`), so no breath either (the breath itself not checked by a print). No `BodyRig` in the scene. The cold body's "walking"/"Running" are read only inside `ColdBody.cs` itself, for warmth the zero rule then overrides, and by test code.
- **So the wrong speed number has no effect a player would notice.** It is only a wrong reading in our log.

**His trail at the sole prints (`TRAIL` lines, the Checker's point 1):**
- I read the fine print grid in a 1.2 m circle around 4 crumbs (9, 15, 21 and 43), every 10 s, out and home, in both runs.
- **At those 4 crumbs, not one fine cell pressed deeper than 0.01 m was found, at any time.** At each: "print 0.000, the feet read 0.20".
- **Why, from the code (the Checker's reading, checked):** in the crash world nothing presses a sole print.
  - `NightScene.cs:131` sets `MoveBody.FootPrintsOnly`, so the body's own trench is off (`MoveBody.cs:179`) and the feet are meant to press instead.
  - The feet that press are the old body's: `ColdMannequin.PressFoot` → `SnowPrints.PressSole` (`FireScene/ColdMannequin.cs:47`), with its `AnimRig`.
  - `WorldPlayer.Make` switches the old body's object off before its Start (`Loop/WorldPlayer.cs:34`).
  - The new body (`Anim/Mix`, `Rig`, `WorldPlayer`) has no line that presses a print.
  - My earlier note named `AnimRig.Press` as his body's press; that was wrong: it is the old body's.
- This is with Coder 5 as a fault. Nothing changed here.

**The start rock bank** (`CrashWatchSettings.startBankOff`):
- It is taken out in `CrashWatchRig.BankOffTick()` (`CrashWatch/CrashWatchRig.cs:174`), called from `Update`.
- Until the camp's `WindShelter` is found, it looks only every 30th frame (`Time.frameCount % 30`). So the bank can stand up to 30 frames after the camp appears; the trace saw it gone by +5 s.
- It could go before the first drawn frame if it looked every frame until found, or at the place where the camp builds its bank.

## Files

- `traces/reload_e8_{before,after}_seed1.txt`: the first pair (CWPROBE lines only).
- `traces/reload2_{before,after}_seed1.txt`: the second pair, with the BARE, STILL, ODD and TRAIL lines.
- `traces/hill_after_seed1.txt`: one more run with the fix, with who holds his walk on the hill.
- `stills/before_move7.png`, `stills/after_move7.png`, `stills/move7_bare_compare.png`.
- `stills/pond_placed_before.png`, `stills/pond_placed_after.png`, `stills/pond_placed_side_by_side.png` (he was placed); traces `traces/pond_placed_before_seed1.txt`, `traces/pond_placed_after_seed1.txt`, `traces/hill3_after_seed1.txt`.
- `tests/tests_before3.txt`, `tests/tests_after3.txt`: the edit-mode totals, and every new or failing test with its message.
