# Coder 1 - C1-4 "Heat as an amount" (hand-over)

Branch `coder1/m1v2-heat`, cut from main 89750a12 (fca596af). Knob `heat_amount_on` (default 1). No DEL-1.

## Kind names (for Coder 2's Warmth.cs)
- `BKind.Tap`, class `Tap`, display "Tap"
- `BKind.Shaft`, class `GroundShaft`, display "Ground shaft x2"
- `BKind.BurnerArm`, class `BurnerArm` (an `Inserter`), display "Burner arm"
- Added at the END of `BKind` (after Underground): old kind numbers unchanged. `GameState.Kinds` = 18.

## Done list
- [x] **Knob `heat_amount_on`** (default 1). `Heat.On` = knob 1 and the old Engine loop off (`engine_smelter_on` 0). At 0 (or with the old loop on) `Power.At` runs the old rules. Old tests run the old loop through FreshStatics, so they keep the old ring rules. Proof: `KnobZero_KeepsTheOldRules`.
- [x] **Heat network** (`Heat.cs`, plain data). Shafts and Taps linked within 7.5 tiles form a network. Rebuilt only on a change (Shaft/Tap placed, removed, wrecked, mended; a knob moved), and only the networks touched: a new node floods with the networks it links; a removed one floods its own network again. Each step: made, asked (each awake user adds its need as it ticks), share = min(1, made / asked). Every user runs at the share. Proof: `TheShare_IsMadeOverAsked_WithEnoughHeat_Half_AndNone` (1, 0.5, 0), `TwoNetworks_DoNotMix`, `AShaft_JoinsTwoNetworks_AndCuttingIt_SplitsThemAgain` (also wreck/mend, and a local rebuild, not a full one).
- [x] **Free ring**: `heat_ring_heat` 30 for users within `heat_ring_m` 12 m of the Engine's body (straight-line distance to the body square). The ring is a maker on the network of any Shaft or Tap inside it, and feeds users inside it directly. Proof: `TheFreeRing_RunsOneLab_AndNotPastIt`.
- [x] **Tap**: recipe 5 gears + 5 copper bars + 1 stone smelter, 2 s [mine, to be tuned]. Only on a Tap place: 10 sites on the first side (south), data in `Resources/Data/tap_places.csv` (side, offset; other sides locked in `Heat.SideLocked`). Gives up to `heat_tap_heat` 90. The ring is used first; the Taps share the rest evenly. Coal burns in step with the heat given (full load 1 coal / `heat_tap_coal_s` 4.4 s). Coal by hand or by an arm (an arm stops at 5, by hand up to 50). No coal: gives nothing. Nothing asked: burns nothing. Proof: `ATap_BurnsCoal_InStepWithTheHeatTaken_AndSleepsWhenNothingAsks` (5-6 coal at full load in 22 s, 2-3 at half, 0 with no user), share-0 case in the share test.
- [x] **Off a Tap place = refused**: `Builder.Check` says "A Tap goes on a Tap place: the marked sites on the Engine's first side"; `Tap.Place` off a place logs an error and returns null. Proof: `ATap_OffATapPlace_IsRefused_Loudly`.
- [x] **Ground Shaft**: recipe 2 iron + 2 copper bars for 2, 0.5 s [mine]. One tile. A 5 x 5 area (`heat_shaft_area`): users whose body touches it join. Links to Shafts and Taps within 7.5 tiles (`heat_shaft_link_m`).
- [x] **Users**: `heat_need_<kind>` knobs: drill (heat-fed, the old Drill kind) 9, big_drill 9, fitter (the Assembler kind) 7.5, lab 6, arm 1.3; burner_drill, burner_arm, smelter, belt, chest, forge, turret 0. A user with a need and no network does not run and shows state 2 (the existing "NoPower" state icon is the no-heat mark). Proof: share test, `TheBurnerArm_NeedsNoHeat_JustCoal` (an arm with no network: state 2, moves nothing).
- [x] **Burner arm**: an Inserter that burns coal (`burner_arm_coal_s` 30 s a coal [mine]), 0.8 items a second (`burner_arm_cycle_s` 1.25), needs no heat. Coal by hand, by an arm, or the coal in its own hand. Recipe 1 gear + 1 iron bar [mine]. Proof: `TheBurnerArm_NeedsNoHeat_JustCoal` (7-9 items in 10 s, none with no coal).
- [x] **Read-outs**: the Tap window shows "Heat given X / 90" and its coal (put coal in from the pack side). A Shaft, a Tap, or any building with a need shows "Heat network: made / asked / runs at %" (or "No heat ..."). Labs and arms have windows today. The Fitter and heat-fed drill windows come with C1-5. In the build view a held Shaft shows its 5 x 5 area and a link bar to each Shaft and Tap in reach, and to the Engine's face when it is in the ring. The Tap places are grey plates, lit while a Tap is held.
- [x] **Grey boxes**: Tap (block + lamp, lit while giving), Shaft (pad + post), Tap places (plates). The burner arm uses the arm's look.
- [x] **Warmth**: nothing changed. Kind names above.
- [x] **Scale**: the step costs by networks and awake users. Nothing per Shaft, no memory per step. The stress map now has 100 Shafts a block (2,000 at size 20), on its two free top rows. On that map the arms need no heat (`heat_need_arm` 0 while it runs), so its flow stays the one C1-3 measured. Proof: `TwoThousandShafts_CostNothing_WhileNothingChanges`: 2,000 Shafts in one network; 50 steps with no rebuild, nothing flooded, no GC memory; a far Shaft added floods 1 node, not 2,000.
- [x] **Tests**: 9 new (HeatTests). EditMode on the home PC: **209 total, 208 passed, 0 failed, 1 skipped** (the old casino-words test).
- [x] Play-mode smoke check (sound off), size-1.5 Engine (R 23): 10 places at z -24, x ±6..±14. A Tap + 3 Shafts + a Lab 15 tiles out joined the ring network: made 120, asked 6, share 1. No console errors.

