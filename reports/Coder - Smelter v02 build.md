# Coder 1 - Smelter v02 build (spec v02 LOCKED rev 4)

Branch `coder1/smelter` (from main 9ae20c35). Built from `reports/explore/Systems - Continuous smelter spec v02 (LOCKED).md`.
- **Phase 1** (cycle + ladder + crank + glide + stress meter): bdffdfc9 (rev 3 build), then 676cc2c2 (rev 4: stress meter + wall).
- **Phase 2** (re-pricing, section 9): not started. See the end of this file.

All of it sits behind `smelt_on`: 1 = continuous, 0 = the old burn-per-ship path, kept as it was.

## What is built (phase 1)
- **Cycle**
  - Light: hold F (first light only), at idle heat 30. The engine starts in BASE.
  - Stages: BASE 60% for 300 s, then COLD. A ship starts BONUS; when BONUS ends, it drops to BASE.
  - The engine stays lit after a ship. The load is spent and the heat goes back to 30.
  - Unshipped heat leaks with a 60 s half-life.
- **Ship ladder**
  - Charge k = (H-30)/50. Under k 0.4 there is no bonus, and the ship is refused.
  - Safe ship (H 50-79): 80% for 150 x k s.
  - Red (from H 80): 90%, +1% per 2 heat, 100% at the wall (H 100), capped. Timer: 150 x (1 + (H-80)/40).
  - A ship whose bonus would be shorter than the running one is refused, and the heat stays.
- **Shifts** (fixed steps, no dice). 1 coal each.

  | Grade | below the red | in the red |
  |---|---|---|
  | perfect | +15 | +5 |
  | clean | +10 | +3 |
  | short | +4 | +1 |
  | over | +22 | +6 |

- **Stress meter + wall** (rev 4)
  - Each landed shift adds stress by its grade and depth (section 4). At 100 the engine melts.
  - Perfect shifts are free up to the wall; past the wall even perfect costs 15 + 2w.
  - A miss at the wall costs 100: one miss ends it.
  - Stress bleeds 20/min only while the heat is below the red. It carries across ships, and resets on a melt or a cold engine.
  - Engine tolerance cuts all stress 15% per level (x0.85^level).
  - `EngineStress` (0..1) is public for Sound and Art. `StressAdded(engine, amount)` fires on every shift that costs stress (for the per-shift hit).
  - **No HUD number.** The existing tells now follow the stress only, never the heat:
    - `Tell` = 0.4 + 0.7 x stress, which drives the core glow, flicker, rumble, hum and rattle;
    - the lever's red pulse.
  - The banded tells (steam 25 / rattle 50 / knock 75 / groan 90) are for Sound + Art to build.
  - The random melt line is gone from the continuous path (no RollLimit, no smelt_red_grace).
  - Telemetry: `smelt_shift` (grade, heat, stress_added, stress) and `smelt_melt` (stress_path).
- **Melt**
  - The load is lost (heat back to 30) and the engine cracks as today. It also blacks out power (Power.OnMeltdown), as today.
  - No revs for 45 s; the running stage carries on.
  - At integrity 0 the engine goes dark and COLD.
- **Smelting**
  - 4 s per ore at 100%, scaled by the stage %. 1 bar per ore (LOCKED). 1 coal per 8 ore.
  - It pauses on NO COAL or NOTHING TO SMELT.
  - Noise: 8/min x k (x1.5 in the red), +1 per shift, +0.15 per bar. Haul += bars / 3.
  - Tray cap 50 (`tray_cap`).
- **A2 hand crank (cold start)**
  - A COLD engine can't be lit with F. Tap F at the lever to crank it.
  - Spin builds per tap, with a bonus for taps in time with the chuff, and bleeds off.
  - At each chuff (720 deg) with spin 0.6 or more, it catches 65% of the time and relights into BASE.
  - A dark engine (integrity 0) comes back at `jump_integrity` 10.
