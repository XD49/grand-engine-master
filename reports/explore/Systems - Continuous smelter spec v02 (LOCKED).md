# Continuous smelter spec v02 (LOCKED), rev 4
Systems, 2026-12-05. Coder 1 builds from this.
- **What the director decided:**
  - 13:50: LOCKED the loop.
  - 14:15: added the cycle.
  - 14:55: the ship ladder + the hard mindset.
  - 15:40: **the melt is skill, not luck** (a stress meter + a wall) and bars per ore = 1.
- Replaces v01 (DRAFT) and revs 1-3.
- **Mindset (director):** a hard survival game; start from hard, and playtest softens.
  - **100% = the optimum rate for the stage**, and everything else sits under it.
  - The engine is the bottleneck, so every player pushes into the red every time.
  - **Deep in the red, one miss can end it.**
- **Marks:** ★ = my pick where the lock left a number open. **LOCKED** = the director's yes.
- **Reference build:** `lab/smelter-continuous` c50b8527 + `reports/Coder - Throwaway smelter test.md` (on that branch).
- **Heat scale:** 0 cold · 30 idle · **80 red start** · **100 the wall** ★ · 120 red end. Charge k = (H − 30)/50.
- **No dice anywhere in the engine:** the same play always gives the same result.
  - **Gone:** the hidden random melt line (`RedGrace`, `LimitSd`, the Gaussian limit) and today's random red push (`RedPushLo`/`Hi` 3-5).

## 1. The cycle (LOCKED)
1. **Rev = charge a HOT LOAD.** Each shift is graded and adds a fixed heat step (§3). 1 coal per shift. Unshipped heat leaks to idle (60 s half-life).
2. **Ship (hold F) → BONUS STAGE:** a clear timer at the **ladder %** (§2). **1 bar per ore everywhere (LOCKED).** The red gives speed + a longer timer only.
3. **Timer ends → BASE STAGE:** 60% for 5 min.
4. **Base ends → COLD:** smelting stops; fuel and ore stay in. The **hand crank** (A2) is needed before you can rev again.
5. **Ship again during the bonus:** it replaces the running stage only if its timer is longer. No stacking. A shorter ship is refused and the heat stays.
6. **Full stress = a MELT:**
   - ALL of the load is lost and the engine cracks (integrity as today);
   - **45 s with no revs (LOCKED)**;
   - the running stage carries on;
   - stress resets to 0 (the engine vented).

## 2. The ship ladder (bonus speed)
| Ship at | Heat | **Bonus speed** | Bonus timer | Bars (1 slot) |
|---|---|---|---|---|
| Cold ship | under 50 (k < 0.4) | no bonus: straight to base 60% | — | 0 |
| Safe ship | 50-79 | **80%** | 150 s × k | ~24 at H 70 |
| Red entry | 80 | **90%** | 150 s | 34 |
| Deeper | 90 | 95% | 187 s | 44 |
| **The optimum = at the wall** ★ | **100** | **100%** | 225 s | **56** |
| Past the wall | 105 / 110 | 100% (cap) | 244 / 262 s | 61 / 66 |

- **Formula:** % = 90 + 10 × (H − 80)/20, capped at 100. That's +1% for every 2 heat, so the gauge reads 91, 92, 93...
- **Timer:** 150 s × (1 + (H − 80)/40). Past the wall it still grows a little, and that's the only reason to go past.
- **The gauge shows the % this ship would get.** The stress is never shown as a number (§4).

## 3. Shifts in the red: fixed heat steps (no random push)
| Grade | Below the red (heat) | **In the red (heat)** |
|---|---|---|
| Perfect | +15 | **+5** |
| Clean (good) | +10 | **+3** |
| Short (miss: early) | +4 | **+1** |
| Over-rev (miss: late) | +22 | **+6** |

- **80 → 100 takes 4 perfect shifts, ~7 clean ones, or a mix.** The optimum costs shifts (coal and time), and the timer to the next base stage keeps running.
- Knobs: `smelt_red_step_perfect` 5, `_clean` 3, `_short` 1, `_over` 6. The below-red steps stay `smelt_step_*`.

## 4. The stress meter + the wall (LOCKED idea; numbers ★)
- **Stress S runs from 0 to 100. At 100 the engine melts.**
- **Depth** d = (H − 80)/20: 0 at the red start, 1 at the wall.
- **Past the wall:** w = H − 100.

**Stress per shift:**

| Grade | Below the red | **In the red (80-100)** | **Past the wall (>100)** |
|---|---|---|---|
| Perfect | 0 | **0** | **15 + 2w** |
| Clean | 0 | **6 + 12d** (6 → 18) | **30 + 3w** |
| Miss (short or over) | 5 | **25 + 75d** (25 → **100**) | **100** (melts) |

**What that means:**
- **Perfect play reaches 100% with zero stress.** Then 2-4 perfect shifts past the wall are the bet for the longer timer.
- **All-clean to the wall:** ~7 shifts, ~80 stress. You get there, but with no room for a single miss.
- **Mixed (2 perfect + 4 clean):** ~60 stress, so one mid-red miss (~60) melts it.
- **A miss at the wall is 100:** **one miss ends it**, at any stress.
  - Deep in the red (d 0.75, H 95) a miss is 81, so it ends it unless you're near 0.
