# Continuous smelter spec v02 (LOCKED), rev 3
Systems, 2026-12-05. The director **LOCKED the loop** (13:50), **added the cycle** (14:15), and **set the ship ladder + the hard mindset** (14:55). Coder 1 builds from this. Replaces v01 (DRAFT); rev 3 replaces rev 1 (ee5ac185) and rev 2.
- **Mindset (director):** a hard survival game. Start from hard; the playtest softens. **100% = the optimum rate for the stage**, and everything else sits under it. The engine is **the bottleneck**, so every player pushes into the red every time.
- **Numbers:** Factorio first, then the playtest. ★ = my pick where the lock left it open. **DIRECTOR** = his yes.
- **Reference build:** `lab/smelter-continuous` c50b8527 + `reports/Coder - Throwaway smelter test.md` (on that branch).
- **Heat scale (today's code, kept):**
  - 0 cold · 30 idle · **80 red start** · red end 120.
  - The hidden melt line = **96** (`RedStart` + `RedGrace` 16) + |N(0, 9)|, so its **average is ~103**.
  - Charge k = (H − 30)/50. Depth = (H − 80)/40 (`EngineCore.Depth`).

## 1. The cycle (locked)
1. **Rev = charge a HOT LOAD:** short 4 · clean 10 · perfect 15 · over 22 heat per shift, 1 coal per shift. Unshipped heat leaks to idle (60 s half-life).
2. **Ship (hold F) → BONUS STAGE:** a clear timer at the **ladder %** (§2).
3. **Timer ends → BASE STAGE:** 60% for 5 min.
4. **Base ends → COLD:** smelting stops, but fuel and ore stay in. It needs the **hand crank** (A2) before you can rev again.
5. **Ship again during the bonus:** the new stage replaces the running one **only if its timer is longer**. No stacking. A shorter ship is refused and the heat stays.
6. **A melt before the ship:** ALL of the load is lost, the engine cracks (hidden as today), and then **45 s with no revs** (DIRECTOR). The running stage carries on.

## 2. The ship ladder (DIRECTOR's 4 steps; the cut-offs are mine ★)
| Ship at | Heat | **Bonus speed** | Bonus timer | Bars (1 slot) | Chance to melt on the way |
|---|---|---|---|---|---|
| **Cold ship** | under 50 (k < 0.4) | **no bonus**: straight to base 60% | — | 0 (base only) | 0 |
| **Safe ship** | 50-79 | **80%** | 150 s × k (60-147 s) | ~24 at H 70 | 0 |
| **Red entry** | 80 | **90%** | 150 s | 34 | 0 |
| Deeper | 88 | 92.5% | 180 s | 42 | 0 |
| Deeper | 96 | 95% | 210 s | 50 | 0 (the hidden floor) |
| **The optimum** ★ | **100** | **100%** | 225 s | **56** | **~34%** |
| Past the optimum | 110 | 100% (cap) | 262 s | 66 | ~88% |

- **The % formula:**
  - 90 + 5 × (H − 80)/16 up to 95% at H 96;
  - then 95 + 5 × (H − 96)/4 up to **100% at H 100**;
  - capped at 100.
  - The gauge shows a whole number (91, 92, 93...). Small red pushes (1-5 heat) move it 1-2 points.
- ★ **Where 100% sits: H 100, the ceiling mean, ~3 heat under the average melt line.**
  - About **1 push in 3 melts before it reaches 100%.** The last 5% costs the most, which is where the bet is.
  - The other options: H 96 (no risk; too easy, since 96 is the fixed floor and players will learn it) / H 103 (the average melt line: 1 in 2 melt; too punishing for the *designed* rate).
- **The timer still grows with depth** (150 s × (1 + Depth); 300 s at the red end). **Bars per ore are dropped: 1 bar per ore everywhere (Factorio).** My call, and why:
  - Rev 2's bars-per-ore m pushed the bars rate **above** the optimum (150 bars, 4×). That breaks "100% is the top".
  - The timer only decides **how long you stay at your %**. It never beats 100%, so it's safe to keep, and it's what makes pushing past 100 still worth a little (a longer hold before you must rev again).
  - ⚠ **This changes a 13:50 lock** ("speed + more bars per ore"). The ladder % is the speed. **Needs the director's OK.**
- **Flag (hard):** the melt line never falls below 96, so **80-96 is risk-free**, and players will learn it.
  - ★ For the hard start: **`RedGrace` 16 → 12** (floor 92). Then reaching 100% melts ~3 in 5 and H 96 ~1 in 3. (At 10, it's ~3 in 4 and ~1 in 2: too much.)
  - It's one knob. The director decides whether that counts as "cracks hidden as today".

## 3. Rates per slot (100% = optimum = ore supply)
| Thing | Value | Knob |
|---|---|---|
| **100% (the optimum)** | **15 ore/min** (4.0 s per ore; stone furnace 3.2 s at ×0.8) = 15 bars | `smelt_ore_s` 4.0 |
| Bars per ore | **1** | — |
| Ladder | cold 0 / safe 80 / red entry 90 / → 100% at H 100 | `smelt_pct_safe` 0.8, `smelt_pct_red` 0.9, `smelt_pct_floor_h` 96 (95%), `smelt_pct_top_h` 100 |
| Cold-ship cut-off | k < 0.4 | `smelt_min_load` 0.4 |
| Bonus timer | 150 s × (1 + Depth); safe = 150 × k | `smelt_bonus_s` 150 |
| Base | 60% for 300 s | `smelt_base_frac` 0.6, `smelt_base_s` 300 |
| Coal | 1 per 8 ore; 1 per shift | `smelt_ore_per_coal` 8, `smelt_rev_coal` 1 |
| Melt cool-down | 45 s | `smelt_melt_cool_s` 45 |
| Empty / full / no coal | pauses; **timers keep running** | — |
| Slots | 1 → 2 → 3 → 4 (×1/2/3/4 to every rate) | `smelt_slots` |

## 4. Ore supply = the 100% rate: where the ore piles up
**The factory design rate = 15 ore/min per slot:**

| Stage | When | Slots | **Supply = 100%** |
|---|---|---|---|
| 0: hand + 1 drill | 0-12 min | 1 | **15 ore/min** |
| 1: 2-3 drills on a belt | 12-30 min | 2 (~12-15 min) | **30** |
| 2: 4-5 drills | 30-90 min | 3 (~30 min) | **45** |
| 3: tier 2 | 90 min + | 4 | **60** |

The bot reaches these supply targets. One drill makes 30/min at vein rate 1, so stage 0 asks for ~half a drill's run time plus hand mining.

**The backlog per slot for each kind of player:**

| Player | Average draw | Ore piling up | In 10 min |
|---|---|---|---|
| Rides one safe ship + the whole base, then cranks (~1 min) | ~59% | ~6 ore/min | **~60** |
| Chains safe ships (80%) | 80% | 3 ore/min | 30 |
| Chains red entries (90%) | 90% | 1.5 ore/min | 15 |
| Chains at 100% (H 100, the bet) | 100% | 0 | 0 |

- **The engine is the bottleneck in every row but the last.** Ore piles up in the trays, then in the drill boxes (50 / 150), and then the **drills stop**. The halted drills are the visible "push harder" signal. No ore is lost; it's waiting.
- ★ **Tray size: 50 ore per ore type** (one Factorio stack, about one relaxed cycle's backlog).
  - Then a relaxed player fills the trays by the 2nd cycle and the drill boxes by the 3rd. A red-chaining player never does.
  - ⚠ `trays.csv` has no capacity column today. The Coder adds `tray_cap` 50.
- **Can the player ever beat the backlog?** Only by chaining at 100%. That clears nothing (100% = supply), so **ore that has piled up stays piled up.** That's the hard version.
  - Softer option for the playtest: let past-100 ships (H > 100) run at 105-110% to eat the backlog (`smelt_pct_max` 1.0 → 1.1).

## 5. Research: a longer bonus timer (was "Slow fade")
| Step (working name) | Timer at red entry (×(1 + Depth) deeper) | Unlock | Cost (B2 keys) |
|---|---|---|---|
| — | 150 s | start | — |
| **Long burn I** | 190 s (×1.25) | tier 1, ~30 min | 50 Plug |
| **Long burn II** | 225 s (×1.5) | end of tier 1, ~1:30 | 75 Plug + 50 Cam |
| **Long burn III** | 300 s (×2) | tier 2 (expeditions) | 100 Plug + 100 Cam |

- Bonus only; the base stage stays 5 min. It never raises the %, so it fits "100% is the top".
- `smelt_bonus_s` × the research mult (`EngineTree`). The GM names the steps.

## 6. Re-pricing (rev 1/2 numbers stand; hard start)
- **Buildings:** Factorio recipes (★8). **Techs:** B2 keys (Plug = 1 gear + 1 iron, 5 s; Cam = 1 arm + 1 belt, 6 s). The Lab is buildable from the start.
- **Raid size / stage quota:** bars ÷ `smelt_haul_div` 3.

| Tech | **Keys (Factorio count)** |
|---|---|
| Better belts / inserters / drills, Automation | **10 Plug** each |
| Slot 2 | **25 Plug** |
| Gun turrets | **20 Plug** (hard: was 10; see the fight re-check) |
| Electronics | **30 Plug** |
| Logistics | **75 Plug** |
| Slot 3 | **75 Plug + 50 Cam** |

- **Cut:** Charge sockets I-III and Engine capacity I-III.
- **Kept:** Engine tolerance (raises the melt floor: the main relief valve for the hard red). Fast smelting I becomes slot 2.
- **Starter upgrades (crank → cord → electric → auto restart):** now every cycle ends cold, so this is a tier 1-2 line for the tech-tree talk.
- **Hard start, no halving in advance.** Halve only if bot 20 misses Automation by ~30 min.

## 7. Clips (DIRECTOR: 1 iron bar → 1 clip)
- **Iron by 12 min:** at 1 slot and ~60-80% draw, ~110-140 bars, ~60% iron, so **~65-85 iron**.
- **Raid 1:** ~230 rounds. With the hard start of 5 clips (see the fight re-check), that's **~18 crafted = ~18 bars ≈ 21-28% of the iron**. Inside 15-30%, at the hard end.

## 8. Changes for Coder 1 (from the test branch)
- **Stage machine:** Bonus(pct, timer) → Base(0.6, 300 s) → Cold (A2 crank). Plus `meltCool` 45 s.
  - A ship computes the % from the ladder and the timer from Depth/k; it replaces the running stage only if its timer is longer.
- **Remove:**
  - the fading boost (`BoostNow`, `boostK`, `LoadBars`);
  - every `smelt_speed_*`, `smelt_yield_*`, `smelt_fuel_*`;
  - `smelt_bars_per_coal`, `smelt_boost_s`, `smelt_pilot_s`, `smelt_cool_s`;
  - the drip knobs.
- **New knobs:** `smelt_ore_s` 4.0, `smelt_pct_safe` 0.8, `smelt_pct_red` 0.9, `smelt_pct_floor_h` 96, `smelt_pct_top_h` 100, `smelt_pct_max` 1.0, `smelt_min_load` 0.4, `smelt_bonus_s` 150, `smelt_base_frac` 0.6, `smelt_base_s` 300, `smelt_ore_per_coal` 8, `smelt_melt_cool_s` 45, `tray_cap` 50.
- **HUD:** "BONUS 94% 2:14" / "BASE 60% 3:40" / "COLD: crank it". While charging, the gauge shows **the % this ship would get**. That's the bet, in plain view.
- **Noise (v01 §7):** floor 2 + 8k per min while charged (×1.5 in the red) + 1 per shift + 0.15 per bar. The raid gap cap drops 10 → **8 min** (hard). Power lift and drill surges read the real ship event.

## World rules check
- **Co-op:** ship, rev and crank are `Cmd`s. The stage, the timers, the % and the cool-down are host engine state. Any player can crank. No modal. Pass.
- **Rule 5:** the rebuild freeze holds the timers, heat and Noise. Pass.
- **Rule 6:** the heat edge moves at stage end (bars quota ÷ 3). Pass.
- **Player words:** working names only; the GM names them.
  - The % is a gauge reading, not odds. The melt line stays hidden as today (a known risk, never shown as a chance).
  - No casino words. Pass.
- **Rules 1-4:** n/a.
