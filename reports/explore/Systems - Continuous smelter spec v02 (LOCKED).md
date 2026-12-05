# Continuous smelter spec v02 (LOCKED), rev 2
Systems, 2026-12-05. The director **LOCKED the loop** (13:50) and then **added the cycle and picked the options** (Lead's message, 14:15). Coder 1 builds from this. Replaces v01 (DRAFT), and this rev replaces the "fading boost" in v02 rev 1 (ee5ac185).
- **Numbers:** Factorio first (the director's rule), then tuned in playtest. ★ = my pick where the lock left a number open. **DIRECTOR** = his yes.
- **Reference build:** the throwaway `lab/smelter-continuous` at c50b8527 (rev = charge, hold F = ship, melt loses the charge) and `reports/Coder - Throwaway smelter test.md` on that branch.
- **Heat scale (kept):** 0 cold · 30 idle · 80 red start · the hidden limit inside the red · red end ~120 (`RedEnd`).
  - **Charge** k = (H − 30)/50, clamped to 0..1.
  - **Red depth** m = 1 + `Depth` (today's `EngineCore.Depth` = (H − RedStart)/(RedEnd − RedStart)), so **×1 at the red start, ×2 at the deepest push**.

## 1. The cycle after a ship (locked)
1. **Rev = charge a HOT LOAD.** The heat above idle is the load. Each shift adds a fixed step (short 4 · clean 10 · perfect 15 · over 22) and costs 1 coal. Unshipped heat leaks back to idle with a 60 s half-life.
2. **Ship (hold F) → BONUS STAGE.** A **clear timer**, not a fade. The engine runs at the **designed rate**.
   - The red depth **m multiplies both** the bars per ore **and** the timer: 2.5 min at the red start, up to 5 min at the deepest push.
3. **Timer ends → BASE STAGE** for 5 min, at **60% of the bonus rate**.
4. **Base ends → COLD.** Smelting stops fully, but the fuel and ore stay in. A cold engine needs the **hand crank start** (A2, `reports/Design - hand crank.md`) before it can be revved again.
5. **Ship again during the bonus:** the new timer **replaces** the time left, but only if it's longer. **There's no stacking.** If the new load is shorter, the ship is refused and the heat stays, so you can keep charging. A ship during the base stage always starts a new bonus.
6. **A melt before you ship** loses ALL of the load, and the engine cracks (cracks hidden as today). Then comes a **45 s cool-down: no revving** (DIRECTOR). Whatever stage is running carries on.
7. **The 10 starred details** (agenda 1b) hold.

## 2. Numbers (per slot)
| Thing | Value | Knob | Factorio / why |
|---|---|---|---|
| **Bonus ore rate** (the designed rate) | **15 ore/min** (4.0 s per ore) | `smelt_ore_s` 4.0 | Stone furnace 3.2 s at ×0.8 ★ |
| Bonus bars per ore | **m** (1 at the red start → 2 at the deepest push) | `smelt_red_max` 2 | Factorio: 1 ore = 1 plate. The red is the "more bars per ore" |
| **Bonus timer** | **150 s × m** (2.5 → 5 min) ★ | `smelt_bonus_s` 150 | Locked 2.5-3 min. ★ 150 s; 180 s if it feels short |
| A ship below the red start | timer × k, bars per ore 1. Refused under k 0.2 ("no hot load") ★ | `smelt_min_load` 0.2 | A half load = half the time |
| **Base rate** | **60%** = 9 ore/min, 1 bar per ore | `smelt_base_frac` 0.6 | Locked |
| **Base length** | **300 s** | `smelt_base_s` 300 | Locked "~5 min" |
| Cold | 0. Needs the hand crank (A2) | (A2 knobs) | Locked |
| Coal | **1 per 8 ore smelted**, at any rate. The red's extra bars cost no coal | `smelt_ore_per_coal` 8 | Fuel follows the work done. The price of the red is the risk |
| Coal per shift | 1 | `smelt_rev_coal` | — |
| Melt cool-down | **45 s** | `smelt_melt_cool_s` 45 | DIRECTOR |
| Empty / full / no coal | smelting **pauses**, **the timers keep running** ★ | — | A starved bonus is wasted, so keep the trays fed |
| Slots | 1 → 2 → 3 → 4 (each multiplies every rate) | `smelt_slots` + research | Like more furnaces |
| Drill box | 50 / big 150 | `drill_box`, `bigdrill_box` | ★9 |

**What one ship is worth (1 slot, trays stocked):**

| Shipped at | Bonus timer | Ore used | **Bars** | Coal | Then the base stage |
|---|---|---|---|---|---|
| Half charge (k 0.5) | 75 s | 19 | 19 | 2.3 | +45 bars over 5 min (45 ore, 5.6 coal) |
| **Red start (m 1)** | 150 s | 37.5 | **37.5** | 4.7 | the same |
| Typical red (m 1.5; the limit averages ~100) | 225 s | 56 | **84** | 7 | the same |
| Deepest push (m 2) | 300 s | 75 | **150** | 9.4 | the same |

- **The red pays m² in bars** (more per ore × longer), so a deep push is worth 4× a red-start ship. The prices are the hidden limit (melt = load lost + crack + 45 s), the Noise from the bars (150 bars ≈ +22 Noise), and the ore the long bonus eats.
- **A whole cycle at the red start:** 37.5 + 45 = 82.5 bars in 7.5 min (11/min), ~15 coal with the shifts, then a hand crank.

## 3. Where the ore supply sits (re-check)
★ **Supply ≈ 80% of the bonus ore rate:** below the bonus, above the base.

| Stage | When | Slots | Bonus draw | Base draw | **Supply target (bot)** | v02 rev 1 estimate |
|---|---|---|---|---|---|---|
| 0: hand + 1 drill | 0-12 min | 1 | 15 | 9 | **~12** | ~11 |
| 1: 2-3 drills on a belt | 12-30 min | 2 (research ~12-15 min) | 30 | 18 | **~24** | ~22 |
| 2: 4-5 drills | 30-90 min | 3 (~30 min) | 45 | 27 | **~36** | ~33 |
| 3: tier 2 | 90 min + | 4 | 60 | 36 | **~48** | ~45 |

What that means in play:
- **During the bonus,** the engine eats ~25% more ore than arrives, so the trays run down.
- **During the base stage,** it eats 75% of what arrives, so the trays fill (+3 ore/min per slot, ~15 per base stage).
- **A relaxed tender** (ship at the red start, ride the whole base): the average draw is 73% of the bonus rate, just under the supply. The trays creep up, so nothing is starved.
- **A tight tender** (ships again as each bonus ends): the draw is 100% of the bonus rate. The trays run dry and the engine pauses for ore. That's the cue to **build more drills**, and it's the Factorio shape: the engine outruns the miners.
- **A deep-red push** (m 2, 5 min) needs ~15 ore from the trays on top of the supply. So **a full tray before a push** is the plan, and the base stage is what fills it.
- **The bonus rate is the "designed" factory rate.** Building drills to the full bonus rate rewards the tight tender. That's the ladder.
- **Tray size:** must hold ≥ ~40-60 ore per type. ⚠ That needs a check against `trays.csv` / D3.
- **If the bot's supply differs,** re-set `smelt_ore_s` so that supply ≈ 0.8 × the bonus rate (one knob).

## 4. Research: a longer bonus timer (replaces "Slow fade")
| Step (working name) | Bonus timer at the red start (×m in the red) | Unlock | Cost (B2 keys) |
|---|---|---|---|
| — | 150 s (up to 300) | start | — |
| **Long burn I** | 190 s (×1.25; up to 6.3 min) | tier 1, ~30 min | 50 Plug |
| **Long burn II** | 225 s (×1.5; up to 7.5 min) | end of tier 1, ~1:30 | 75 Plug + 50 Cam |
| **Long burn III** | 300 s (×2; up to 10 min) | tier 2 (expeditions) | 100 Plug + 100 Cam |

- It lengthens the bonus only, not the base stage (5 min).
- Longer = more bars at the same rate, so it's a real upgrade, and it lets you go far from the engine.
- **Knob:** `smelt_bonus_s` × the research mult (`EngineTree`), like `SmeltMult`. The GM names the steps.

## 5. Re-pricing for the extra bars (v02 rev 1 numbers stand)
- **Buildings:** Factorio recipes (v01 §5, ★8): drill = 3 gear + 3 iron, belt = 1 gear + 1 iron → 2, chest 8 iron, and so on.
- **Techs:** paid in **B2 keys** (Plug = 1 gear + 1 iron, 5 s; Cam = 1 arm + 1 belt, 6 s). The Lab is buildable from the start.
- **Raid size and the stage quota:** bars ÷ `smelt_haul_div` 3.

| Tech | Today (bars) | **v02 (keys, Factorio count)** | Factorio |
|---|---|---|---|
| Better belts / inserters / drills | ~14-17 | **10 Plug** | 10 red |
| Automation | ~79 | **10 Plug** | 10 red |
| Slot 2 (was Batch queue I) | ~34 | **25 Plug** | — |
| Gun turrets | — | **10 Plug** | 10 red |
| Electronics | ~120 | **30 Plug** | 30 red |
| Logistics | ~105 | **75 Plug** | 75 red |
| Slot 3 | — | **75 Plug + 50 Cam** | — |

- **Cut:** Charge sockets I-III and Engine capacity I-III (there are no rounds).
- **Kept:** Engine tolerance (the red is safer, so deeper m). Fast smelting I becomes slot 2.
- **Starter upgrades (hand crank → cord → electric → auto restart):** they now matter every cycle, because a cold engine needs the crank every ~10 min. That's a tier 1-2 research line for the tech-tree talk. Not costed here.
- **If bot 20 can't reach Automation by ~25 min,** halve the key counts.

## 6. Clips (DIRECTOR: 1 iron bar → 1 clip)
- **The knob:** `clip_per_iron` 1 (was 2). A clip = 10 rounds; start with 10 clips.
- **Raid 1:** ~13 crafted clips = **13 iron bars**.
- **Iron by 12 min:** ~65-80 bars (1 slot, ~100-130 bars total, ~60% iron). So raid 1 takes **~16-20%** of the iron, inside the 15-30% target.
- **The tutorial's "make 10 clips"** = 10 bars.

## 7. Changes for Coder 1 (from the test branch)
- **Replace** the fading boost (`BoostNow`, `boostK`, `LoadBars`) with a **stage machine**:
  - Bonus(timer, m) → Base(300 s) → Cold.
  - Plus `meltCool`.
  - Ship = replace the timer only if it's longer.
- **Cold:** routes into A2's crank start; F relight is not enough.
- **Remove the knobs:**
  - `smelt_speed_idle/_hot/_red`, `smelt_yield_hot/_red`, `smelt_fuel_hot/_red`, `smelt_bars_per_coal`;
  - `smelt_boost_s`, `smelt_pilot_s`, `smelt_cool_s`;
  - the drip-crack knobs.
- **New knobs:** `smelt_ore_s` 4.0, `smelt_bonus_s` 150, `smelt_red_max` 2, `smelt_min_load` 0.2, `smelt_base_frac` 0.6, `smelt_base_s` 300, `smelt_ore_per_coal` 8, `smelt_melt_cool_s` 45.
- **Bars per ore uses a meter, not a roll:** it carries the fraction (m 1.5 = 1 bar, then 2, then 1...).
- **The HUD** shows the stage and the time left: "BONUS 2:14 ×1.4" / "BASE 3:40" / "COLD: crank it".
- **Noise (v01 §7, kept):** floor 2 + 8k per min while charged (×1.5 in the red) + 1 per shift + 0.15 per bar. The 10-min raid gap stays. Power lift and drill surges read the real ship event.

## World rules check
- **Co-op:** ship, rev and crank are `Cmd`s. The stage, the timers, m and the cool-down are engine (host) state. The rev timing is checked by the host, and the crank can be done by any player. There's no modal screen. Pass.
- **Rule 5:** the rebuild freeze holds the timers, heat and Noise in the engine zone. Pass.
- **Rule 6:** the heat edge moves at stage end (the bars quota ÷ 3). Pass.
- **Player words:** "hot load", "bonus" and "base" are working names. The GM names them, with no casino words. The red depth is a gauge, not odds, and the bars-per-ore meter is shown, not rolled. Pass.
- **Rules 1-4:** n/a.
