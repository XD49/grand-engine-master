# Coder 3 hand-over (2026-12-09)

For a fresh chat taking the next Coder 3 job. Read `reports/Team - how we work.md` first.

## Where things are
- Worktree: `D:/Game Dev/GE-raider` (only place Coder 3 writes). Never write in `D:/Game Dev/GE-c5` (Coder 1, open editor).
- Last branch: `coder3/feel-1c` = FEEL-1c + trunk `0de59f87` merged in. Suite on it: 380 total, 379 passed, 0 failed, 1 skipped.
- Everything earlier is on trunk: FEEL-1, FEEL-1b, EXP-2, EXP-3, tip-fix, RAID-4.
- Nothing is half done. No open job.

## What Coder 3 owns (wrote, knows best)
- Feel layer: `GrandEngine/Assets/_Game/Scripts/Feel/` (Feel.cs, FeelCore.cs, FeelSound.cs, FeelWorld.cs), tests `Editor/Tests/FeelTests.cs`, knobs `feel_*`.
- Explore test world: `Scripts/Explore/` (ExploreWorld.cs, ExploreBench.cs, shaders), knobs `explore_*`.
- RAID-4 for that job only: smart targets in `Sides.cs`, plates in `Ring1Enemy.cs`, `Raider4/` shed; knobs `ring1_enemy_target_smart`, `ring1_enemy_w_*`, `ring1_enemy_plates`, `ring1_enemy_plate_hp`; tests `Raid4Tests.cs`.
- Not ours: camera and mood files (IsoCamera, fight_cam, Ring1Mood) are Coder 1's.

## Tools (all batch, no Play mode)
    U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe"; P="D:/Game Dev/GE-raider/GrandEngine"
    "$U" -batchmode -projectPath "$P" -runTests -testPlatform EditMode -testResults "$P/Logs/x.xml" -logFile "$P/Logs/x.log" -job-worker-count 4
    "$U" -batchmode -projectPath "$P" -executeMethod <Class.Method> -quit -logFile "$P/Logs/y.log" -job-worker-count 4
- `GrandEngine.Feel.FeelTools.Overlays`: frost and red edge at 0.25/0.5/1 over a card and a still.
- `GrandEngine.Raider4Bench.Raider4BenchTools.PlateStills`: raider with plates full / two off / all off.
- `GrandEngine.Explore.ExploreBenchTools.Exp3` (and `.Exp2`): the explore world stills.
- Sheets are stitched with Python PIL afterwards. The first render of a batch needs a warm-up shot.

## Habits that saved time
- Before a commit, restore the three files Unity touches by itself:
  `git checkout -q -- GrandEngine/Assets/Settings/UniversalRenderPipelineGlobalSettings.asset GrandEngine/ProjectSettings/TimeManager.asset GrandEngine/ProjectSettings/DynamicsManager.asset`
- `knobs.csv` is CRLF; add rows at the end with Python, never `sed -i`. After a merge, check for a key that is there twice (the later row wins).
- Tests that depend on a knob should set it themselves (`Knobs.Set`) and reload in teardown: trunk values change under you.
- Lead messages can arrive late and out of order. If a newer trunk tip is named after the work is done, merge it in; never rebase a pushed branch.
- `Mathf.SmoothStep(a, b, t)` is NOT a 0..1 ramp. Use `FeelCore.Ramp`.

## Open limits (said in each note, gathered here)
- Nothing Coder 3 built has been seen in Play by Coder 3. All stills are batch renders or models of the draw.
- FEEL-1c overlays: the sheet is a model; one look in Play is still owed. Full frost may feel heavy: `feel_frost_max` first.
- Feel sound loudness is unheard by anyone: `feel_vol`, then the `feel_*_str` knobs.
- EXP-3, parked by the Lead: rock patches read as camouflage; the hill top has no view.
- RAID-4: time to kill and target choice are tested in code, not felt in a fight.

## Added after BASE-0 / BASE-0b (branch `coder3/base-0`, held until after the 12-09 evening play)

- BASE-0 + BASE-0b: ring 1 can start on plain snow (`ring1_start_plain`, ships 0). Notes: `2026-12-09 BASE-0.md`, `2026-12-09 BASE-0b.md`. Tests `Base0Tests` (7).
- Tool: `GrandEngine.EditorTools.Base0Tools.Plain` / `.Engine` (batch, NO `-quit`, wrap in `timeout 480`): plays the real game, own save path, stills to `reports/playtest/2026-12-09_base0b_*`, then a fire-out run at clock x8.
- The save records plain or not and a load follows the save, not the knob.
- Open for the ground's owner: the frost ground shader (`Art/Shaders/Frost/FrostGround.shader`) takes the sun only, so no lamp lights the snow. The home fire's pool on the snow is drawn (`Resources/Ring1/Ring1FireGlow.shader`) until that shader takes extra lights.
- Open: the hopper floats 1 m over the snow on a plain start (a box with no legs).
- Open: `Hud.Start` reads `EngineCore.I` four times with no check; the start point is still defined by the engine's size (`Engineer.PodPos`).
- Not played by hand: all of BASE-0/0b was checked by tests and about 30 s of batch play.
