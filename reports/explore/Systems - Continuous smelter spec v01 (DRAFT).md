# Continuous smelter spec v01 (DRAFT)
Systems, 2026-12-05. **DRAFT, PROPOSED; nothing is locked.** It's built on the Lead's picks to Q1-Q10 in `reports/Lead - Smelter change plan (for the 13-15 talk).md`, for the 13:15 talk and for Coder 1's throwaway Lab test on `lab/smelter-continuous`.
- **ROADMAP:** M1 "the engine" + "Systems retune with no gifts". Today's numbers are from `main` (GameState.cs, EngineCore.cs, knobs.csv).
- **Heat scale (today's, kept):** 0 cold · **30 idle** (`heat_base`, ~700 rpm) · **80 red start** (ceiling mean 100 − red half 20, 1400 rpm) · the hidden limit inside the red (mean 100, sd 10).

## 1. The loop in one line
While it's lit, the engine smelts whatever is in the trays. Left alone, it idles slowly. Rev it and it runs hot: faster, with more bars per ore, for ~2-3 min, then it fades back. Past the red it pays more but risks cracks, as today. There are no rounds, no ship lever and no report screen (just a small pop-up). Bars drop out of the mouths one by one.

## 2. The heat curve
`t` = (H − 30) / 50, clamped to 0..1. So t = 0 at idle and t = 1 at the red start.

| H | Feel | Smelt speed | Ore → bars | Fuel per bar |
|---|---|---|---|---|
| 0 | cold, stalled | 0 | — | — |
| 30 idle | "left alone" | **×0.5** | ×1.0 | ×1.0 |
| 55 warm | Factorio's stone furnace | ×1.25 | ×1.25 | ×1.5 |
| 80 red start | hot | **×2.0** | **×1.5** | ×2.0 |
| red (80+) | redline | **×2.5** | **×1.75** | ×2.5 |

Formulas: speed = 0.5 + 1.5t; yield = 1 + 0.5t; fuel = 1 + t. In the red they jump to the red values.

- **Rev → heat.** Each shift adds a fixed step (no random size):
  - short **+4**, clean **+10**, perfect **+15**;
  - over-rev **+22**, and it eats red margin as today.
  - Each shift costs 1 coal (`smelt_rev_coal`).
  - About 5 clean shifts take idle to the red start.
- **Decay.** Heat above idle fades to 30 with a **60 s half-life**: 80 → 55 in 1 min, → ~42 in 2 min, → ~36 in 3 min. That's the "~2-3 min" hot spell. Then the player revs again (tending).
- **Yield is shown, not rolled.** A bonus meter fills by (yield − 1) per bar and drops an extra bar at 1.0 (Factorio's productivity bar). There are no odds anywhere.
- **The red and cracks:** today's rule is kept (hidden limit, meltdown, crack 18 + 6/charge + 1.5/push, integrity 0 = dark until mended). **Smaller option for the talk:** a visible crack drip instead. After 8 s in the red, integrity drops 1.5/s, and a meltdown comes only at H 110. That's more honest, but it changes a lock, so it's the director's call.

## 3. Fuel, stalls and the cold start (Q1, Q2)
- **Fuel burns only while smelting:** **1 coal per 8 bars** at ×1 fuel (Factorio's stone furnace makes ~14 plates per coal; ours is ~2× hungrier because it's the only furnace). Hot runs eat up to 2.5× per bar, so revving trades coal for speed and yield.
- **Nothing to smelt, or output full:** the engine **pauses, keeps its fuel and lights a warning lamp** (Q1). While paused it holds its heat for 120 s (the pilot flame), then cools to 0 over 60 s.
- **Restarting:** H > 0 → F relights at `HeatRpm(H)` (A1). H = 0 → the hand crank (A2).
- **No coal while there is ore:** it cools to 0 the same way, then stalls with the fuel lamp.

## 4. Slots (Q7)
- A **slot** smelts one ore at a time; every slot shares the one heat. The base time is **3.2 s per bar at ×1** (Factorio), so **6.4 s at idle** and 1.6 s at the red start.
- **The slot path (research; GM names):**
  - start: **1**;
  - **2** with Automation (~25 min);
  - **3** at the end of tier 1 (~1:30);
  - 4 in tier 2.
- Each slot takes the next ore from the trays in turn (iron/copper alternate if both are in).

**Flow check (1 slot):**
| State | Bars per minute | Ore needed per minute |
|---|---|---|
| Idle | 9.4 | 9.4 |
| Red start | 56 | 37.5 |

A drill makes 15 ore/min crude, 30 researched. So **ore, not the engine, is the limit**, which is what makes building drills worth it (Factorio's shape). Today's bot hauls ~8-10 bars/min, so idle ≈ today's pace and revving is the bonus.

## 5. Recipes (Q8, Q10): Factorio's, assembler 1 at craft speed 0.5 (= Factorio time × 2)
| Item | In | Out | Time | Unlock |
|---|---|---|---|---|
| Iron bar / copper bar | 1 ore (in the engine) | 1 (× yield) | 3.2 s ÷ speed | start / copper ring 1 |
| Gear | 2 iron bar | 1 | 1.0 s | start (hand) |
| Belt | 1 gear + 1 iron bar | 2 | 1.0 s | start |
| Chest | 8 iron bar | 1 | 1.0 s | start |
| Drill | 3 gear + 3 iron bar | 1 | 4.0 s | start |
| Wall (no stone: iron) | 3 iron bar | 1 | 1.0 s | start |
| Clip (fight spec) | 1 iron bar | 2 | 1.0 s | start |
| **Arm** (Inserter; copper comes in) | 1 gear + 1 iron + 1 copper bar | 1 | 1.0 s | belt 20 tiles + copper |
| Circuit | 1 iron + 2 copper bar | 1 | 1.0 s | Electronics |
| Assembler | 5 gear + 9 iron + 3 circuit | 1 | 1.0 s | Automation |
| Splitter | 5 circuit + 5 iron + 4 belt | 1 | 2.0 s | Logistics |

- Factorio's copper cable step is cut. A circuit uses 2 copper bars instead of 3 cables.
- **Gear changes from today's 2 iron + 1 copper / 6 s to 2 iron / 1 s.**
- **Start = iron + coal only.** The first drill can go on any vein. Ring 0's fixed list changes from iron, coal, iron, copper to **iron, coal, iron, coal**. Copper starts in ring 1 (an LD/map knob, `ore_ring0` list).

## 6. Drill boxes (Q9)
- The output box: **Drill 50 ore** (one stack: 100 s at 0.5/s, 200 s crude) and **Big drill 150** (3×, so the same ~100 s). Today it's 6.
- A drill runs ~2-3 min unattended, which matches one heat spell: rev, go mine or fight, come back, empty the drills, rev again.
- An Inserter or belt still pulls from it as today. Raiders steal from the box (the Siphon carries 8), so a full box is a juicier target.

## 7. Raid Noise (Q4: "the roar calls them")
Ships are gone, so Noise per minute =
- **floor 2**
- \+ **8 × t** (heat above idle, ×1.5 in the red)
- \+ **1 per shift**
- \+ **0.15 per bar smelted** (output: keeps the lock "raid rate comes from the engine's output, not build or play time")

**Raid at 100**, as today, plus a safety rule: **a raid comes by 10 min after the last one** (M1 pack: never over 12).

| Player | Noise per minute | Raid every |
|---|---|---|
| Idle | ~3.4 | the 10 min cap |
| Steady tender | ~12 | ~8 min |
| Always hot | ~22 | ~4.5 min |

The first raid stays at ~12 min (`first_raid_by_min` 12).

- **Raid size:** "Haul" becomes bars smelted in total. Totals will run ~3-5× higher than today (yield 1.0, not 0.3), so divide by **`smelt_haul_div` 3** before the raid-size formula. The fight spec's points curve stays the target.

## 8. Where B2 (research keys) fits (DRAFT, held for the talk)
- Bars → the Assembler → **keys** → the Lab eats keys while researching (Factorio packs). That makes the smelter's output the research engine too, so there's no "read 5 ore counts" chore.
- **Tier 0 key (Plug):** 1 gear + 1 iron bar, 5 s. Iron-only, so it works with the iron + coal start; Factorio's red pack is copper + gear.
- **Tier 1 key (Cam):** 1 arm + 1 belt, 6 s (Factorio's green pack).
- **Costs:** first techs 10 Plug × 10 s; Automation 30 × 10 s; slot 2 = 50 Plug; slot 3 = 75 Plug + 50 Cam.
- **The Lab must be buildable from the start** (today Labs is a tech). That needs the director's yes in the B2 talk.

## 9. What breaks or must be re-priced (for the talk)
- **Yield 0.3 → 1.0** puts ~3× more bars in the world. Every iron/copper cost in techs.csv and buildings goes to Factorio ratios (§5), or to keys (§8). Raid size goes through `smelt_haul_div`.
- **Gone:** rounds, the ship lever, the report screen, omens/gifts, FireYield/FireSpeed streaks, the random heat step size, the batch queue techs (Batch queue I becomes a slot research), Charge sockets (cut, or later).
- **Kept:** the rev game's grades, the red + integrity, cooling pauses during raids (`cool_pause_in_raid`), and the heat radius growing by **stage** (a stage = bars-smelted total passing the quota, the same `FirstQuota`/`QuotaGrowth` scaled by `smelt_haul_div`).
- **Tutorial steps 4-5** ("Shift ×3", "Ship by 2:00") become "rev it hot" and "first 10 bars by 2:00".

## 10. Knobs for the Lab test (`smelt_*`; the same names on `lab/smelter-continuous`)
| Knob | Start | Meaning |
|---|---|---|
| `smelt_on` | 1 | 1 = continuous smelter, 0 = rounds (today) |
| `smelt_heat_idle` | 30 | heat the burning engine settles to |
| `smelt_heat_red` | 80 | red start (t = 1) |
| `smelt_heat_half_s` | 60 | hot fades to idle, half-life |
| `smelt_pilot_s` | 120 | a paused engine holds its heat this long |
| `smelt_cool_s` | 60 | then cools to 0 over this |
| `smelt_step_short` / `_clean` / `_perfect` / `_over` | 4 / 10 / 15 / 22 | heat per shift grade |
| `smelt_rev_coal` | 1 | coal per shift |
| `smelt_bar_s` | 3.2 | seconds per bar at speed ×1 |
| `smelt_speed_idle` / `_hot` / `_red` | 0.5 / 2.0 / 2.5 | speed at idle / red start / in the red |
| `smelt_yield_hot` / `_red` | 1.5 / 1.75 | ore → bars at red start / in the red (idle 1.0) |
| `smelt_bars_per_coal` | 8 | at fuel ×1 |
| `smelt_fuel_hot` / `_red` | 2.0 / 2.5 | fuel per bar multiplier |
| `smelt_slots` | 1 | start slots (research +1 each: 2, 3, 4) |
| `smelt_out_full` | 1 | 1 = pause + keep fuel (Q1 pick), 0 = keep burning |
| `smelt_crack_mode` | 0 | 0 = today's hidden limit; 1 = drip (§2) |
| `smelt_crack_grace_s` / `_drip` / `_melt_h` | 8 / 1.5 / 110 | drip mode only |
| `smelt_noise_floor` | 2 | Noise per min |
| `smelt_noise_heat` | 8 | Noise per min at t = 1 (×1.5 in the red) |
| `smelt_noise_shift` | 1 | Noise per shift |
| `smelt_noise_bar` | 0.15 | Noise per bar smelted |
| `smelt_raid_max_gap_min` | 10 | a raid by this long after the last |
| `smelt_haul_div` | 3 | bars smelted ÷ this = "Haul" for raid size and stage quota |
| `drill_box` / `bigdrill_box` | 50 / 150 | drill output box |

**Lab test pass marks** (the director's feel first, then the numbers):
- the needle and pistons follow the heat;
- a 5-shift rev reaches ~80 and fades to ~40 by 2-3 min;
- an idle engine never stalls while it has ore and coal;
- a stalled (paused) engine relights with F if H > 0;
- bars/min at idle ≈ 9 and at red start ≈ 56 with 1 slot;
- coal per 100 bars ≈ 12-30.

## World rules check
- **Co-op:** shift / relight / crank stay commands. The rev timing stays local to the player at the lever, checked by the host (coop-plan). No modal screen, so no co-op pause. Pass.
- **Rule 5:** the rebuild freeze holds heat and Noise in the engine zone. Pass.
- **Rule 6:** the heat edge still moves at stage end (stage = bars-smelted quota). Pass.
- **Rules 1-4:** n/a.
