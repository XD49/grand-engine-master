# M1 pack v01: side 1 numbers in one place (Systems, explore)
office-Systems, 2026-12-04. **PROPOSED**, except where a row says LOCKED. The office works to the home road map's M1 list (da6417f §2–3); the engine is v07.
- **Scope:** tier 0 + tier 1, before the east breach, ~0:00–1:45 h, on today's 240 m map with the 11 → 10 hotbar kinds (see §6 Q1).
- **This is my pacing T1–T2:** start → Automation → end of tier 1, about 100 min. Pacing T3 (Clinker), the pry and the breach are not in M1.
- **Judged by:** the director plays a 30-minute session and says "this is fun". So the first 30 min get the tightest numbers.
- **Sources:**
  - the locked rows: sys-fight-numbers-v1, of-sys-raider-size B, R3 smoke fronts, shape B (sys-pressure), SD-019, first-10 "locked as trial";
  - pacing sheet v02; Retune 5; Tension director; Nest raids v02; Tutorial series v1 and its build order; the bot plans;
  - the code at coder1/sim-split 1a6a920d.
- **Conflict rule:** the later lock wins. The superseded value is named in §7.

## 1. The first 10 minutes (tutorial numbers)
These are LOCKED as a trial (12-02). Unchanged, except that the crank step uses the start crank only (the jump start is parked).

| Step | Target | Key numbers |
|---|---|---|
| 1 Gather | 0:00 | A pile of 20 coal + 10 ore; a glint after 20 s |
| 2 Feed | 0:20 | `ignite_min_load` 8 (it needs ore) |
| 3 Crank, first fire | 0:40 | Fallback: hold F |
| 4 Shift ×3 | 1:00 | Burn floor 60 s; the 2nd burn is 40 s |
| 5 Ship | 1:40 | **Pass: first ship by 2:00** |
| 6 Mine 15 | 2:00 | `mine_time_s` 0.8; the vein is 17 m away |
| 7 Keep it hot | 2:40 | `burn_eat_s` 2.5, `cool_grace_s` 20 |
| 8 Drill | 3:00 | **Pass: by 3:30** |
| 9 Belt | 4:00 | `start_belts` 24. **Pass: by 5:00** |
| 10 Inserter | 5:00 | Unlocks at belt 20 tiles |
| 11 Mixed ore | 6:30 | — |
| 12 Research | 7:30 | **Pass: by 8:00** |
| 13–15 Shoot, dodge, rebuild | 8–12 | The first raid (§2) |

- **Pass: at most 3 hints** in the 10 minutes.
- The tier 0 unlocks come by doing:
  - ship 1 → the hand tool;
  - mine 20 → the drill;
  - carry 30 → the belt;
  - belt 20 tiles → the inserter;
  - 1 mixed-ore ship → the research desk;
  - kill 10 → the wall (the code has the wall open from the start; keep it, as in v8 slice 2).
  - The chest is open from the start.

## 2. Raid timing, tier 0–1
| Item | M1 value | Status |
|---|---|---|
| Never | No raid before 4:00, none while **every** player is down (brief 11 A4, rule 6), no tell during a burn | LOCKED (Tension director) |
| **First raid** | **Lands 8–10 min** (after the research step). Knobs `first_raid_min` 4, `first_raid_by_min` **10** (was 12) | Systems pick. The bot measured 12.0, which is at the old cap: too late for a 30-min session |
| First raid makeup | 10 Siphons + 3 Glowplugs in 6 groups, `first_raid_hunter_dmg_mult` 0.75 (16 points) | LOCKED (build order, raid 1 is two kinds) |
| Raid clock | Noise: `noise_per_ship` 10, cap 30, floor +2/min, raid at 100 | LOCKED (SD-019) |
| **Gap between raids** | **5–8 min** in tier 0–1 | Target for the bots (§5). Never more than 12 min, never under 4 |
| Shape | Shape B: relax 120 s, no strays, band 20/80, the wave held at Strain 80 | LOCKED (sys-pressure) |
| Raid size | 6 + 1.2√Haul × `raid_size_scale` **2.2**; `wave_gap_s` 14; `max_alive` **30**; `surge_ramp` 0.03 → 0.25 | Retune 5 values |
| **Points target** | **16 (raid 1) → 28–34 at 0:40 → 38–46 at 1:20 → 44–52 at 1:45** | The first three from pacing v02. 1:45 is interpolated |
| Smoke fronts | Width 30 + 1 m per 10 points, max 60 m; 1 front (2 in big raids); `front_holes_max` 3; tells: far 30 s, near 10 s | LOCKED (R3) |
| **Nest 1** | Found ~32–40 min (`nest_first_after_s` 600 after Automation at ~22–30). Hp 45; a lone herald Knocker that waits until you're within 20 m; sends 3 Siphons every 10 s; raids ×1.2 while it stands | Nest raids v02 + the build value |
| **Knocker in base raids** | None before nest 1 is found. Then every 2nd raid from +10 min (build value), every raid from +30 min | Build values. The ladder bots check them |
| Stray rule | Shape B: **no strays** | LOCKED |