- **Rev mode (director's 13:05 notes)**
  - F at a running engine steps in (seated). Seated: Q + E charge, hold F to ship.
  - A short F tap or Esc always steps out. A fight or raid swoop, walking out of reach, or the engine going off also step you out.
  - Ship: the camera glides out to the B2 centre beam (the existing FCamCut glide), then rev mode ends by itself.
- **HUD**
  - Stage line: "BONUS 94% 2:14" / "BASE 60% 3:40" / "COLD: crank it", plus bars/min, ore, coal, the pause reason and NO REVS.
  - A stage timer bar, or the crank spin bar while cold.
  - Seated: "SHIP NOW: BONUS X% for m:ss".
- **Power** follows the bonus: Level = lerp(1, surge, the part of the bonus left).
- **Bot**
  - Cranks when cold.
  - Charges in BASE, or when the BONUS has under 25 s left, if it has 6+ coal and 6+ ore.
  - Revs to a target heat of 90-100. It ships early once the tells read stress 0.45 (`bot_stress_stop`).

## Knobs (defaults = Systems' picks)
| knob | default |
|---|---|
| smelt_bars_per_ore | 1 (LOCKED) |
| smelt_wall_h | 100 |
| smelt_red_step_perfect / clean / short / over | 5 / 3 / 1 / 6 |
| smelt_step_perfect / clean / short / over (below the red) | 15 / 10 / 4 / 22 |
| smelt_stress_clean_lo / hi, miss_lo / hi, miss_cold | 6 / 18, 25 / 100, 5 |
| smelt_stress_wall_perfect (+per_h), wall_clean (+per_h) | 15 (+2), 30 (+3) |
| smelt_stress_bleed_min, smelt_stress_tolerance_mult | 20, 0.85 |
| smelt_ore_s, slots, base_frac, base_s, bonus_s | 4, 1, 0.6, 300, 150 |
| smelt_pct_safe / red / max, smelt_min_load | 0.8 / 0.9 / 1.0, 0.4 |
| smelt_melt_cool_s, smelt_heat_half_s | 45, 60 |
| smelt_ore_per_coal, smelt_rev_coal, tray_cap | 8, 1, 50 |
| jump_crank_push / timing_mult / window_s / bleed / catch / catch_odds / rpm | 0.05 / 1.7 / 0.16 / 0.04 / 0.6 / 0.65 / 120 |
| jump_integrity | 10 |

Removed: `smelt_red_grace`, `smelt_pct_floor_h`, `smelt_pct_top_h`.

## Flags
- **The crank still has dice:** at a fast enough chuff, it catches 65% of the time (`jump_crank_catch_odds`, from the A2 spec). Rev 4 says "no dice anywhere in the engine". Set the knob to 1 to remove the dice. Systems or the Lead should decide.
- **Raid 1 is lost in bot 20:** 11 of 13 killed, 2 got away. On main 9ae20c35 it was held 13/13.
  - The bars / 3 haul makes raid 1 a 14-point raid.
  - On the rev 3 build (random melt line) it was also lost, 5 of 13 killed.
  - The bot is a balance probe here, not a verdict.
- **Not built:**
  - "Long burn" research (section 8).
  - The raid gap cap 8 min: there is no knob for it on main. It's probably in Coder 2's fight or Director files.
- **Kept as is:** first light is still hold F; only a cold restart needs the crank.
- **Old path:** `smelt_on 0` keeps the old random limit code. It is unused while smelt_on is 1, and can be deleted once the old path goes.

## Tests (rev 4, 676cc2c2)
- **Editor tests:** 54 pass, 0 fail, plus the 1 known skip. SmelterTests has 4 tests:
  - the ladder;
  - cycle / refuse / smelt / cold / crank;
  - melt (load lost, 45 s with no revs, stress vented);
  - stress (perfect is free to the wall, it costs past the wall, carries across a ship, bleeds 20/min, the tells follow it).
- **Tutorial:** PASS (steps 1..12, done).
- **Bot 20** (seed 2, 8x):
  - ships 6, melts 0, bars 223, coal 28, cranks 0;
  - shifts short/clean/perfect/over 4/19/18/2; ships at heat 89-101 (94-100%);
  - integrity 100; tier 1 Automation at 0:17;
  - raid 1 lost (11/13 killed).
  - Logs: `reports/playtest/2026-12-05_13-35_bot20.txt`.
- **Earlier, rev 3 build** (bdffdfc9, random melt line): ships 4, melts 2, bars 216, raid lost 5/13.

## Times (local clock)
- Phase 1 (rev 3 build: cycle, ladder, crank, glide, HUD, bot): start not logged (before a context reset); done 13:29, including tests and bots.
- Note: your message times (15:40, 15:58) run about 2.5 h ahead of this PC's clock.
- Rev 4 stress meter + wall: 13:30 to 13:39, including tests, the tutorial and bot 20.

## Phase 2: re-pricing (section 9), not started
Questions before I build it:
1. **Plug and Cam:**
   - Are they new items made in the Assembler (Plug = 1 gear + 1 iron bar, 5 s; Cam = 1 arm + 1 belt, 6 s)?
   - What are "arm" and "belt" as items? Today buildings are not items: they are placed from a bar cost.
2. **Who carries the keys:** does the Lab take keys by hand or by inserter, the way it takes parts today?
3. **Building recipes:**
   - "Factorio recipes" = drill 3 gear + 3 iron, belt 1 gear + 1 iron -> 2, chest 8 iron, ...
   - Is there a full table (inserter, assembler, lab, wall, turret, power)? Or should I take Factorio's and write it down for Systems to check?
4. **Cut techs:** cutting Charge sockets II-III and Engine capacity I-III changes the tier 1 pry-bar set count (RuleTests 18) and the tree layout. Is that OK?

Estimate once these are answered: about 2-3 h. That covers the items, recipes, tech costs, cut techs, the Lab taking keys, and bot + tutorial fixes.
