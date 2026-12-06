# Coder 1: C1-1 "Smelters in a row" hand-over (2026-12-07)

Branch `coder1/m1v2-smelters`, head: see the last commit (6e0a7060 job + e8ffc7f5 merge of main 83a96b5f, knobs.csv only + ecef4e63 RuleTests pin + the review fixes). `git merge-tree` against origin/main is clean.
Not compiled and no tests run: the home PC is quiet. PC1 must compile and run EditMode tests.

## Done list
- [x] Knob `engine_smelter_on`, default 0, in knobs.csv. `EngineCore.SmelterOn` (EngineCore.cs, before SimTick) switches off:
  - SimTick (Sim.cs: no stages, quotas, cold, freeze or meltdown)
  - Engine commands: ignite, crank, shift, ship (CmdEngine.ApplyEngine)
  - the trays: `HandAccepts` (EngineCore.cs:528) and `EngineDock.CanTake`
  - the tutorial (Tutorial.Begin)
  - the power tie (Power.At)
  - Tests: `StoneSmelterTests.KnobAt0_*` (two tests) and `KnobAt1_OldLoop_SmelterNotFree`.
- [x] Knob at 1 keeps the old loop. FreshStatics.Begin sets `EngineCore.SmelterOnForTest = 1`, so every old test runs the old loop. RuleTests `IntegrityZero_*` is pinned to 1 too.
- [x] Hand mining from the first second: `Tutorial.CanMine` (Tutorial.cs:18). Test: `KnobAt0_EngineLoopIsOff_MiningOpen_SmelterUnlocked_RingRuleOff`.
- [x] Stone is a resource:
  - `OreType.Stone` and `OreType.Brick` (GameState.cs), stack 50 (Pack.cs).
  - Stone patches in ring 0 and ring 1 when the knob is 0 (Layout.PlaceRings, knob `ore_ring0_stone_n`).
  - Hand mining works for any vein type.
  - Test: `Stone_IsItsOwnResource_StackedBy50`.
- [x] Stone smelter: 5 stone, 0.5 s by hand (Progress.cs Builds), unlocked from the start at knob 0 (Tech.Reset).
  - Burns coal: `smelter_coal_s` 44.4.
  - Iron to iron bar, copper to copper bar, stone to brick, `smelter_time_s` 3.2 (Deposit.cs `class Smelter`).
  - Tests: `Recipe_IsFiveStone_HalfASecond_ByHand`, `Smelter_NeedsCoal_AndMakesOneBarIn3_2s`, `Smelter_Products_IronCopperStone`, `Smelter_OneOreAtATime_*`.
  - Inserters pull from the output slot (Machines2.cs Inserter).
- [x] Smelter window (HudBuilding.cs SmelterWindow):
  - ORE, FUEL and OUTPUT slots, each with ghost icons (colour boxes Fe/Cu/St, Coal).
  - Click takes all, right-click takes 10. Making line, progress bar and burn bar.
  - In the world, a "Making" tile floats over the smelter in the item's colour (Views.cs SmelterView). It is a grey-box colour tile, not a real icon.
- [x] Ring rule off: `Builder.TooCold` (Builder.cs:172). Test: `KnobAt0_*`.
- [x] Placeable anywhere (review fix 1): the Engine-face zones (stair foot, centre bay) in `Layout.ZoneSays` and the footing/sill rules in `Gasket.BuildSays` are off at knob 0. Only the Engine body itself stays taken (its dock tiles are in the Grid, so `Grid.Free` refuses them). Test: `KnobAt0_NoEngineZoneRules_AroundTheEngine`.
- [x] Build camera straight down: `build_cam_pitch` 90, start yaw `build_cam_yaw0` 0, Q/E turns 90 degrees as before (IsoCamera.cs). Third person is untouched.
- [x] Wrong placement: every refused click plays `Sfx.BuildError` (two low knocks, `snd_build_error_vol`). The status line shows `Builder.RefusedWhy` for 2.5 s and the label shakes (Builder.TryPlace, HudV1).
- [x] Tests: the new StoneSmelterTests.cs (10 tests).
  - SimTests `Smelter_RunsHeadless*` now adds coal.
  - SleepTests now puts 2 coal in the source chest first.
- [~] The Engine-smelter tests (SmelterTests and others) still pass with the knob at 1, via FreshStatics. This is expected but not run.

## Review fixes (Lead, 12-07)
- Fix 2: integrity CAN reach 0 at knob 0, because raider bites go through `Fight.Crack` (Raider.cs:437), and with no ships nothing mends it.
  - Gated: `Power.Dark` is only true with the loop on, and `Power.At` returns 1 at knob 0.
  - `Shift.EngineDark` returns early at knob 0, so there is no "THE ENGINE GOES DARK" flash. Fight.cs is untouched.
  - Test: `KnobAt0_IntegrityZero_IsNotDark`.
- Item 3a: a refusal the sim makes later (Cmd.cs:227) was silent for Place. Now `Builder.OnCmd` gives it the loud error and the one line, on the same 0.2 s rate as a click.
- Item 3b: nothing else gates hand crafting at knob 0.
  - Recipes are gated only by `Tech.Unlocked` / `RecipeOn` (research), and Tech.Reset opens chest, wall, belt, inserter, drill, lab and smelter.
  - The HUD's tutorial-only filter (HudWindows.cs:444/488) is off because `Tutorial.Active` is false at knob 0.
- Yaw: third person's start yaw is `Fight.Yaw` (Coder 2's file), unchanged. Only Build → Third copies the build yaw, which now starts at 0 (square to the grid), so that was meant.

## Not verified / leftovers
- Not checked: compile, every test, the window layout, the "Making" tile, the camera feel, and the loudness of the error sound.
- The old hand-smelt recipes (2 ore to 1 bar) are still in Craft.Parts.
- There are no start belts when the tutorial is off.
- Engine prompts ("Hold E: load coal…") still show at knob 0.
- The sealed-face Deposit.Frozen ties are still there. That is C1-2.
- The bot plays the old loop and is broken at knob 0.
- Siphon loot order (Coder 2) does not know about smelter slots.
