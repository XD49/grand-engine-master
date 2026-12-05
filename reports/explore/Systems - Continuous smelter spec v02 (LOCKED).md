# Continuous smelter spec v02 (LOCKED), rev 5.1
Systems, 2026-12-05. Coder 1 builds from this.
- **The director's decisions:**
  - 13:50: the loop, LOCKED.
  - 14:15: the cycle.
  - 14:55: the hard mindset.
  - 15:40: the melt is skill (stress + wall); 1 bar per ore.
  - **Rev 5:** the ladder is locked at safe 75 / red entry 80, along with the miss rules and past-the-wall rules.
- Replaces v01 (DRAFT) and revs 1-4.
- **Mindset:**
  - Hard survival: start from hard; the playtest softens.
  - **100% = the optimum rate for the stage**, and everything else sits under it.
  - The engine is the bottleneck, so every player pushes into the red. Deep in the red, one miss can end it.
- **Marks:** ★ = my pick where the lock left a number open. **LOCKED** = the director's yes.
- **References:** `lab/smelter-continuous`, `reports/Coder - Smelter v02 build.md` (phase 1 built on rev 4).
- **Heat scale:**
  - 0 cold · 30 idle · **80 red start** · **100 the wall** · 120 the timer cap · **125 hard melt**.
  - Charge k = (H − 30)/50.
- **No dice anywhere:** the same play always gives the same result.

## 1. The cycle (LOCKED, as in rev 4)
1. **Rev = charge a HOT LOAD.** Each shift is graded and adds a fixed heat step (§3). 1 coal per shift. Unshipped heat leaks to idle (60 s half-life).
2. **Ship (hold F) → BONUS STAGE:** a clear timer at the **ladder %** (§2). 1 bar per ore everywhere.
3. **Timer ends → BASE STAGE:** 60% for 5 min.
4. **Base ends → COLD:** smelting stops; fuel and ore stay in. The hand crank (A2) is needed before you can rev again.
5. **Ship again during the bonus:** it replaces the running stage only if its timer is longer. No stacking; a shorter ship is refused and the heat stays.
6. **MELT** at **full stress (100)** or at **H 125** (hard melt):
   - ALL of the load is lost and the engine cracks (integrity as today);
   - 45 s with no revs;
   - the running stage carries on;
   - stress resets to 0.

## 2. The ship ladder (LOCKED, back-loaded)
| Ship at | Heat | **Speed** | Timer mult ★ | Timer | **Bars per slot** (15 ore/min at 100%) |
|---|---|---|---|---|---|
| Cold ship | < 50 (k < 0.4) | none: base 60% | — | — | 0 (base only) |
| Safe | 50-79 | **75%** | k (0.4-0.98) | 60-147 s | 11-28 (**28** at H 79) |
| **Red entry** | 80 | **80%** | ×1.0 | 150 s | **30** |
| | 90 | **85%** | ×1.25 | 188 s | **40** |
| | 95 | **91%** | ×1.55 | 233 s | **53** |
| **The wall** | 100 | **100%** | ×2.0 | 300 s | **75** |
| Past the wall | 100-120 | 100% (cap) | ×2.0 + 0.4 per shift past the wall (§5) | up to ~540 s at 120 | up to ~135 |

**The speed between points:** straight lines between 80 / 85 / 91 / 100 at H 80 / 90 / 95 / 100.
- So it's +0.5% per heat from 80 to 90, +1.2% per heat from 90 to 95, and +1.8% per heat from 95 to 100.
- The gauge shows whole numbers.

**Re-check of the Lead's 28 / 30 / 40 / 46 / 75 against the real timer:**
- **With rev 4's linear timer** (150 × (1 + (H − 80)/40); 225 s at the wall), the bars come out **28 / 30 / 40 / 47 / 56**. The wall would only give 56, not 75.
- ★ **So the timer is back-loaded the same way as the speed:**
  - **timer mult = 1 + 5 × (speed − 0.8)**, which gives ×1 at red entry and ×2 at the wall.
  - That gives **28 / 30 / 40 / 53 / 75.** The wall is now 2.5× red entry, the safe ship slightly under red entry, and both speed and time grow toward the wall.
  - The other option: the linear timer (56 at the wall). That's a flatter reward, and fewer players would push.
- **Knobs:**
  - `smelt_pct_safe` 0.75, `smelt_pct_red` 0.80;
  - `smelt_pct_h90` 0.85, `smelt_pct_h95` 0.91, `smelt_pct_wall` 1.00;
  - `smelt_timer_slope` 5 (timer mult = 1 + slope × (pct − pct_red));
  - `smelt_bonus_s` 150;
  - `smelt_min_load` 0.4.

