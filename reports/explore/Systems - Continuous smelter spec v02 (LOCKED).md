# Continuous smelter spec v02 (LOCKED)
Systems, 2026-12-05 (after the 13:15 talk). The **director LOCKED the loop** (Lead's message, 13:50). Coder 1 builds from this. Replaces v01 (DRAFT).
- **The numbers follow Factorio first (the director's rule) and get tuned in playtest.** Rows marked ★ are my picks where the lock left a number open.
- **Reference build:** the throwaway `lab/smelter-continuous` at c50b8527 (v3: rev = charge, hold F = ship, melt loses the charge) and `reports/Coder - Throwaway smelter test.md` on that branch. v02 keeps v3's code shape (`BoostNow`, `LoadBars`, `ContinuousShip`, `ContinuousMelt`).
- **Heat scale (kept):** 0 cold · 30 idle · 80 red start · the hidden limit inside the red. `t` = (H − 30)/50.

## 1. The loop (locked)
1. **Base smelting always runs**, even while you rev and ship. It runs a bit **below** the ore supply at every stage, so the trays slowly back up. Revving is what keeps the factory up to speed.
2. **Revving charges a HOT LOAD.** The heat above idle *is* the load. A bigger load comes in the red. The rev itself doesn't change the smelt speed.
3. **Shipping (hold F) releases the load into the smelter below.** It gives speed and more bars per ore, fading linearly to base over **150 s**. A research path makes it last longer.
4. **A melt before you ship loses ALL of the load** (no bonus), and the engine cracks. Then a **cool-down** follows: no revving.
5. **The 10 starred details** (agenda 1b) hold, and **cracks stay hidden** as today (1c). The drip mode is cut.

## 2. Numbers
| Thing | Value | Knob | Factorio reference / why |
|---|---|---|---|
| Base speed per slot | **×0.5 → 9.4 bars/min** (6.4 s/bar) | `smelt_speed_base` 0.5 (was `_idle`), `smelt_bar_s` 3.2 | Stone furnace 3.2 s/plate at half speed. Coder's test measured 9.5 |
| Slots (base speed) | 1 → 2 → 3 → 4 = 9.4 / 18.8 / 28 / 38 per min | `smelt_slots` + research | Like more furnaces. Timings in §3 |
| Charge per shift | short 4 · clean 10 · perfect 15 · over 22 | `smelt_step_*` | v01, kept. ~5 clean shifts = a full load |
| Coal per shift | 1 | `smelt_rev_coal` | — |
| Unshipped heat | fades with a 60 s half-life (the load leaks) | `smelt_heat_half_s` | v01. Ship it or lose it slowly |
| Boost at ship, full load (k = 1) | speed **×2.0**, bars per ore **×1.5**, fuel ×2 | `smelt_speed_hot`, `smelt_yield_hot`, `smelt_fuel_hot` | Steel furnace = ×2 speed |
| Boost at ship, from the red | speed **×2.5**, bars per ore **×1.75**, fuel ×2.5 | `smelt_*_red` | The red pays more |
| Boost length | **150 s** linear fade, k = charge t | `smelt_boost_s` 150 | Locked |
| Ship on top of a boost | k = min(1, left + new), timer restarts | (v3 code) | Kept |
| Bars per coal at ×1 fuel | 8 | `smelt_bars_per_coal` | Stone furnace ~14; ours is the only furnace |
| **Melt cool-down** ★ | **45 s**, no revs (base smelting carries on) | `smelt_melt_cool_s` 45 | See §4 |
| Pause (empty or full) | keeps fuel, holds heat 120 s, then cools 60 s | `smelt_pilot_s`, `smelt_cool_s` | v01 ★1-2, kept |
| Drill box | 50 / big 150 | `drill_box`, `bigdrill_box` | ★9 |

**What one full load is worth (1 slot, trays stocked):**

| Shipped from | Bars in 150 s | Base would give | **Extra bars** | Ore used | Extra ore from the trays |
|---|---|---|---|---|---|
| Red start (k = 1) | 45 | 23.5 | **+21.5** | 35 | +12 |
| The red | 59 | 23.5 | **+35** | 41 | +18 |
| Half load (k = 0.5) | 33 | 23.5 | +10 | 29 | +6 |

These numbers scale with slots (×2 at 2 slots). **Speed works by eating the tray backlog; yield turns it into more bars.** So a load is worth the most when the trays are full (that's Coder 1's point, now built in).

## 3. Base below supply, stage by stage (the bot checks it)
| Stage | When | Expected ore supply (bot target) | Base smelt | Base ÷ supply | Backlog grows |
|---|---|---|---|---|---|
| 0: hand + 1 drill | 0-12 min | ~11 / min | 1 slot, 9.4 | 85% | ~1.6 ore / min |
| 1: 2-3 drills on a belt | 12-30 min | ~22 | **2 slots** (research ~12-15 min) ★, 18.8 | 85% | ~3 |
| 2: 4-5 drills | 30-90 min | ~33 | 3 slots (~30 min) ★, 28 | 85% | ~5 |
| 3: tier 2 | 90 min + | ~45 | 4 slots, 38 | 85% | ~7 |

- **The aim:** about one full load every 6-8 min clears the backlog. That's roughly one ship per raid cycle.
- **Slot 2 moves earlier** than v01 (it was Automation at ~25 min) to keep the base at ~85% in stage 1.
- **If the player overbuilds drills:** the trays fill, then the drills' boxes (50) fill. That's the visible "rev it" signal, and nothing is lost.
- **The tray size must hold a backlog:** ≥ ~60 ore per ore type. ⚠ That needs a check against `trays.csv` / D3 (the Coder or LD).
- **The bot target is ore supply per stage.** If the bot's real supply differs, re-set `smelt_speed_base` to 0.85 × supply (one knob).

## 4. Melt cool-down (new, my proposal)
- ★ **45 s.** For 45 s after a melt you can't rev: the lever is locked, with a hissing, steaming engine (sound/VFX to Sound/Art). Base smelting carries on.
  - Why 45 s: long enough that you can't melt, rev and melt again in a row (no chasing the loss), short enough that it doesn't feel like a time-out. It's ~30% of a boost window, and about the time a 5-shift charge takes.
- The other options: **30 s** (lighter; the crack alone is the price) / **90 s** (heavier; a melt costs you most of a raid cycle).
- **Co-op:** the cool-down belongs to the engine (host state), not to one player.

## 5. Research: a longer boost (new, for expeditions)
| Step (working name) | Boost lasts | Unlock | Cost (B2 keys) |
|---|---|---|---|
| — | 150 s | start | — |
| **Slow fade I** | 210 s (+40%) | tier 1, ~30 min (with 3 slots) | 50 Plug |
| **Slow fade II** | 300 s (×2) | end of tier 1, ~1:30 | 75 Plug + 50 Cam |
| **Slow fade III** | 450 s (×3) | tier 2 (expeditions) | 100 Plug + 100 Cam |

- ★ **The same peak, a longer fade:** the boost lasts longer and gives more bars, so it's a real upgrade.
  - The other option: stretch the same total bars over a longer time (pure "lasts while away", no gain).
- **Knob:** `smelt_boost_s` is multiplied by the research (`EngineTree`), like `SmeltMult`.
- The GM names the steps.

## 6. Re-pricing for ~3× more bars
- **Why ~3×:** yield goes 0.3 → 1.0 for the same ore.
- **The rule:**
  - Buildings use Factorio recipes (v01 §5, ★8): drill = 3 gear + 3 iron, belt = 1 gear + 1 iron → 2, chest 8 iron, and so on.
  - Techs pay in **B2 keys** (Plug = 1 gear + 1 iron, 5 s; Cam = 1 arm + 1 belt, 6 s). The Lab is buildable from the start.
  - Raid size and the stage quota: bars ÷ `smelt_haul_div` 3.

| Tech (techs.csv) | Today (bars) | Today ×3 (if not keys) | **v02 (keys, Factorio count)** | Factorio |
|---|---|---|---|---|
| Better belts / inserters | ~17 | 51 | **10 Plug** (30 iron) | 10 red |
| Better drills | ~14 | 42 | **10 Plug** | — |
| Automation | ~79 | 237 | **10 Plug** | 10 red |
| Slot 2 (was Batch queue I) | ~34 | 102 | **25 Plug** ★ (earlier than v01's 50) | — |
| Logistics | ~105 | 315 | **75 Plug** | 75 red |
| Electronics | ~120 | 360 | **30 Plug** | 30 red |
| Gun turrets | (fight spec) | — | **10 Plug** | 10 red |
| Slot 3 | — | — | **75 Plug + 50 Cam** | — |
| Tier-2 rows (Circuit/Aurite rows) | — | ×3 the iron/copper parts | keys + their own parts | — |

- **Charge sockets I-III and Engine capacity I-III are cut** (there are no rounds).
- **Engine tolerance stays:** it moves the hidden limit and so makes the red safer. **Fast smelting I becomes slot 2.**
- **Building costs in `GameState.BuildCost`/`UpgCost`:** these are coin-style numbers. They get Factorio parts, so a row-by-row list comes with the build PR.
- **Before the bots run:** these are Factorio-first starts. If bot 20 can't reach Automation by ~25 min, halve the key counts.

## 7. The clip cost: a trade-off for the director
Factorio's magazine is 4 iron plates for 10 rounds.
- **Raid 1 needs ~230 rounds** (fight spec §0, pistol only, 70% hits).
- You start with 10 clips, so you craft **~13 more**.
- **Iron by 12 min** ≈ 70 bars (1 slot base + 1-2 loads, ~60% iron).

| Clip cost | Raid 1 iron | Share of iron by 12 min | Feel |
|---|---|---|---|
| 4 bars / clip (Factorio) | ~52 | **~75%** | Ammo starves research. Raid 1 can stop the factory |
| 2 bars / clip | ~26 | ~37% | Raids hurt the factory noticeably |
| ★ **1 bar / clip** | ~13 | **~19%** | Inside the 15-30% target. Running close is still possible |
| 1 bar → 2 clips (fight spec v01) | ~7 | ~9% | Ammo barely matters |

- ★ **Pick: 1 iron bar → 1 clip** (10 rounds).
  - Factorio's 4 plates assume dozens of furnaces. Ours is one engine, so a clip at Factorio's *share* of iron is ~1 bar.
  - The share falls as supply grows (raid 3 at ~30 min: ~10%). Turrets and later raids keep ammo relevant.
- **Knob:** `clip_per_iron` 1 (was 2). The tutorial's "make 10 clips" now costs 10 bars.

## 8. Changes from v01 (for Coder 1)
- **Gone:**
  - live speed/yield from heat (heat is now only the load + Noise);
  - the drip crack mode (`smelt_crack_mode`, `_grace_s`, `_drip`, `_melt_h`);
  - "no ship" (F now ships).
- **New knobs:** `smelt_boost_s` 150, `smelt_melt_cool_s` 45, `smelt_speed_base` 0.5 (replaces `smelt_speed_idle`).
  - The test branch's 0.24 / 0.53 / 0.67 were test slow-downs. Go back to 0.5 base and ×2 / ×2.5 *relative to base*: boost speed = base × lerp(1, 2 or 2.5, k).
- **Noise (v01 §7, kept):** floor 2 + 8t per min while charged (×1.5 red) + 1 per shift + 0.15 per bar. The 10-min raid gap stays (not built in the test).
- **Power lift / drill surges:** these read the **ship** again (the real ship event), so the test's once-a-minute virtual ship is gone.

## World rules check
- **Co-op:** ship, rev and relight are `Cmd`s. The load, the boost and the cool-down are engine (host) state, and the rev timing is checked by the host. There's no modal screen. Pass.
- **Rule 5:** the rebuild freeze holds heat, the boost and Noise in the engine zone. Pass.
- **Rule 6:** the heat edge moves at stage end (the bars quota ÷ 3). Pass.
- **Player words:** "hot load", "ship" and "boost" are working names. The GM names them, with no casino words: the load is a charge, not a stake. Pass.
- **Rules 1-4:** n/a.
