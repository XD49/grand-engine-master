# 2026-12-11 Coder 3: hand-over before PACKED-BASE

I stopped before starting because my context was past about 70% (the Lead's rule). The next Coder 3 starts PACKED-BASE fresh from this note. Nothing for PACKED-BASE is built yet. The branch `survival/packedbase` is cut from the trunk 4cbf7a2e and holds only this note.

## The job (the Lead's brief, 11 Dec, approved by the director)
The director saw the BORN-DRIFT stills: a third of the land bare (32-35%) is too much, and the floor should not show as dirt.

Real-world rule to copy: wind strips the loose snow but leaves the older wind-packed crust. Truly bare ground is only:
- the sharpest crests;
- steep rock (over 45°, which stays bare);
- wind funnels.

What to build:
- **A packed base under the loose snow.** The born field starts with it, and wind moves only the loose snow. Scoured ground then shows thin, hard, walkable packed snow, not ground.
- **Target:** about 5-10% truly bare.
- **Settings:** the packed base depth, and how it thins on exposed crests. Report the total snow (loose + packed).
- **Three views to compare:** keep J (born / flat), and add the old all-loose born field as a third state if it is cheap (J cycles born-packed / born-all-loose / flat).
- **Tests:**
  - the bare share is inside the target on the test ground;
  - the drift never moves packed snow;
  - the slope limit still holds;
  - the born field is still close to a fixed point of the live drift.
- **Stills:** as before (the depth map and the four born views), plus a map of loose / packed / bare. A debug tint for packed snow is enough; how packed snow *looks* is the snow look step, not this job.
- **Hard limits:**
  - Coder 4 is merging the one grid on `survival/snowmerge` and has already merged BORN-DRIFT into it. Keep the change inside the born-drift function and its settings in Core.
  - Do NOT touch `Snow/DriftSim.cs`, `Snow/SnowTestSettings.cs`, any Dig/Dig2 file, or Survival_One.
- **Finish:** report cons first; the full suite green on the pushed sha; you never push to the trunk.

## Where things are (all under `GrandEngine/Assets/_Survival/`)
- **`Core/DriftRules.cs`:** `DriftParams` (and `.Default`) and `DriftGrid`, the live drift rules. Snow's `DriftSim` wraps it unchanged; the golden test numbers are in `Snow/Tests/BornDriftTests.LiveDriftIsUnchangedByTheMoveIntoCore`. **Do not change `DriftGrid`'s behaviour.**
  - `DriftGrid.Snow[]` is the movable snow. `Ground[]` plus `ObstacleTop`/`Blocked` is what the snow lies on.
  - **The cheapest packed base:** add the packed depth to the ground the drift sees (`Ground + packed`), run the drift on loose snow only, and add the packed snow back at the end. Wind then cannot move it, and nothing in DriftRules changes.
- **`Core/BornDrift.cs`:** `BornDriftSettings`, `BornDriftReport`, and `BornDrift.Make(ground, cell, windToward, windMs, snowAmount | startCover, in DriftParams, settings, out report)`. Its pipeline:
  1. the fine grid is made by averaging blocks of points;
  2. a pyramid of grids, 4 m → 2 m → 1 m; the coarsest runs for `hours`, the finer ones polish for `polishHours`, and only the coarse *change* is added to each finer level (multigrid correction);
  3. each step may drop at most `maxDropShare` of a cell's width, and the total is rescaled after each step;
  4. the surface (not the depth) is interpolated onto the 0.5 m points;
  5. `RelaxPoints` settles the points, tracking dirty rows, capped by `pointPassesMax` (30).
  - The packed base belongs here: split the start cover into packed and loose, then return both, either as a new out array or as a small result struct. Keep the old overloads working: World and the tests call them.
  - The report has `MinDepth`/`MaxDepth`/`OverRepose*`. Add the bare share and the packed and loose totals.
- **`Snow/Tests/BornDriftTests.cs`:** 7 tests on a 160×60 m test ground with a 10 m ridge at x=50 and a 2.5 m bank at x 100-102, wind +x at 15 m/s, 0.4 m of snow. This is the place for the new tests: Snow.Tests references Core, and adding a test file there is not editing DriftSim or SnowTestSettings. If unsure, make `Core/Tests` (it exists).
- **`World/BornSnow.cs`:** `BornSnowSettings` (on, wind from 285° at 12 m/s, size 1000, margin 96, blend 32, `drift.hours` 4) and `BornSnowMap` (`Depth[,]`, `TryGet` with an edge blend).
- **`World/WorldGen.cs`:**
  - `MakeBornSnow` builds the start cover: the flat/rubble/rock depth by slope × cold × hold, and the ice snow.
  - The piece hook in `MakePiece` lerps `snow` toward the born depth. To show packed snow in the world, the piece also needs its packed value. The piece data has `Packed` (`GroundData`/`CellEdit.Packed`, and `GroundChunks` already tints packed snow: `PackedCoverDepth` 0.02 m hides the ground colour). So write the born packed depth into the piece's packed share.
- **`World/SurvivalWorld.cs`:**
  - `BornOn`/`SetBorn`, `StartBorn` (a background Task keyed by `BornKey()`), `PollBorn`, and the J key in `Update`.
  - `Key()` includes the born state, so a toggle saves and rebuilds. Make it a 3-state cycle.
- **`World/Editor/BornSnowTools.cs`:**
  - The menu "Survival/Check born snow (stills)" plays on the `check` save slot and puts the slot back after Play has fully stopped (playModeStateChanged).
  - It picks the highest ridge within 300 m of the start and takes 4 views born, then flat, with the fog off for the shot. It writes `0_depth_map.png` (2 m a pixel, north up).
  - Stills go to `reports/playtest/<date>_<job>/`. Add the third state's shots and a loose/packed/bare map.

## Numbers to beat (BORN-DRIFT on Survival_World, 1 km square plus a 96 m margin = 5.7M points)
- Born drift 7.2 s on a worker plus 0.9 s for the heights; 32-35% bare (17% of the square is over 45°); depth 0-5.5 m.
- Worst over repose 9.8 cm (4,035 points over by 2 cm or more).
- Fixed-point ratio 0.21 (test limit 0.35).
- At 14 m/s for 8 h it was 51% bare.

## Gotchas
- **The Unity editor on GE-raider is the director's play editor.** Check `editor status` shows `playMode: stopped` before any recompile, reload, test run or branch switch.
- Commands:
  - **Unity CLI:** `unity command --project-path "D:/Game Dev/GE-raider/GrandEngine" <script recompile | script recompile_status | script eval "..." | test run --mode editor [--filter X] | console get --tail N | editor status>`.
  - **Forced reload:** `script eval "UnityEditor.EditorUtility.RequestScriptReload(); return 1;"`, then wait 25 s. (`status --until-ready` is not a command; use `editor status`.)
  - **Full suite:** about 766 tests. The last result was 765 passed, with 1 skip (the casino-words ignore). Run it in the background.
- **Line endings:**
  - C# files are CRLF. The Write/Edit tools leave LF, so normalise with `sed -i 's/\r$//' f; sed -i 's/$/\r/' f` and check `wc -l` equals `grep -c $'\r'`.
  - `WorldSettings.asset` is YAML with LF; set its values by script eval and `AssetDatabase.SaveAssets()`.
- **The in-memory `WorldSettings` asset can hold stale `bornSnow` defaults.** Set them explicitly and save.
- **Before each commit:** run `git checkout GrandEngine/ProjectSettings/TimeManager.asset`. Commit only your own files. Leave alone `ArtSource/Anim/`, `reports/playtest/2026-12-09_start1b/`, `reports/playtest/2026-12-10_anim1/` and the raw TEX-2 PNGs.
- **GitHub LFS (PNGs are LFS) sometimes answers HTTP 500 on "verify" for an object.** Retrying a minute later worked last time. Re-encoding the PNG (a new object id) did not help on its own.
- **The upwind edge of any drift area is always scoured** (`feedUpwindEdge` is off because it blew up), so the world drifts a margin and throws it away. With a packed base this edge will show packed snow, not ground, which is better.
- **The slide (repose) rule strips narrow tops** (the test bank). The calm test skips x 95-107 for this.