## 3. Shift heat steps (LOCKED: a miss never climbs faster than a perfect shift)
| Grade | Below the red (yellow) | **In the red / past the wall** |
|---|---|---|
| Perfect | +15 | **+5** |
| Clean | +10 | **+3** |
| Over-rev (miss) | **−5** ★ | **+2** |
| Short (miss) | **−5** ★ | **+1** |

- **Yellow misses lose heat** (LOCKED: "a miss loses a little heat"). ★ The loss is **−5**, about half a clean shift. With the shift it didn't gain, a miss puts you ~15-20 behind a perfect shift. That's the hard start.
  - The over-rev's old +22 is gone.
- **Red misses** use the locked small steps (+2 / +1). They lose ground compared with a perfect shift, and the depth stress (§4) is their real price.
- **80 → 100:** 4 perfect shifts, ~7 clean, and a miss there barely moves you.
- **Knobs:**
  - below the red: `smelt_step_perfect` 15, `smelt_step_clean` 10, `smelt_step_miss` −5;
  - in the red: `smelt_red_step_perfect` 5, `smelt_red_step_clean` 3, `smelt_red_step_over` 2, `smelt_red_step_short` 1.

## 4. Stress + the wall (rev 4, with the miss change)
- **Stress S runs 0-100; at 100 the engine melts.** Depth d = (H − 80)/20.

| Grade | Yellow (< 80) | **In the red (80-100)** | **Past the wall (> 100)** (LOCKED: by shift count) |
|---|---|---|---|
| Perfect | 0 | **0** | **by count:** 1st **+15**, 2nd **+20**, 3rd **+25**, 4th and later **+30** |
| Clean | 0 | **6 + 12d** (6 → 18) | **by count** (same as perfect) |
| Over-rev (miss) | **+10** (LOCKED) | **25 + 75d** (25 → 100) | **100: melts** (as in rev 4) |
| Short (miss) | **+10** (LOCKED) | **25 + 75d** | **100: melts** |

- **Past the wall it's by shift count (LOCKED, 13:50):** the 1st landed shift past H 100 costs +15, the 2nd +20, the 3rd +25, and every later one +30. Perfect and clean cost the same; a clean shift only climbs slower (+3 heat, not +5).
  - **The count resets** whenever the heat drops back to H 100 or below (a ship, a melt, or a leak).
  - **A miss past the wall melts** (stress 100), as in rev 4.
- **A miss deep in the red still ends it:** at H 95 a miss costs 81, and at the wall it costs 100.
- **Perfect play reaches 100% with zero stress.** All-clean play reaches it at ~80 stress, with no room for a miss.
- **Bleed:** 20 per min, only while H < 80. It carries across ships, and resets on a melt or a cold engine.
- **Engine tolerance:** ×0.85 per level, applied to all stress. The wall, the ladder and the H 125 hard melt don't move.
- **Knobs:**
  - `smelt_wall_h` 100, `smelt_hard_melt_h` 125;
  - `smelt_stress_miss_yellow` 10;
  - `smelt_stress_clean_lo` / `_hi` 6 / 18, `smelt_stress_miss_lo` / `_hi` 25 / 100;
  - `smelt_wall_stress_1` / `_2` / `_3` / `_4` 15 / 20 / 25 / 30 (the 4th value repeats for later shifts), `smelt_wall_stress_miss` 100;
  - `smelt_stress_bleed_min` 20, `smelt_tolerance_mult` 0.85.

## 5. Past the wall (LOCKED: time only)
- **The speed stays 100%.** Each landed shift past the wall adds **+20% of the base bonus timer** (★ additive: +30 s on the 150 s base, so +0.4 on the ×2 mult).
- **The timer stops growing at H 120.** At H 125 the engine melts, whatever the stress.
- **An example (all perfect from H 100):**
  - 4 perfect shifts → H 120, timer ×3.6 = 540 s, **stress 90** (15 + 20 + 25 + 30);
  - a 5th perfect shift → H 125 = melt.
  - So the full run needs **perfect play to the wall** (0 stress) and then 4 perfect shifts with stress at 10 or less going in. Any earlier clean shift in the red (6-18 each) forces you to stop at 2-3 shifts past the wall.
  - All-clean past the wall: 6-7 shifts to H 120, which is ≥ 150 stress, so it melts by the 5th shift.
  - **A miss past the wall melts.**