**Raid makeup after raid 1** (new; there was no table before). Points: Siphon 1, Glowplug 2, Knocker 14.

| Time | Siphon share of points | Glowplug share | Knocker |
|---|---|---|---|
| Raids 2–3 (~10–25 min) | 70% | 30% | — |
| ~25 min → nest 1 | 60% | 40% | — |
| Nest 1 → +30 min | 55% | 45% of the rest | 1 every 2nd raid (14 pts) |
| Last ~30 min of M1 | 50% | 50% of the rest | 1 every raid |

Knobs: `raid_hunter_share` 0.3 → 0.5 by `raid_hunter_share_min` 90 (a straight ramp).

## 3. Rewards
| Source | M1 reward | Status |
|---|---|---|
| Ship | Bars (the engine is the smelter); research comes from Lab stock | Live |
| Tier 0 → 1 | Automation (cost 200, after drills, ~22–30 min): the assembler + gears, the warm ring grows (`ring_grow_on_tier` 2). **No pry bar in M1** (`pry_on_tier_done` 3) | Live / pacing v02 |
| **Held raid** | **Hold pay: 30 s of the factory's own bar output** drops onto the shelf when the wave ends with no building lost. Knob `raid_hold_pay_s` 30 (the old R4 range was 25–40) | Systems pick. It makes the defend → repair → upgrade loop pay off |
| Kill | K1: the death spark, **visual only** | LOCKED |
| Nest 1 cleared | `nest_clear_relief` 0.2 (−20% raid points for the next 2 raids) + a warm crater | Nest raids v02 |
| Power Stroke | Unlocks when nest 1 is found; 1 charge per 10 ships, 2 held in tier 1 | SD-021 **Draft**: the director's call before it goes in M1 |

**Research reachable in M1** (code costs):
- Labs 150, Logistics (the splitter) 150, Automation 200, Deep drilling (the big drill) 1200.
- **The Forge is behind Charge forge, 6000 at column 5, so it's probably out of reach by 1:45** (§6 Q2).

## 4. Difficulty curve
**Raiders: LOCKED ladder B.** These are the M1 target; the code still runs 3/6/12 until home's bot runs apply them.

| | Siphon | Glowplug | Knocker |
|---|---|---|---|
| Size | 1.3 m | ~3 m long | ~5 m |
| Hp | 3 | 10 | 40, front plate ×0.25 within ±45° |
| Speed (code) | 5 m/s | 6 m/s, pounce 12 m, tell 0.5 s | 2.4 m/s walk; charge 6 m/s for 3 s |
| Hit | 25 to the Master; 1 dmg/s to buildings | Pounce 25 | Hit 40 / charge 35 |
| Time to kill | ≤ 0.5 s | 1–2 s | 6–15 s |

- **Hp and speed never scale over time.** Only these grow:
  - the points (§2);
  - the Glowplug share;
  - the Knocker cadence;
  - `surge_ramp`.
- **Strain bands (Retune 5):**
  - in raids: over 50 for at least 40% of peak time, over 90 for under 10%;
  - between raids: under 10 for at least 70%;
  - 60–85% of raids held.
