# OFFICE-SNOW-RELOAD-1: the snow on a page filled by the ground window

Branch `office/snow-reload-1`, cut from `survival/sleeper-1` @ `e8fe272f207489f9d02cc9201f0e4211b46eb08b`. The game-code change was granted by Dopamine Factory for this fault only. The Lead read the cause and said go ahead (12-25).

These runs are bug checks. They say nothing about whether the cold is fair.

Three commits, so that the fix can be taken alone:

1. **the fix:** `Terrain/GroundWindow.cs` and its edit-mode test `Terrain/Tests/PageReturnTests.cs`;
2. **test prints only:** `CrashWatch/Editor/CwProbeSnow.cs` (`-cwSnowTrace`) and `CwProbeWalk.cs` (the core-home walk from office/corehome-1, which the trace rides on);
3. **this report**, with the traces, the stills and the test results.

## Weak points first

- **One seed for the field proof.** Two pairs of runs, seed 1 at noon, each without and with the fix. The edit-mode tests cover every point of a whole 512 m window of the loop scene's land, seed 1 only.
- **The test's "the feet read" is the plain rule** (loose + pressed / 0.4 where no fine print is trodden), with the density copied into the test as a number. The Terrain tests cannot reach `MoveBody`. The test compares before with after, so it still holds if the density changes.
- **The still shows the bare land only faintly** (window move 7, in view about 30 degrees left). The counts below are the proof; the still is only a picture.
- **Found, not fixed (outside this brief):**
  - the soles leave no fine print the walk can read in the crash world;
  - on a steep rock face the wall climb restarts again and again for 35 s (the hill, 293 to 303 m out).
  Both are below.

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

## Read, not changed

**The hill, 285 to 312 m out (every 0.5 s, `ODD` lines; the cause in run `hill_after`, with the fix):**
- It is the same with and without the fix, so it is not this fault. The snow there is a real thin cover: loose 0.12, packed 0.02.
- It is neither the bot dashing back and forth nor the game sliding him down. He is grounded, not sliding, holding W without Shift.
- **What holds his walk at 0: the climb.** At 188.8 s, on ground of kind Rock with a 39-degree fall line, the game starts a wall climb ("climb wall up", `MixBody.Climbing`). From then until 223.8 s, the only holder of his walk's speed share is `MixClimber.climbKey`, at 0.00 (`MixClimber.Outs`: Climbing or exiting → 0). No act (`MoveAct` None).
- **It is no boulder.** Nothing solid but the terrain's own ground is within 2 m at any sample; the ground under him is the terrain's Rock.
- **The climb restarts again and again.** The climb's own clock (`MixBody.ClimbTime`) reads 0.0 in 70 of 71 samples over 35 s: the clip is started anew all the time instead of playing out. He creeps up 10 m of height on its moves (0.1 to 0.5 m per 0.5 s).
- **The speed reads 4.4 to 8.8 m/s** over the stretch while his flat walked velocity is (0.00, 0.00). That is the climb's own movement, not his walk.
- **It ends at 224.3 s:** a moment in the air (grounded False) as he comes off the top onto Rubble, then frozen soil. His stamina is drained (11 → 1 over the climb), and the cap falls from 96 to 82 at that moment, as after a fall or a hard effort.
- **Likely a game fault:** a climb that keeps restarting on a steep rock face that W walks into. Where it starts (`MixClimberWorld` or the walk's own climb check) is not traced; that is for whoever owns the climb.

**His trail at the sole prints (`TRAIL` lines, the Checker's point 1):**
- I read the fine print grid in a 1.2 m circle around each crumb, every 10 s, out and home, in both runs.
- **Not one fine cell pressed deeper than 0.01 m was found near any crumb, at any time.** At each crumb: "print 0.000, the feet read 0.20".
- So in the crash world the soles leave nothing the walk can read. It is not only "a point between two prints reads 0".
- Where the soles press: `Anim/AnimRig.Press` → `SnowPrints.PressBox` → `PressPoint`. That only happens if `settings.snow.finePrints` is on and the print grid is the valley's ground, and `PressPoint` skips a point whose snow over the firm floor is 0.005 m or less. Which of these stops it here is not traced.
- Whether a player's own trail should count as trail is still the director's question. A change would go in `MoveBody.LooseUnder`'s trodden test (`Move/MoveBody.cs:230`) or in the sole press above.

**The start rock bank** (`CrashWatchSettings.startBankOff`):
- It is taken out in `CrashWatchRig.BankOffTick()` (`CrashWatch/CrashWatchRig.cs:174`), called from `Update`.
- Until the camp's `WindShelter` is found, it looks only every 30th frame (`Time.frameCount % 30`). So the bank can stand up to 30 frames after the camp appears; the trace saw it gone by +5 s.
- It could go before the first drawn frame if it looked every frame until found, or at the place where the camp builds its bank.

## Files

- `traces/reload_e8_{before,after}_seed1.txt`: the first pair (CWPROBE lines only).
- `traces/reload2_{before,after}_seed1.txt`: the second pair, with the BARE, STILL, ODD and TRAIL lines.
- `traces/hill_after_seed1.txt`: one more run with the fix, with who holds his walk on the hill.
- `stills/before_move7.png`, `stills/after_move7.png`, `stills/move7_bare_compare.png`.
- `tests/tests_before3.txt`, `tests/tests_after3.txt`: the edit-mode totals, and every new or failing test with its message.