## Add-ons from PC1's shots of main 89750a12 (Lead, same push)
- [x] **Fog on the ground**: the frost ground shader (`Art/Shaders/Frost/FrostGround.shader`) took no fog, so it stayed bright to a hard line at the camera's far clip (59 m). It now mixes the render fog per pixel from the view depth (as URP Lit does). Proof (probe camera looking out from the Engine, third person, fog 21..54 m): the horizon rows go 174 -> 133 -> 109 -> 78, the sky is 78; before, the ground was 148 at the cut. With the camera 2 m up, the 21..54 m band is only a few pixel rows near the horizon; `fog_start_frac` (0.35) widens it if wanted.
- [x] **Refused click shows its reason**: a refusal is now its own message (`Builder.Refuse`, `RefusedN`, event `OnRefused`, `RefusalLine(now)`), held for `build_refused_show_s` (2.5, never under 2). Before, the hover status could overwrite it the next frame and it only showed while the cursor label was drawn. Now: at the cursor in the build view (over the hover status), or centre screen when no cursor label is drawn (third person, a window open, nothing held). Proof: `BuildRefusalTests.ATooFarClick_FiresTheReason_AndTheLineHoldsTwoSeconds` (the real "Too far: walk closer" check, OnRefused fires with it, shown at 0 / 1 / 1.99 s, gone after); play-mode shots at 1 s in both views show the line; gone at 2.8 s.
- EditMode after the add-ons: **210 total, 209 passed, 0 failed, 1 skipped**.

## Notes for the Lead
- **Game impact at knob 1 (default):** an ordinary arm (need 1.3) outside the ring with no Shaft network no longer moves. Starts use the burner arm, as the brief says. Bot runs on PC1 that build arms away from the Engine will stall until the bot places Shafts and Taps (C1-6 bot job). Set `heat_amount_on 0` to get the old behaviour.
- The Tap is fed by the free ring first. A Tap only burns coal for heat past the 30 free heat.
- Two Taps side by side do not link to each other (they are joined by the ring anyway).
- A Lab at less than full share counts as working (Lab.Powered = share > 0). Research speed does not scale with the share yet. Machines that tick with dt do scale.
- Seen, not mine to fix here: the third-person prompt "Open the trays (tap)" shows near the south face at `engine_smelter_on` 0 (old Engine-loop prompt).
- Recipes marked [mine] need the reviewer check before C1-5.

## Files
New: `Scripts/Heat.cs`, `Scripts/HeatBuildings.cs` (Tap, GroundShaft, BurnerArm, IFuel, TapView, ShaftView), `Resources/Data/tap_places.csv`, `Editor/Tests/HeatTests.cs`.
Changed: GameState (kinds), Grid (heat fields; hooks in Register / Unregister / Wreck / Repair / Clear; no-heat state), Power.At, Sim.TickBuildings (Heat.Step + ask), Machines2 (Inserter: `hand` protected, virtual `Cycle`), Cmd (place), Builder (Tap check, places, Shaft preview), Progress (recipes, unlocks), HudWindows (menu, colour, names, text), HudBuilding (Tap window, heat line), CmdItems (coal by hand via IFuel), StressMap (Shafts), knobs.csv (25 knobs).
