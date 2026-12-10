# Coder 4 hand-over: LEVEL-PACK half done, JOB 3 next (2026-12-11, after a compaction)

- **Worktree:** D:/Game Dev/Dopamine Factory/.claude/worktrees/coder4-tur-1-77b5c4
- **Branch:** survival/levelpack, cut from trunk 840748fb (SMOOTH-1 merged). WIP commit dc83759d, pushed to origin.
- **Full chat:** ~/.claude/projects/D--Game-Dev-Dopamine-Factory--claude-worktrees-coder4-tur-1-77b5c4/223e5c2d-efdc-456c-95e9-4ebf7665bd36.jsonl

## Done in dc83759d (30/30 Dig tests green, incl. 6 new in Dig2/Tests/LevelPackTests.cs; full suite NOT run yet)
- **Level packs in place:**
  - `Dig2Rules.PackPatch` (called from `Level` when the snow field is an `IPackField` and `ShapeSettings.levelPackKeep` > 0, default 0.33).
  - Loose snow on the patch becomes packed at keep x its depth, flattened to the patch mean, and nothing leaves the patch.
  - Mass is kept: packed gained = keep x loose taken. The plan reports `SnowPacked` and `PackedGained`.
  - Supporting code:
    - New `GroundData.ShiftSnow`.
    - `IPackField` in FineGround.cs (`CoarseField` implements it).
    - `Plan.Packs` / `PackDelta`.
- **Packed snow on the trunk already does what was asked:**
  - Drift moves loose only.
  - Walk speed reads loose only (crust-walk).
- **Shovel:**
  - Pure rule in `Dig2/ShovelPress.cs`.
  - Wired into `Dig2Rig.ShovelUpdate`.
    - Press = one scoop at the aim (`ScoopVolume`).
    - Hold = `GrowOp` steps the load up to `holdMaxScoops` (2.5) over `holdGrowTime` (0.8 s) in `holdGrowSteps` (4), from `Press.At`.
    - Release = throw.
  - `BladeCapacity` = holdMaxScoops x ScoopVolume.
  - `bladeScoops` removed.
  - The blade "Load" lump already scales with Load/BladeCapacity.
  - Help text updated.

## Still to do for LEVEL-PACK
1. **Not checked:**
   - Callers of BladeCapacity in `Dig2/Editor/Dig3SceneTools.cs:~197-203` (the old hold-and-sweep check, now obsolete; rewrite it as press/hold/release) and `Smooth/Editor/SmoothTools.cs:~170`.
   - The project compiles (tests ran, so yes), but these checks may now log nonsense.
2. **Play driver + video (NEW RULE: unedited play-through with the real keys):**
   - Plan: an editor tool that drives Play mode by queueing Input System key/mouse events (InputSystem.QueueStateEvent on Keyboard/Mouse) so the rig's real ReadInput runs.
   - Grab frames as `OneSceneTools.Grab` does (1280x720 JPG + captions.txt).
   - Encode with `blender -b --factory-startup -P tools/anim/make_video.py -- <frames> <out.mp4>`. There is no ffmpeg on the machine.
   - Loop: scoop, carry, turn, drop on a pile, x3, the pile only growing. Also level a patch.
3. **Close stills:**
   - Shovelled hole edge, levelled patch edge, thrown pile, loose next to packed.
   - If packed vs loose can't be told apart, add a soft visible difference (e.g. a slightly darker/greyer packed tint in GroundVertexLit via a packed share in a vertex channel).
4. **HUD crust line:** check that "12 cm on 26 cm crust" shows on the merged tip. It comes from SnowRig.cs:381 and needs CrustHere >= 0.01.
5. **Full suite** in the background. Revert `GrandEngine/ProjectSettings/TimeManager.asset`.
6. **Report:** cons first, in reports/session-log. Push, give the sha.
7. **Tell the Lead** the Survival_World expectation (do not open that scene):
   - WorldStreamer/PieceView use ChunkArrays, so they get the uv0 cover and the soft edge.
   - With no property block, snow takes the shader default (0.9, 0.91, 0.94), not WorldSettings look.snow.
   - Bare ground keeps WorldSettings' dark colours.
   - No crash expected; colour only.

## Then JOB 3 (Survival_Fire)
1. The shovel/pick/raise/level must all work.
2. The hurt flash must be readable: only in flame/spill, a "burning" line, side tint.
3. The weather label must tell the truth. FireRig sets Calm then adds WindAdd; the HUD prints the preset name.
4. Night: some sky fill so the snow shape shows a few metres out.
5. Top-left HUD overlap.
6. Full fire-loop video.

## Rules
- Stay out of BornDrift.cs, BornSnow.cs, DriftRules.cs and the walker.
- Don't open Survival_World.
- Revert TimeManager.asset after batch runs.
- Never use bare git stash.
- Check no Unity.exe is on this worktree before a batch run.
- Report cons first.
