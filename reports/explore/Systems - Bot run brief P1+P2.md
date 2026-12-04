# Bot run brief: P1 (first hour) + P2 (second hour)
office-Systems, 2026-12-03. For the home team, PC1. Sources: the first-hour and second-hour pacing sheets, and the D1 fillers sheet (`reports/explore/`).

**Before you run:** knobs marked *(new)* need a Coder build first. If a build lacks one, skip that build and note it. All other knobs are in `knobs.csv` today.

## Builds (knobs per card option)
| Build | Card / option | Knobs |
|---|---|---|
| **T** | Today | none changed |
| **F-safe** | of-sys-first-hour "safe" | `first_raid_hunter_share` 0 *(new)*; `carry_frac_first_ships` 2 at `carry_frac` 0.3 *(new)* |
| **F-all** | of-sys-first-hour "all" | F-safe, plus `nest_first_after_s` 300; `nest_every_s` 600; `knocker_half_after_nest_min` 5 |
| **D-all** | of-sys-d1-fillers "all" | `snatch_at_min` 16, `snatch_size` 7, `snatch_trail_drop` 0.5; `snap_at_min` 20, `snap_s` 120, `snap_cool_mult` 2, `snap_ship_charge` 0.05, `snap_min_hold_s` 60; `hauler_at_min` 24, `hauler_dist_m` 20, `hauler_gears` 8, `hauler_copper_bars` 20, `hauler_stray_s` 30, `hauler_after_snap_s` 120; `d1_scale_to_tier` 1 *(all new)*. "Pick" = set the unpicked ones' `*_at_min` to 0 |
| **S-all** | of-sys-second-hour "all" | `knocker_all_after_nest_min` 25; `breach_quiet_s` 180 *(new)* |
| **S-safe** | of-sys-second-hour "safe" | `breach_quiet_s` 180 only |
| (+late) | only with F-all | `nest_every_late_s` 900 *(new)*, from nest 3 on |

"Wait" / "none" on any card = build T for that card.

## P1: first hour
- **Runs:** 60 min, seeds 0–3, builds **T, F-safe, F-all, F-all + D-all** (16 runs).
- **Log the minute of the first:** ignition, ship, cold, Siphon raid, Glowplug, pry-bar face, Automation, nest, Knocker raid, Seizer, jump start. With D-all: each filler, bars lost to the Snatch, hauler gathered (y/n), colds during the Snap.
- **Pass:**
  - Automation at 22–30;
  - first Seizer before 55 min;
  - no two firsts of new threat types within 3 min;
  - no 8+ min stretch without a new building, research or threat;
  - D-all: no filler within 3 min of a raid tell; Snatch takes ≤ 20% of the shelf; hauler gathered in ≥ 3 of 4 seeds; no cold during the Snap for a bot that ships normally.

## P2: second hour
- **Runs:** 120 min, seeds 0–3, builds **T, S-all, F-all + S-all + late** (12 runs).
- **Log:**
  - the minute of each nest dig-in, assault start and clear;
  - each Seizer fight (length, parts broken) and each march;
  - every-raid Knockers starting; the tier 2 breach (start, end);
  - each research finish, heat upgrade bought, jump start and cold;
  - raid points per raid; seconds at `max_alive`.
- **Pass:**
  - tier 2 at 95–115;
  - no two new threats (nest, march, breach, Knocker step) within 5 min;
  - no 8+ min stretch without a new research, upgrade, building or threat;
  - raids in min 100–120 are 1.3–2× the points of raids in min 50–60;
  - < 60 s per raid at `max_alive` outside a nest assault;
  - ≤ 3 jump starts in hour 2; ≤ 1 cold per 20 min for a builder bot.

**Send back:** one CSV per run (seed, build, event, minute), plus a one-line pass/fail per pass item.
