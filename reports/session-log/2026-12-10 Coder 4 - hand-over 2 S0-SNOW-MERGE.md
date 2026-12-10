# Coder 4 - S0-SNOW-MERGE step 1 - hand-over (2026-12-10 ~23:55)

Worktree: D:/Game Dev/Dopamine Factory/.claude/worktrees/coder4-tur-1-77b5c4, branch survival/snowmerge (off trunk explore/frontier-ring1 f5680018).

## Done (pushed)
- 6c663bf2 stage 1 Core: one snow layer in GroundData (loose[] + packed[] per point, snowGen[] generated; AddSnow/PackSnow/SetSnow, LooseLayer/PackedLayer, MarkSnowChanged). Edit view (CellEdit Snow/Packed) still works on top.
- 56436c03 stage 2 Snow (WIP towards Survival_One): SnowField writes the layer, no own copy; drift on a window (DriftSim 1 m) with open upwind edges; lazy snowfall outside the window (per-cell clock + CatchUpSome round robin); RegionChanged + GroundChunks budget (MaxRebuildsPerFrame, nearest Focus first); footprints pack, new snow loose; MoveRig.OneScene flag.
- Full suite 747 / 746 pass / 1 skip. Survival_Snow check PASSED: blizzard drift step 28.7 ms mean (whole grid, windowRadius 0 there), live x60 p50 7.1 ms p99 37 ms.
- Cell layout promised to Coder 3 is UNCHANGED (points at Origin+(i,j)*0.5, n=j*Nx+i; BornDrift on loose only).

## Next (order)
1. Dig A: Dig2Rig `OneGrid` flag - shovel/pick on the 0.5 m grid (FineGround with Div 1 / snow on CoarseField), no Ops replay, do not override player.Ground or Camera.SnowTop, disable F1-F3 and F5/F9. Run Dig2/Dig3 tests + Dig3 check.
2. World: World tests pass on the layer (no per-piece streaming in step 1).
3. New assembly _Survival/One (GE.Survival.One + Editor): OneRig owns keys (1-4 tools, 5/6/7 calm/snowfall/blizzard, [ ] wind, Y time, R start over, H help, F fire, T level mode); sets SnowRig InputOn/OwnTracks/OwnWall=false, windowRadius 60; SnowPrints.Fill on snowfall. OneSceneTools.MakeAssets + Check (walk/pack/track/scoop/throw/level/snowfall, 3 presets, ms, stills + video, two clean Plays).
4. Merge trunk tip (Coder 3 moves drift math into Core), suite green, push, report in reports/session-log/2026-12-10 Coder 4 - S0-SNOW-MERGE step 1.md.

## Cons so far (for the report)
- No snow "debt" any more: taking more than is there takes only what is there (one CoreTests set-up changed, same rule).
- Drifts blockier at 1 m without the blend; amounts differ from before.
- Downwind window edge loses snow (it leaves the window).
- One drift step on a 60 m window still ~11-17 ms; whole-grid step 29 ms (step 3 owns frame time).
- Survival_One shovel cuts at 0.5 m (coarser than Dig3 option A 0.125 m) - fine snow layer was a second copy.
- No F5/F9 debug save in Survival_One.
- Chunk budget now applies to all layer writes, nearest first (far chunks can lag a frame or more).
- Prints do not yet fill under new snow (SnowPrints.Fill planned in OneRig).