- **Master downs:** 0 in the first 3 raids, then about 1 per 4 raids (0.15–0.35 per raid). The first raid has at most 2 downs in 7 bot runs.
- **Integrity at 0** (code): `Power.Dark` stops every building. You mend it by hand-feeding parts and shipping. The run does not end. The crack is 18 + 6 × charges + 1.5 × pushes. The crank relight in the failure spec is parked with the jump start.

## 5. Bot test plans that judge M1
All of these run at home on coder1/sim-split (PC1), 4 seeds each (0–3). Nothing runs at the office.

| Run | What it covers | Pass marks |
|---|---|---|
| **M1-T** first 10 min (the tutorial bot) | §1 | First ship ≤ 2:00; drill ≤ 3:30; belt ≤ 5:00; research ≤ 8:00; ≤ 3 hints; first raid lands 8–10 min |
| **M1-R** raid rhythm, 0–60 min (R11–R13 adapted) | §2 | Gap 5–8 min (none over 12, none under 4); points on target ±15%; no two new threats within 3 min; no 8+ min empty stretch |
| **M1-F** fight ladder (L1 + L2) | §4 | The time-to-kill bands hold; downs 0 in raids 1–3, then 0.15–0.35 per raid; first raid ≤ 2 downs in 7 |
| **M1-W** walls and fronts (R3 batches 1–3) | R3 | Buildings lost, defended: 1–3 / 0–2 / 0–1 (no walls / walled / port open); at least 3 raids in 40 min; a lone Siphon breaks a wall tile in ~60 s, a pack of 8 in ~8 s |
| **M1-S** the whole side, 0–105 min (P1 trimmed to M1) | All | Automation 22–30; nest 1 found 32–40, cleared by 60; strain bands hold; points 44–52 at 1:45; integrity never 0 for the good-player bot; 0 Seizer, 0 faces opened. **Dropped from P1: "nest 2 cleared"** (nest 2 isn't in M1) |
| **M1-D** dark check (D1-1..4) | Integrity | A neglect bot lets integrity reach 0: everything stops, and hand-feed + ship mends it in ≤ 3 min |

**Order:** M1-T and M1-R first (they cover the 30-min session), then M1-F (it needs ladder B applied), then M1-W, M1-S and M1-D.

## 6. Questions for the director (one line each)
- **Q1 Smelter:** M1 is A) 10 kinds with no Smelter (Systems' pick, as the code plays now), or B) the Smelter comes back with a job. *(Sent to the OL 12-04.)*
- **Q2 Forge:** the Forge needs research 6000 at column 5, so it's likely out of reach by 1:45. A) show it locked in the hotbar in M1 (Systems' pick), B) take it out of the M1 hotbar, or C) make it cheaper for M1.
- **Q3 Power Stroke** (SD-021, Draft): in M1 when nest 1 is found? A) yes, B) not in M1 (Systems: B, keep M1 to gun, build and walls).
- **Q4 Hold pay:** a held raid pays 30 s of bar output. Yes / no.

## 7. Values this pack supersedes (for the Coder and GM)
| Item | Old value (file) | M1 value |
|---|---|---|
| Hp | Siphon 5, Knocker 24 (First 10 v1, Tutorial series); 6/12 (fight-numbers v1, code); 8/30 (ladder v0) | **3 / 10 / 40 + plate** |
| Knocker points | 6 (Tension director), 10 (ladder v0) | **14** |
| `raid_size_scale` | 1.8 (First 10 trial) | **2.2** (Retune 5) |
| `max_alive` | 40 (Tension director) | **30** |
| Strays | 90 s / 150 s calm | **none** (shape B) |
| Relax | 60 s (SD-019) | **120 s** (shape B) |
| `first_raid_by_min` | 12 | **10** |
| Nest 1 | ~0:50 (SD-021); "after Haul 250" (Tension director) | **~32–40 min** |
| Port | 24 m (R3) | **25 m** (LD build line, road map) |
| Side 1 length | 2:15 (SD-018), ~3 h (pacing v02/v03) | **M1 = tier 0–1, ~1:45**. Pacing T3 and the breach are parked |

## Knobs (new or changed)
`first_raid_by_min` 10 · `raid_hunter_share` 0.3→0.5 · `raid_hunter_share_min` 90 · `raid_hold_pay_s` 30
