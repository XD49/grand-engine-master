# Coder 1: C1-3 "Two-lane belts at scale", part 1 hand-over (2026-12-07)

Branch `coder1/m1v2-belts`, cut from coder1/m1v2-patches f5962797. Part 1 is commit d5e35d55. `git merge-tree` against origin/main is clean.
Not compiled and no tests run: the home PC is quiet. PC1 must compile it and run EditMode tests, including the new ScaleTests.cs (5 tests).

## Part 1 done list, with proof per line
- [x] **Stress map with a size knob, fed with coal.** The new `StressMap.cs` is the one map for the player run and the bot check.
  - Before this, `StressRun.cs` and `tools/bot/stress.cs` each built their own copy.
  - Size: knob `stress_size` (1), or `-stressSize N` on a player build's command line (knobs.csv is baked into a build).
  - The bot check: `tools/bot/run.sh stress rebuild <size>`. Its timeout is now 1800 s.
  - One block = the old map: 1,000 belts, 200 machines, 100 chests. Size 20 = 20 blocks = 20,000 belts, 4,000 machines, 2,000 chests.
  - Blocks sit in a grid around the Engine, nearest first. A block's slot is skipped if it overlaps the Engine or a building.
  - Each ore chain now starts with a **burner drill on an iron patch** (one deep patch per block) instead of the old vein drill.
  - `FeedDrain` (each frame, or each bot step) puts iron on the fed lanes, empties the drains, and keeps every stone smelter and burner drill at its auto coal level.
  - Test: `StressMap_SizeIsAKnob_AndItsSmeltersAndDrillsGetCoal` builds size 2, checks the counts and the coal, runs 20 s, and checks that bars are made.
- [x] **No list shift when an item leaves a line.** A BeltLine's items, gaps and moves are now `HeadList<T>` (Belts.cs).
  - The leading item leaves by moving a head index.
  - Adds go at the tail. When the tail reaches the array end, the list slides back to the start if at most half is in use, otherwise it doubles. A steady flow therefore copies nothing per item and asks for no new memory.
  - Tests: `HeadList_TheLeaderLeaving_ShiftsNothing_AndAFlowNeedsNoNewMemory` and `LineEnd_HandsItemsOn_InOrder_WithTheHeadList`.
  - A take from the middle (an inserter) still shifts the items behind it on that line. Part 2's lanes rework this anyway.
- [x] **Knobs in a building's tick are cached.** New `KnobF` (Knobs.cs) looks a knob up once, and again only when `Knobs.Version` changes after a Reload or Set. Used in:
  - Smelter: all 7 smelter knobs.
  - `EngineCore.SmelterOn`: Power.At reads it for every building every step.
  - `OrePatches.On`, Sim `sim_sleep` and `Lab.PerKind`, which inserters ask every step.
  - BurnerDrill already caches its knobs (C1-2).
  - Test: `KnobF_ReadsOnce_ThenAgainAfterASetOrAReload`, including a smelter following a Set.
- [x] **No memory per step in the belt, arm, drill and smelter ticks.** Test: `NoMemoryPerStep_BeltsArmsDrillsSmelters_OnTheStressMap`.
  - It builds the 1x map and warms up 600 steps.
  - It then asserts `Is.Not.AllocatingGCMemory()` (Unity's GC.Alloc recorder) over 100 steps of `FeedDrain` plus `Sim.TickBuildings`, and logs the byte count.
  - By reading the code, the belt line tick, inserter, burner drill and smelter ticks have no allocation.
  - Before measuring, the test sizes each chest's list to its cap. A chest's `List` grows about 6 times in its life (to 400). That is the chest's growth, not a tick's cost, but it would show up in an unprepared run. Say if you want chests pre-sized in the game too (1.6 KB each).

## Choices / notes
- The old map's numbers change: a burner drill mines 0.25/s where the old vein drill mined about 0.5/s. QA's "before" runs of the old map are not directly comparable on drill output, but belts and machine counts match.
- At 20x the map spans about ±165 m by ±200 m, a little past the 300 m ground plane. Buildings don't need the plane. In the player run the engineer stands at the nearest block's middle.
- `tools/bot/stress.cs`: the old build is kept as night-only (`//N`) lines, and the rebuild (`//R`) lines call StressMap.
- Not touched: `Sim.Step`'s other parts (Players, Craft, Raider.StepAll; the raider step is Coder 2's) and Turret knobs (fight). The test covers `Sim.TickBuildings` only.

## Not verified
- Not checked: compile, all tests (does `Is.Not.AllocatingGCMemory` pass on PC1's Unity in EditMode?), the player `-stress` run, and the bot `stress rebuild 20`.
- Next: part 2 (two lanes, underground, splitter, cost per moving run).
