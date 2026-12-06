# Coder 1 - C1-3 review fixes (belts 3f9cab13 -> this push)

Branch `coder1/m1v2-belts`. EditMode tests on the home PC: **200 total, 199 passed, 0 failed, 1 skipped** (RuleTests.PlayerText_HasNoCasinoWords, as before). New `BeltReviewTests` (10 cases); the Part3Tests fog test changed.

## Must-fix
1. **Hidden items out of reach** - `BeltTile.Span` (Deposit.cs): Count, TypeAt/TakeAt and `items` only see the open part of an underground piece (entry: its open half; exit: its front half, as `Where` draws). Drain still empties the whole tile. Test: `HiddenItems_AreNotCountedOrTaken_AtTheEntry`.
2. **Pair broken with items inside** - `UndergroundBelt.Drain`: an exit that goes takes the hidden items with it (by hand: Cmd puts them in the pack; wrecked: lost with it). A rebuild keeps an underground item's distance in tiles (not its share of the tile), and `Build` never puts two items closer than a gap: one too close is pushed back, one with no room is lost and counted in `Belts.Spilled`. Test: `AnExitTakenAway_...` (by hand, wrecked, entry by hand; counts add up, lanes fit).
3. **Consumers wake the line** - belts hand on to belt-like things only (belt, splitter, crossing, combo arm), so a machine is always behind an inserter: the chain is consumer Touch -> inserter -> RemoveAt wakes the line. Checked every CanTake: Rack, Chest, Lab, Assembler, Splitter, Forge, Smelter (ore), ComboArm already Touch. Fixed: Smelter and BurnerDrill burning a coal, Turret using a round that frees a clip slot. EngineDock: off at knob 0 (its Touch is a no-op by design). Test: `ABlockedLine_MovesAgain_...` x5 (rack, lab, smelter, turret behind an inserter; splitter at the line end): sleep on feeds exactly as many as sleep off. BurnerDrill: code-read only (no ore-patch fixture in the test).
4. **One wake per line per step** - `Belts.Woke`: the first change in a step wakes the watchers; a change after that only flags the line, and `Belts.Flush` (end of `Sim.TickBuildings`) wakes them once more. So a busy line costs at most 2 wakes a step, not one per item, and sleep on/off stay the same. Test: `ABusyLine_WakesItsWatchers_AtMostTwiceAStep`. (No "did a watched tile's count change" check: not cheap enough.)
5. **Watchers** - a HashSet beside the list (list keeps Grid order).
6. **Counts across rebuilds** - `ItemCounts_AreTheSame_AcrossLocalAndFullRebuilds`: loaded lanes + a side feed onto a loaded lane; chest placed/removed, belt off the side, belt joined at the end, full rebuild.

## Lead's 7: Engineer.Update
`Engineer.Near(p, reach)`: the buildings on the tiles round the player (box of reach + 2 tiles), sorted by Grid order (the same pick on a tie). NearestWreck, the scratch-repair loop and NearestOf use it instead of `Grid.all`. 20x stress map, profiler self time per frame (StressProfile.cs): **4.7 ms -> 0.107 ms** (target 0.3).

## Screenshot items
- a. **Fog**: the fog colour was the near-black background, so it could not be seen. Now a cold grey (`fog_bright` knob), the camera background the same colour. In third person the fog is measured from the camera and ends at `fog_end_frac` (0.9) of `fog_far_m`, so things fade out before the cull. The top-down ortho build view keeps the old range (ground at one depth; the cull does it).
- b. **Smelter window**: slot names and the ghost labels used the word-wrapping `small` style in a 20 px box. They now use a no-wrap, no-clip style in 26 px boxes (burner drill window too).
- c. **Old hints** at `engine_smelter_on 0`: hidden - the research/lab hint, combo arm, stoking rack, "hand mining opens after your first burn", frozen vein; "Pack full" drops ": carry it to the engine".

## Scale notes (deferred, not done)
- Factory.LateUpdate view pass (reads ~6k transforms) + ItemDraw chunk culling: ItemDraw visits every item of a line whose box is seen and works out positions before the distance cull (review 7-8).
- Hud.OnGUI / HudAlt loop over `Grid.all` (2.8 ms at 20x).
- BeltLane.sum float drift: resync now and then, the same on every path.
- HitLine rebuilds the whole line (a one-tile side feed onto a 20k main = 20k tiles); `Lines.RemoveAll` is O(all lines).

Not checked: the fog and smelter window by eye (no Play-mode capture this push).
