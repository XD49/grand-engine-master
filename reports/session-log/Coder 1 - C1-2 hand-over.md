# Coder 1: C1-2 "Ore patches" hand-over (2026-12-07)

Branch `coder1/m1v2-patches`, cut from coder1/m1v2-smelters eb4bdd3d. Job commit e20aa8cc. `git merge-tree` against origin/main is clean.
Not compiled and no tests run: the home PC is quiet. PC1 must compile and run EditMode tests (new file OrePatchTests.cs, 9 tests).
Rebase onto main after the C1-1 merge, when the Lead says.

## Done list, with proof per line
- [x] Knob `ore_patches_on` (default 1): `OrePatches.On` (OrePatches.cs), with the test override `OrePatches.OnForTest`. FreshStatics.Begin sets it to 0, so every old test keeps the old Deposit spots. Test: `KnobAt0_KeepsTheOldSpots`.
- [x] A patch is a field of 1 m tiles. Each tile holds `ore_tile_amount` (300) and is gone at 0. Stored as one `int[] amt` per `OrePatch` (no object per tile). Nothing ticks, so a patch costs nothing while nobody mines it.
- [x] Four starting patches, iron, copper, coal and stone (`OrePatches.Generate(seed)`):
  - About 20 x 20 (`ore_patch_size`), with an uneven edge cut by three seeded sine waves (`ore_patch_ragged` 0.18).
  - Centres `ore_patch_min_m` 25 to `ore_patch_max_m` 45 from the Engine, one patch per quarter.
  - Boxes keep `ore_patch_engine_gap_m` off the Engine body and `ore_patch_gap_m` off each other.
  - Seed: `ore_seed`, else `world_seed`, else a fresh one (Bootstrap); logged as `ore_patches`.
  - Test: `SeededPatches_AreTheSameTwice_FourKinds_ClearOfTheEngineAndEachOther`.
- [x] Ground 300 x 300 m: `Layout.MapHalf` returns knob `ground_half_m` (150) with patches on. The Bootstrap ground plane scales by it.
  - `Builder.Check` refuses past the edge with "Past the edge of the ground". Tested in the placement test.
  - The player and the build camera have no clamps anywhere, so they reach the edge.
- [x] Hand mining (Engineer.cs): takes from the ore tile you stand on, else the one you face (0.9 m ahead), if no building is on it.
  - Rate `hand_mine_per_s` 0.5: one `Cmds.Mine(tile, 1)` per beat.
  - The sim side is `CmdItems.MineTile`: reach, pack room, lowers the tile.
  - Hint: "Hold E: mine iron (N left)".
  - Test: `HandMining_LowersTheTile`.
- [x] Burner drill (BurnerDrill.cs):
  - 2 x 2. Recipe 3 gears + 3 iron bars + 1 stone smelter, 2 s. The smelter is taken from stock through the new `Recipe.bins` (only while patches are on) and given back on a cancel. Test: `DrillRecipe_EatsAStoneSmelter_OnlyWithPatchesOn`.
  - Mines the tiles under it one after another at `bdrill_ore_per_s` 0.25, burning coal (`bdrill_coal_s` 26.7 s of work per coal).
  - Fuel slot with a Coal ghost in its window (HudBuilding `BurnerDrillWindow`).
  - Puts ore into the building or belt on its out tile, or holds up to `bdrill_stack` 50. Inserters can pull from that stack.
  - Placeable only with at least one ore tile under it.
  - Sleeps when out of coal, blocked, or empty.
  - Tests: `Drill_TileRunsOut_MovesToItsNextTile_ThenSleeps`, `Drill_WithoutCoal_DoesNothing`, `Drill_PushesIntoTheBuildingAtItsLip`.
