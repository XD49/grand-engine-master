# Coder 4 - S0-SNOW-MERGE step 1 - hand-over (2026-12-10 ~23:55)

Worktree: D:/Game Dev/Dopamine Factory/.claude/worktrees/coder4-tur-1-77b5c4, branch survival/snowmerge (off trunk explore/frontier-ring1 f5680018).

## Done (pushed)
- 6c663bf2 stage 1 Core: one snow layer in GroundData (loose[] + packed[] per point, snowGen[] generated; AddSnow/PackSnow/SetSnow, LooseLayer/PackedLayer, MarkSnowChanged). Edit view (CellEdit Snow/Packed) still works on top.
- 56436c03 stage 2 Snow (WIP towards Survival_One): SnowField writes the layer, no own copy; drift on a window (DriftSim 1 m) with open upwind edges; lazy snowfall outside the window (per-cell clock + CatchUpSome round robin); RegionChanged + GroundChunks budget (MaxRebuildsPerFrame, nearest Focus first); footprints pack, new snow loose; MoveRig.OneScene flag.
- Full suite 747 / 746 pass / 1 skip. Survival_Snow check PASSED: blizzard drift step 28.7 ms mean (whole grid, windowRadius 0 there), live x60 p50 7.1 ms p99 37 ms.
- Cell layout promised to Coder 3 is UNCHANGED (points at Origin+(i,j)*0.5, n=j*Nx+i; BornDrift on loose only).

## Done since (2026-12-11)
- 1acb2f21 stages 3+4 Dig A + World (pushed): FineGround.OnTheGrid (tools on the 0.5 m grid, the shovel moves the one layer's snow), Dig2Rig.OneGrid (no rebuild/options/replay, keeps the walker ground + camera snow top, only tool keys), FineMesh hooks nothing on the grid. Suite 748/747/1 skip; Dig3 check PASSED. World tests 10/10 on the layer, no change.
- WIP commit (stage 5, NOT yet verified): new assembly _Survival/One - OneRig.cs (owns keys 5/6/7 weather, [ ] wind, Y time, F fire, R start over, H help; sets the rig flags), One/Editor/OneSceneTools.cs (MakeAssets done -> Scenes/Survival_One.unity + One/Settings copies, windowRadius 60; Check written: walk/pack/tracks, shovel kept, pick + level, snowfall in/out of the window, 3 presets at x60 with ms, start over, Play twice). SnowRig.SetHelp/HelpShown; Dig2Rig shows "one grid".
- The first OneSceneTools.Check run was STOPPED unfinished at the clear (only line logged: "ONE OK one grid: Dig on the grid, Move packing + prints on it, Snow drift in a 60 m window, cell 0.5 m (389x489)"); RUN IT AGAIN first (log lines start ONE; stills in reports/playtest/2026-12-11_s0one/).
- Trunk had no new commits at 2026-12-11 ~00:30; Coder 3's survival/borndrift not pushed yet.

## Next (order)
0. Re-run `-executeMethod GE.Survival.One.EditorTools.OneSceneTools.Check`, fix what fails, full suite, push.
0a. FIX BEFORE THE SCENE IS SHOWN (Lead): (1) the downwind window edge loses snow - snow must be conserved (e.g. hold what leaves over a downwind edge in the edge cells / hand it to the lattice cells outside, mirror of the upwind Carry inflow); (2) the 60 m window costs 11-17 ms per drift step against the brief's target of under 2 ms a frame - spread the step over frames (sliced sweep / time-sliced rows), measure in the One check.
0b. LAST STAGE, approved by the director (2026-12-10): a 30-minute day and night clock in Survival_One - 20 min day, 10 min night. Light from white day to dark night (reuse the weather/look presets on the trunk, no new art); air temperature drops into the night and recovers in the morning, feeding the existing feels-like. Display only: the cold does nothing to the player yet. Settings: day length, night length, start time, day and night temperatures. Keys to jump the clock forward and to pause it. EditMode tests for the clock maths. Coarser shovel edges on the 0.5 m grid are accepted for now.

1. (DONE) Dig A: Dig2Rig `OneGrid` flag - shovel/pick on the 0.5 m grid (FineGround with Div 1 / snow on CoarseField), no Ops replay, do not override player.Ground or Camera.SnowTop, disable F1-F3 and F5/F9. Run Dig2/Dig3 tests + Dig3 check.
2. (DONE) World: World tests pass on the layer (no per-piece streaming in step 1).
3. New assembly _Survival/One (GE.Survival.One + Editor): OneRig owns keys (1-4 tools, 5/6/7 calm/snowfall/blizzard, [ ] wind, Y time, R start over, H help, F fire, T level mode); sets SnowRig InputOn/OwnTracks/OwnWall=false, windowRadius 60; SnowPrints.Fill on snowfall. OneSceneTools.MakeAssets + Check (walk/pack/track/scoop/throw/level/snowfall, 3 presets, ms, stills + video, two clean Plays).
4. Merge trunk tip (Coder 3 moves drift math into Core), suite green, push, report in reports/session-log/2026-12-10 Coder 4 - S0-SNOW-MERGE step 1.md.

## Cons so far (for the report)
- Move's fine footprint marks (SnowPrints, 0.1 m) keep their depth under even snowfall and do not fill in a blizzard; drift fills the track at grid level (0.5 m) only.
- Dig and Snow HUDs (OnGUI top-left + Snow canvas) may overlap - look at the One stills.
- No snow "debt" any more: taking more than is there takes only what is there (one CoreTests set-up changed, same rule).
- Drifts blockier at 1 m without the blend; amounts differ from before.
- Downwind window edge loses snow (it leaves the window).
- One drift step on a 60 m window still ~11-17 ms; whole-grid step 29 ms (step 3 owns frame time).
- Survival_One shovel cuts at 0.5 m (coarser than Dig3 option A 0.125 m) - fine snow layer was a second copy.
- No F5/F9 debug save in Survival_One.
- Chunk budget now applies to all layer writes, nearest first (far chunks can lag a frame or more).
- Prints do not yet fill under new snow (SnowPrints.Fill planned in OneRig).
