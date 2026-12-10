# Coder 4 hand-over: S0-SNOW-MERGE step 1 (11 Dec)

- Branch: survival/snowmerge, pushed at 013a4eb0. It includes origin/explore/frontier-ring1 at 4cbf7a2e (BORN-DRIFT and FIRE stage 1).
- Worktree: .claude/worktrees/coder4-tur-1-77b5c4.
- Report: reports/session-log/2026-12-11 Coder 4 - S0-SNOW-MERGE step 1.md. It has the cons first, the keys and the costs.
- Green on these commits:
  - Full EditMode suite: 787 tests, 786 passed, 0 failed, 1 skipped (already marked).
  - ONE CHECK PASSED.

## Gotchas
- Batch Unity rewrites ProjectSettings/TimeManager.asset in a new serialized format. I revert it every time and never commit it.
- Drift rules: Core/DriftRules.cs (DriftGrid) is the only copy. Snow/DriftSim.cs is a wrapper. Open edges and slicing are in DriftGrid.
- Born snow in Survival_One:
  - The switch is ValleySettings.snow.born. MakeAssets sets it on in OneValleySettings, together with the wind from the snow settings.
  - It costs about 190 ms at every valley build.

## Next, if asked
- Thread or cache the born drift.
- Snow debt outside the window.
- Footprints in saves.
- SnowPrints.Fill in OneRig.
- CLEAR needs a world bigger than the valley before players see it.
