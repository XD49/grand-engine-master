# Coder 1 - Throwaway smelter test (Sat 5 Dec)
Branch `lab/smelter-continuous` (from origin/main 4de37cc4). THROWAWAY: never merge. Pushed for the Lead to look at.

## What it is
- Switch: knob `smelt_on` 1. With 0 the game is today's rounds.
- Code: one block in `EngineCore.cs` (`ContinuousTick`), plus a HUD line in `HudBurn.cs` / `Hud.cs`.
- Knobs: the Systems spec v01 §10 table (`smelt_*` names and start values), with two test-only extras: `smelt_out_cap` and `smelt_toast_s`.

Once lit (F), the engine stays on and smelts one ore at a time from the trays.
- **Heat:** t = (H − 30) / 50.
  - Speed goes from 0.5 to 2.0 at the red start (2.5 in the red).
  - Bars per ore go from 1 to 1.5 (1.75 in the red). It's a meter, not a roll.
  - Fuel per bar goes from 1 to 2 (2.5 in the red), at 8 bars per coal.
- **Shifts:** each adds a fixed heat step (short 4, clean 10, perfect 15, over 22) and costs 1 coal.
  - Heat above idle fades with a 60 s half-life.
  - Today's hidden limit and meltdown are kept.
- **Pauses:** nothing to smelt, output full or no coal pauses it, with fuel kept and a line in the HUD.
  - Paused, it holds its heat for 120 s, then cools.
  - At 0 heat it goes out, and F relights it.
- **No ship, no report:** holding F says "the engine smelts on its own".
  - A toast each minute: "SMELTED n BARS".
- **Raids:** Noise per minute comes from heat + shifts + bars, as in spec §7. Haul = bars ÷ 3.
  - Power lift and drill surges still get a once-a-minute "virtual ship" (the spec doesn't cover them).

## Numbers (scripted test in play mode, trays and coal kept full, raids off)
| Case | Heat | Bars/min | Coal / 100 bars | Noise/min | Spec |
|---|---|---|---|---|---|
| Idle (lit, never revved) | 30 | **9.5** | ~12 | **3.4** | 9 / 3.4 ✔ |
| 5 clean shifts, then let go (3 min) | 80 → 55 → 43 → 36 by minute | 26 | 15 | 9.3 | curve ✔ (spec ~12 noise for a steady tender) |
| Held at the red start (a clean shift every ~20 s) | 77-87 | **73** | 17 + 3 shifts/min | 26.6 | 56 at red start (73 here because it dips into the red, ×2.5 / ×1.75); noise spec ~22 |
| Trays empty 70 s | held 77 → 67 | paused | | | ✔ "NOTHING TO SMELT", resumes on its own |
| Starved | goes out after ~4 min (120 s pilot + cool) | | | | ✔ F relights (state Burning) |
| Meltdowns | 0 in ~8 min of tests | | | | |

**Today's numbers, for comparison:** bot 20 on main makes **130-156 bars in 20 min (~7-8 bars/min)**. That is capped by how fast ore arrives, not by the engine.

**The surprise:** even at idle (9.5/min) the continuous smelter outruns today's ore supply. Hot (56-73/min) it is 8-10× the supply. In real play, heat's *speed* bonus would mostly smelt the trays empty and then pause. Its *yield* bonus (1.5-1.75 bars per ore) is what changes the bars you get.

## How it feels (honest note)
I can't play by hand in this session (no human at the keys), so this is from scripted runs and screenshots, not 10 min of my own play.

- **Good:**
  - The flow never stops. There's no report screen to close and no lever to hold.
  - "Rev to run it hot, then it fades" reads clearly on the HUD line (bars/min, speed, bars per ore, coal).
  - Pausing on empty or full, then going out after 4 min, is gentle and easy to follow.
- **Flat:**
  - The old burn panel still shows round numbers (×2.25, "10 bars", ship), which is wrong in this mode. A real build needs a new panel.
  - Revving at idle with trays that run empty gives nothing you can see.
- **Broke:**
  - **The bot.** A bot 20 run didn't finish: it timed out after 9.5 real minutes, most likely waiting for a ship or report.
  - **The stage quota.** It fills very fast, and the stage-gift modal popped up mid-test and paused the game. Quotas and gifts need re-pricing (spec §9).
  - Tutorial, golden check and tests: not checked (brief: note only). The tutorial has ship steps ("ship your first burn"), so it will break.

## Cost to do it properly (Coder 1): ~3.5-4 days
1. **EngineCore state (1 day):** Burning becomes "On" with Paused/Out. Remove Report, Ship, flame-out and the batch queue. Keep the meltdown. Save/co-op fields. Files: `EngineCore.cs`, `CmdEngine.cs` (no Ship command; Relight), `Shift.cs` (report modal, stage end).
2. **View/HUD (0.75 day):** new burn panel (heat, bars/min, the bonus meter, the pause lamp). Remove the ship beam/lever glide. Files: `HudBurn.cs`, `HudV1.cs`, `EngineView.cs`, `EngineVoice.cs`.
3. **Raids, power, surges (0.5 day):** Director Noise per minute plus the 10-min cap (spec §7). `Power` lift from H, not ships. `Surges.OnShip` and `StrikeCall` need a new trigger. Files: `Director.cs`, `Fight.cs`, `Power.cs`, `Surges.cs`, `StrikeCall.cs`.
4. **Bot + tutorial (1 day):** BotPlayer's 39 engine calls become "keep it fed + rev when cool"; tutorial ship steps. Files: `BotPlayer.cs`, `Tutorial.cs`, `tutorial.csv`.
5. **Tests + new golden baseline + tuning pass (0.5-0.75 day):** `ReplayTests`, `RuleTests`, `SimTests`, `tools/bot/golden.py`.
- Slots, recipes (spec §5) and drill boxes (§6) are not in this estimate: +0.5-1 day.

## Where the test and the spec disagree
- **Speed vs supply:** the spec's speed curve assumes the engine is the bottleneck. With today's ore supply it isn't (see the surprise above).
- **Noise for the hot player:** measured 26.6/min against the spec's ~22, because the test holds it hot, right at the red. A steady tender measured 9.3 against ~12. Both are close enough to tune.
- **Not built in the test:**
  - drip crack mode (`smelt_crack_mode`);
  - slots > 1 (only the readout uses `smelt_slots`);
  - the 10-min raid gap (`smelt_raid_max_gap_min`);
  - drill boxes;
  - over-rev still uses today's red-margin rule only through the existing melt check.
- **Not in the spec:** power lift and drill surges still read ships. The test sends a once-a-minute virtual ship for them.

## One better idea
**Heat should be yield, not speed.** Keep the smelt speed fixed and a bit above the early ore supply (~10 bars/min, rising with slots). Let heat change only **bars per ore** (1 → 1.5 → 1.75) and **Noise**.
- Then revving always pays, even when the trays run empty: it turns scarce ore into more bars.
- The price is coal (fuel ×2-2.5) and raids (the roar).
- It's one clear trade ("burn coal and call raiders to stretch your ore") instead of a speed boost that mostly smelts an empty tray.
- Speed then becomes a research path (slots), like Factorio's furnace upgrades.

## Files on the branch
- `GrandEngine/Assets/_Game/Scripts/EngineCore.cs`, `Hud.cs`, `HudBurn.cs`, `Resources/Data/knobs.csv`
- `reports/playtest/2026-12-05_smelter_1_hot.png` (hot, ~68 bars/min line) and `2026-12-05_smelter_2_output_full.png` (the OUTPUT FULL pause). Both are from the first cut; the HUD line is the same in v2.