- **Knobs:** `smelt_wall_timer_add` 0.2 (share of the base timer per shift), `smelt_timer_cap_h` 120.

## 6. The tells (rev 4, unchanged) — for Sound + Art
| Stress | Sound | Look |
|---|---|---|
| 0-24 | the clean run | steady glow |
| 25-49 | a steam hiss at the joints | thin steam wisps |
| 50-74 | + a rattle (valve chatter) | + a slow glow flicker (~1 Hz) |
| 75-89 | + a knock (off-beat pinging) | + fast flicker (~4 Hz), steam jets, a light camera shake |
| 90-99 | + a groan (a deep creak; the hiss screaming) | + white-hot pulses and sparks |
| Melt | a burst + crack | today's meltdown |

- **Per-shift hit sized by the stress added:** a small clank for a clean shift in the red, a bang + steam burst for a miss.
- **New with rev 5:** a **yellow miss** plays a short **cough/stumble** (the heat loss), and **every shift past the wall** plays a heavy strain hit.
- The code drives these through `EngineStress` 0..1 and `StressAdded(engine, amount)`.
- There's no HUD number for stress. The HUD shows the % this ship would get, plus the timer.

## 7. Rates and supply (rev 4, unchanged)
**Rates:**
- **100% = 15 ore/min per slot** (`smelt_ore_s` 4.0).
- **Base:** 60% for 300 s (`smelt_base_frac` 0.6, `smelt_base_s` 300).
- **Coal:** 1 per 8 ore (`smelt_ore_per_coal` 8), plus 1 per shift (`smelt_rev_coal` 1).
- **Melt cool-down:** 45 s (`smelt_melt_cool_s` 45).
- **Trays:** hold 50 ore per type (`tray_cap` 50).
- **When empty, full or out of coal:** it pauses, and the timers keep running.

**Supply:**
- It's set at the 100% rate: **15 / 30 / 45 / 60** ore/min at slots 1 / 2 / 3 / 4.
- With the lower ladder, the backlog builds faster:

| Play pattern | Draw | Backlog |
|---|---|---|
| Rides one safe ship + the whole base | ~57% | ~6.5 ore/min (~65 per 10 min) |
| Chains safe ships | 75% | 3.75 ore/min |
| Chains red-entry ships | 80% | 3 ore/min |
| Chains ships at 95 | 91% | 1.35 ore/min |
| Chains ships at the wall | 100% | 0 |

- **When the backlog builds,** the trays fill, then the drill boxes, and then the drills stop. That's the "push harder" signal.
- **The softer playtest option** (supply cap above 100%): `smelt_pct_max` 1.1.

## 8. Research and re-pricing
- **Long burn I-III** (bonus timer ×1.25 / ×1.5 / ×2) on the old Refining spots.
- **Slots, keys and recipes:** see `reports/explore/Systems - Smelter phase 2 keys and recipes v01.md` (the answers to Coder 1's Q1-Q3).
- **Clips:** 1 iron bar → 1 clip (LOCKED).

## 9. What Coder 1 changes from rev 4 (phase 1 build)
- **The ladder:** a piecewise % (`smelt_pct_*`) and a back-loaded timer (`smelt_timer_slope`). These replace the 90 + 10 × (H − 80)/20 line and the linear timer.
- **Heat steps:**
  - yellow misses = −5 (`smelt_step_miss`), and the over-rev's +22 is gone;
  - red over-rev = +2 (was +6).
- **Stress:**
  - a yellow miss = +10 (was 5);
  - past the wall = **by shift count** +15 / +20 / +25 / +30 for any landed shift (count resets at H ≤ 100); a miss = 100 (melt). This replaces perfect 15 + 2w and clean 30 + 3w.
- **Past the wall:** +0.2 × the base timer per landed shift, the timer cap at H 120, and the **hard melt at H 125** (`smelt_hard_melt_h`).
- **Telemetry:** `smelt_shift` adds `past_wall` and `timer_mult`; `smelt_melt` adds `cause` (stress | hard_h).

## World rules check
- **Co-op:** ship, rev and crank are `Cmd`s. The stage, timers, %, stress and cool-down are host state, and the host judges the grades. It's deterministic. Pass.
- **Rule 5:** the rebuild freeze holds the timers, heat, stress and Noise. Pass.
- **Rule 6:** the heat edge moves at stage end (bars quota ÷ 3). Pass.
- **Player words:** working names; the GM names them. The % is a gauge; the stress is felt only through engine tells; no chance anywhere; no casino words. Pass.
- **Rules 1-4:** n/a.