- **Below the red you learn for free:** only a miss costs anything (5).
- **The wall sits at the 100% point** ★. The optimum = the last heat before even perfect shifts cost stress.
  - The other option: wall at 96 with 100% at 100. That's harsher: the optimum always costs stress.

**Stress bleeding off:**
- ★ **It bleeds only out of the red,** at **20 per min**, and carries across ships.
- It doesn't reset on a ship. After a ship the heat drops to idle, so a normal 2.5-4 min gap clears 50-80.
- **Chaining red ships quickly** carries the stress into the next push. That's the pacing skill.
- **A melt or a cold engine** resets it to 0.

**Knobs:**
- `smelt_wall_h` 100;
- `smelt_stress_clean_lo/_hi` 6 / 18;
- `smelt_stress_miss_lo/_hi` 25 / 100;
- `smelt_stress_miss_cold` 5;
- `smelt_stress_wall_perfect` 15 (+2/heat), `smelt_stress_wall_clean` 30 (+3/heat);
- `smelt_stress_bleed_min` 20.

**Engine tolerance research (kept):** each level cuts all stress by **15%** (×0.85 / ×0.72 / ×0.61). It never moves the wall or the 100% point, so "the optimum needs near-perfect play" stays true.

**Co-op:** stress is engine (host) state. Any player can shift. The grade is judged by the host from the shifting player's timing.

## 5. The tells (no HUD number) — for Sound + Art
The tells rise with stress. Each one is louder or faster inside its band, and they stack.