- [x] Gear: 2 iron bars, 0.5 s, by hand. It already existed; untouched.
- [x] Other buildings may stand on ore tiles: `Grid.Free` does not look at patches. Hand mining skips a tile under a building. Tested with a chest in the placement test.
- [x] Patches draw in instanced batches (`OrePatchView`, `Graphics.RenderMeshInstanced`, 1023 a call): one material per ore and three look steps (full, half, low by thirds). A batch is rebuilt only when a tile changes step. In the build view the tile under the cursor shows "Iron 287" (`HudV1.OreLabel`).
- [x] `Deposit.Frozen` is off at `engine_smelter_on` 0.
- [x] Scale:
  - The drill's knobs are cached and re-read only when the new `Knobs.Version` changes (bumped by Reload and Set). Test: `Drill_KnobsAreCached_UntilAReloadOrSet`.
  - No allocation per step in Tick.
  - Patch tiles are plain ints.
- [x] Placement off ore is refused with "Drills go on ore: no ore under it". The click path (Builder.TryPlace) and a later sim refusal (Builder.OnCmd, from C1-1) both play `Sfx.BuildError` and show the line. Test: `Placement_OffOre_IsRefused_WithItsLine_OtherBuildingsGoOnOre` checks the line and the sim refusal. The sound is not testable in EditMode.

## For Coder 2 (warmth rates)
The burner drill is `BKind.Drill`, class `BurnerDrill`. The stone smelter is `BKind.Smelter`, class `Smelter`.

## Simplest-choice calls (the brief did not cover these)
- BurnerDrill is a new class with kind `BKind.Drill`, not a subclass of the old vein `Drill`, so none of the Deposit code applies to it. `BKind.BigDrill` is refused while patches are on.
- The out tile is the tile in front of the drill's front-left tile, marked by an orange lip on the grey box. It lines up with a 1-tile belt or smelter.
- At scale 1.5 the Engine is 47 m wide, so a centre at 25 m can't clear it. The band steps out 5 m per 100 misses; this is logged as `ore_patch_pushed`, so expect patches at about 35 to 55 m.
- The drill recipe's stone smelter must be in stock. It is not crafted on the way; the recipe is refused until you have one.
- Ore tiles are 1 m tiles on the same grid as buildings.

## Not verified / leftovers
- Not checked: compile, all tests, the patch look in game, the drill window layout, the cursor label, and how hand mining feels.
- The bot and the stress maps don't know the patches yet. The old start belts and veins are skipped at knob 1.
- Siphon loot (Coder 2) can't see the drill's held stack.
- No real model for the drill; it is a grey box.

## Review fixes (2026-12-07, Lead verdict MERGE AFTER FIXES)
1. Hand mining is ruled by the sim: HandMine (OrePatches.cs) keeps a per-player beat in sim time (PlayerState.mineCredit/mineAt), hand_mine_per_s; a Mine command early is refused "too soon". Reach: the tile's centre within hand_mine_reach_m 1.5 m (the tile you stand on or face), not Tune.Reach 14 m. Engineer only asks when the sim's beat is full. Tests: HandMining_TheSimKeepsTheRate, HandMining_ReachesOnlyTheNextTile.
2. Knob clash: patches are in effect only when engine_smelter_on is 0; at 1 the old spots are used whatever ore_patches_on says (OrePatches.On). Both knobs go in job DEL-1. Test: EngineLoopOn_KeepsTheOldSpots_EvenWithPatchesOn.
3. Patch band knobs say the truth: ore_patch_min_m 30, ore_patch_max_m 55. The push-out stays as the fallback with ore_patch_push_tries 100 and ore_patch_push_m 5. The seed test checks 20 seeds: every centre in the band, no overlap with the Engine or another patch.
4. Nothing clamps the player or a camera to the old ground size: the player moves by cc.Move with no clamp (Engineer.cs:266); the iso/build camera follows the player (IsoCamera.cs:205), the fight camera too (IsoCamera.cs:61-79); IsoCamera.cs:45 farClipPlane 300 is a view distance, not a clamp. The ground plane and its collider come from Layout.MapHalf (Bootstrap.cs:33-34, Layout.cs:348 ground_half_m), placement too (Builder.cs:185). Note: no wall at the ground's edge; walking off it falls (as before).
5. The tile amount label shows only while building (Hud.cs:130), not in every iso view.
Also (PC1 fail on smelters): the smelter making tile and the burner drill head use shared materials per colour (Prim.Mat), no renderer.material in edit mode.
