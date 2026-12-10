# Coder 4 - hand-over: S0-SNOW-MERGE step 1 (one grid), 2026-12-10 late

Approved by the director. Final brief: `reports/Lead - S0-SNOW-MERGE brief.md` (origin/main 4ebe73af).
Study + cell layout: branch `survival/snowmerge-study` 84088b2d, `reports/session-log/2026-12-10 Coder 4 - snow merge study.md`. **Read it first**; its "Cell layout for step 2" section is promised to Coder 3, so do not change it without telling the Lead.

## Job

- Branch `survival/snowmerge` off trunk f5680018 (`origin/explore/frontier-ring1` is the trunk, NOT origin/main).
- Worktree: `.claude/worktrees/coder4-tur-1-77b5c4`.
- New scene `Survival_One`: walk, pack, tracks, scoop, throw, level, snowfall, three weather presets, on one snow layer (loose + packed).
- No new rules. Every rule test of Move, Dig2/Dig3, Snow and World passes on the one grid.
- The old scenes keep working.
- Nothing touches every cell every frame.

## Plan (my approach; nothing built yet)

1. **Core, smallest change first.** Inside `GroundData`, replace `snow[]` and `CellEdit.Snow/Packed` with dense `loose[]`, `packed[]` (plus `snowGen[]` = the generated depth).
   - Keep the whole API: `SnowAt` = loose + packed; `PackedAt`, `LooseAt`, `FirmAt`.
   - `ChangeSnow` takes loose first, then packed; packing moves loose to packed.
   - `EditAt`/`PointEdit` report Snow = now - generated, so saves and tests that read `CellEdit` still work.
   - Fire `CellChanged` as today. Add a `SnowLayerTests` set.
   - Run the FULL suite: Move, Dig, Dig2, World must pass unchanged. That proves the layer.
2. **Snow:** delete `SnowField.Depth/Pressed` and `WriteSome`.
   - `SnowField` reads and writes `GroundData` directly. Feet use Move's packing; new snow lands loose and refills tracks.
   - `DriftSim.Step` works on a region (window around the player), with shelter cached and recomputed every N steps.
   - Snowfall works only in the window; outside it a per-chunk "last weather time" catches up when touched.
   - Port the Snow tests.
3. **Dig2 option A** (`CoarseField`): AddSnow negative takes loose then packed (should come free from 1). Run the Dig3 check.
4. **World:** the streamer's per-piece GroundData already holds the layer; snow edits in `WorldStreamer.edits` keep working through `PointEdit`.
   - The debug save can stay edit-based for step 1 (list it as a con: big after a snowfall).
5. **Survival_One scene:** the valley (`ValleySettings`, 0.5 m) + `MoveRig` walker + `Dig2Rig` tools + `SnowRig` weather/HUD on ONE bound GroundData.
   - Editor `OneSceneTools.MakeAssets` + `Check`: walk/pack/track/scoop/throw/level/snowfall, the three presets, ms numbers, stills + video, two clean Plays.
6. **Wrap up:** merge the trunk tip, full suite green on the pushed sha, report cons first in `reports/session-log/<date> Coder 4 - S0-SNOW-MERGE step 1.md`, tell the Lead.

## Gotchas

- Unity batch:
  - `"/c/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe" -batchmode -projectPath <wt>/GrandEngine ...`
  - `-quit` only for MakeAssets. Checks exit by themselves; tests use `-runTests -testPlatform EditMode -testResults <xml>`.
  - Check that no editor is open on this worktree first (`Get-CimInstance Win32_Process -Filter "Name='Unity.exe'"`).
- Revert `GrandEngine/ProjectSettings/TimeManager.asset` after every Unity run (Unity reserialises it).
- Offline compile without Unity: `scratchpad/cc/build.sh all`, under `C:/Users/User/AppData/Local/Temp/claude/s/415451868092/scratchpad/cc/` (may be cleared).
- Video: `blender -b -P tools/anim/make_video.py -- <frames dir abs> <out.mp4 abs> 30 22`. Move the frames out of reports before committing.
- Python writes CRLF on Windows: write with `newline=''`.
- Trunk test count before this job: 731 total / 730 pass / 1 skip (plus whatever ANIM-FIX-1, TEX-2 and SNOW-UI-1 added).
EOF