| Stress | Sound (Sound dept) | Look (Art/VFX) |
|---|---|---|
| 0-24 | the clean run: pistons, chuff, roar | steady glow |
| **25-49** | a **steam hiss** at the joints (soft, then rising) | thin steam wisps at the bore seams |
| **50-74** | + a **rattle**: valve chatter, the guard plates buzzing | + **glow flicker** on the bore (slow, ~1 Hz) |
| **75-89** | + a **knock** (pinging, metal-on-metal, off the beat) | + fast flicker (~4 Hz), steam jets, a light camera shake |
| **90-99** | + a **groan**: deep metal creak, the hiss screaming | + white-hot pulses on the bore, sparks at the joints |
| **Melt** | a burst + crack | (today's meltdown) |

- **Per-shift cue:** a stress-adding shift plays a hit sized by the stress it added. A clean in the red = a small clank + puff. A miss = a bang + a steam burst. So the player reads every shift's cost on the spot.
- **Bleeding off:** the tells fade back down the bands as the stress bleeds (it's the same mapping).
- The tells follow S only, never heat, so the heat gauge and the stress tells don't read the same.

## 6. Rates per slot (100% = optimum = ore supply)
| Thing | Value | Knob |
|---|---|---|
| **100% (the optimum)** | **15 ore/min** (4.0 s per ore; stone furnace 3.2 s at ×0.8) = 15 bars | `smelt_ore_s` 4.0 |
| Ladder | cold 0 · safe 80 · red entry 90 · +1% per 2 heat · 100% at the wall | `smelt_pct_safe` 0.8, `smelt_pct_red` 0.9, `smelt_pct_max` 1.0 |
| Cold-ship cut-off | k < 0.4 | `smelt_min_load` 0.4 |
| Bonus timer | 150 s × (1 + (H − 80)/40); safe = 150 × k | `smelt_bonus_s` 150 |
| Base | 60% for 300 s | `smelt_base_frac` 0.6, `smelt_base_s` 300 |
| Coal | 1 per 8 ore; 1 per shift | `smelt_ore_per_coal` 8, `smelt_rev_coal` 1 |
| Melt cool-down | 45 s | `smelt_melt_cool_s` 45 |
| Empty / full / no coal | pauses; timers keep running | — |
| Slots | 1 → 2 → 3 → 4 (×1/2/3/4 to every rate) | `smelt_slots` |

## 7. Ore supply = the 100% rate
| Stage | When | Slots | **Supply = 100%** |
|---|---|---|---|
| 0: hand + 1 drill | 0-12 min | 1 | **15 ore/min** |
| 1: 2-3 drills on a belt | 12-30 min | 2 (~12-15 min) | **30** |
| 2: 4-5 drills | 30-90 min | 3 (~30 min) | **45** |
| 3: tier 2 | 90 min + | 4 | **60** |

| Player (per slot) | Average draw | Ore piling up | In 10 min |
|---|---|---|---|
| Rides one safe ship + the whole base, then cranks | ~59% | ~6/min | **~60** |
| Chains safe ships (80%) | 80% | 3/min | 30 |
| Chains red entries (90%) | 90% | 1.5/min | 15 |
| Chains at the wall (100%, perfect play) | 100% | 0 | 0 |

- **The engine is the bottleneck in every row but the last.** The ore piles up in the trays, then the drill boxes (50 / 150), and then the drills stop. That's the "push harder" signal, and nothing is lost.
- ★ **Tray size: 50 ore per ore type** (one Factorio stack). ⚠ `trays.csv` has no capacity today: the Coder adds `tray_cap` 50.
- **A backlog never clears at 100%.** For a softer playtest option, let past-wall ships run at 105-110% (`smelt_pct_max` 1.1).

## 8. Research: a longer bonus timer
| Step (working name) | Timer at red entry | Unlock | Cost (B2 keys) |
|---|---|---|---|
| — | 150 s | start | — |
| **Long burn I** | 190 s (×1.25) | tier 1, ~30 min | 50 Plug |
| **Long burn II** | 225 s (×1.5) | end of tier 1, ~1:30 | 75 Plug + 50 Cam |
| **Long burn III** | 300 s (×2) | tier 2 (expeditions) | 100 Plug + 100 Cam |

These lengthen the bonus only, never the %. The GM names them.

## 9. Re-pricing (rev 1-3 numbers stand)
- **Buildings and techs:** Factorio recipes for buildings; techs in B2 keys (Plug = 1 gear + 1 iron, 5 s; Cam = 1 arm + 1 belt, 6 s). The Lab is buildable from the start.
- **Raids and the stage quota:** bars ÷ `smelt_haul_div` 3.
- **Tech costs:**
  - 10 Plug each: Better belts / inserters / drills and Automation;
  - Slot 2: 25 Plug;
  - **Gun turrets: 20 Plug** (fight §15, LOCKED);
  - Electronics: 30 Plug;
  - Logistics: 75 Plug;
  - Slot 3: 75 Plug + 50 Cam.
- **Cut:** Charge sockets I-III and Engine capacity I-III.
- **Changed:** Engine tolerance → stress ×0.85 per level (§4). Fast smelting I → slot 2.
- **Starter upgrades (crank → cord → electric → auto restart):** this becomes a tier 1-2 line for the tech-tree talk.

## 10. Clips (LOCKED: 1 iron bar → 1 clip; fight §15: start 5 clips)
- Raid 1 needs ~18 crafted clips = ~18 bars, which is ~21-28% of the ~65-85 iron by 12 min.

## 11. Changes for Coder 1 (from the test branch)
- **Stage machine:** Bonus(pct, timer) → Base(0.6, 300 s) → Cold (A2 crank), plus `meltCool` 45 s.
  - A ship takes the % and the timer from H; it replaces the running stage only if its timer is longer.
- **Stress:** a float on the engine.
  - Each graded shift adds per §4; it bleeds 20/min while H < 80.
  - At ≥ 100: `ContinuousMelt()`. Reset on melt or cold.
  - Fixed red steps (§3) replace `GentleAdd`'s random push.
  - **Delete** `limit`, `grace`, `Prim.Gaussian` in the melt path, `RedGrace`, `LimitSd`, `ChargeLimitSd`.
- **Remove these knobs:**
  - the fading boost (`BoostNow`, `boostK`, `LoadBars`);
  - every `smelt_speed_*`, `smelt_yield_*`, `smelt_fuel_*`;
  - `smelt_bars_per_coal`, `smelt_boost_s`, `smelt_pilot_s`, `smelt_cool_s`;
  - the drip knobs.
- **New knobs:**
  - §3-4 (stress and red steps);
  - `smelt_ore_s` 4.0, `smelt_pct_safe` 0.8, `smelt_pct_red` 0.9, `smelt_pct_max` 1.0;
  - `smelt_min_load` 0.4, `smelt_bonus_s` 150;
  - `smelt_base_frac` 0.6, `smelt_base_s` 300;
  - `smelt_ore_per_coal` 8, `smelt_melt_cool_s` 45;
  - `tray_cap` 50.
- **HUD:**
  - "BONUS 94% 2:14" / "BASE 60% 3:40" / "COLD: crank it";
  - while charging: the % this ship would get;
  - **no stress number**. The tells go out as events/params, `EngineStress` 0..1 for Sound and VFX.
- **Noise (v01 §7):** floor 2 + 8k per min while charged (×1.5 in the red) + 1 per shift + 0.15 per bar. The raid gap cap is **8 min** (fight §15).
- **Telemetry:** `smelt_shift` (grade, H, stress added, S) and `smelt_melt` (S path). The bot can then aim at a skill level (e.g. 70% perfect) and the result is replayable.

## World rules check
- **Co-op:** ship, rev and crank are `Cmd`s. Stage, timers, %, stress and the cool-down are host engine state, and the host judges the grades. There's no modal. Deterministic, so replays and co-op agree. Pass.
- **Rule 5:** the rebuild freeze holds the timers, heat, stress and Noise. Pass.
- **Rule 6:** the heat edge moves at stage end (bars quota ÷ 3). Pass.
- **Player words:** working names; the GM names them.
  - The % is a gauge reading.
  - The stress is felt through engine tells, never shown as odds or a number. There's no chance anywhere.
  - No casino words. Pass.
- **Rules 1-4:** n/a.
