# Bot run brief v02: P1 (first hour) + P2 (hours 2–3)
office-Systems, 2026-12-03. For the home team, PC1. v01 is kept (`Systems - Bot run brief P1+P2.md`).

**What v02 changes:**
- **No Seizer at nests or the factory** (director 12-03).
- **Side 1 runs to ~3 h** (structure v02).
- P2 now runs **180 min** to cover the merged hours 2–3 sheet.

**Sources** (`reports/explore/`):
- `Systems - First hour pacing sheet v02.md`
- `Systems - Hours 2-3 pacing sheet v02.md`
- `Systems - Nest raids 1-5 v02.md`
- the D1 fillers sheet

**Before you run:**
- Knobs marked *(new)* need a Coder build first. If a build lacks one, skip that build and note it.
- **Build T (today) still spawns the Seizer at nest 2 and breaches a face at Automation.** Log those events, but T is only the baseline: don't judge it on the v02 pass items.

## Builds
| Build | Card / option | Knobs |
|---|---|---|
| **T** | Today | none |
| **F-safe** | of-sys-first-hour "safe" | `first_raid_hunter_share` 0 *(new)*; `carry_frac_first_ships` 2 at 0.3 *(new)* |
| **F-all** | of-sys-first-hour "all" | F-safe, plus `nest_first_after_s` 300; `nest_every_s` 600; `knocker_half_after_nest_min` 5 |
| **N** | Nests v02 (no Seizer) | `seizer_on_nest` 0 *(new)*; `nest_guard_knockers` 1/2/2/3/3; `nest_guard_hunters` 0/1/2/2/3; `nest2_clear_gears` 20 *(new)*; `nest2_clear_heat` 90, `nest2_clear_lift` 1.5 *(renamed from `seizer_kill_*`)*; `nest_repeat_seizer_step` removed |
| **R** | Side 1 to ~3 h | `pry_on_tier_done` 3 *(new)*; `breach_min` 165 *(new)*; `ring_grow_on_tier` 2,3 *(new)*; tiers.csv T2/T3 on `sides:1` |
| **D-all** | of-sys-d1-fillers "all" | unchanged from v01 (Snatch, Snap and Hauler knobs, all new) |
| **S-all** | hours 2–3 "all" | `knocker_all_after_nest_min` 20; `nest_every_late_s` 900 *(new)*; `breach_quiet_s` 180 *(new; applies to the breach raid)*; `breach_needs_no_nest` 1 *(new)* |
| **+P** | pick P | `p1_raids_from_tier` 3 *(new)* |
| GROW | DECIDED | `nest_repeat_hp_step` 15, `nest_repeat_mult_step` 0.05, `nest_repeat_mult_max` 1.6, `nest_repeat_guard_max` 9. **On in every build except T** |

**N and R are required for every v02 run:** they're the director's rule and the structure.

## P1: first hour
- **Runs:** 60 min, seeds 0–3, builds **T; N+R; N+R+F-safe; N+R+F-all; N+R+F-all+D-all** (20 runs).
- **Log the minute of the first:**
  - ignition and ship;
  - cold;
  - Siphon raid and Glowplug;
  - Automation and the ring grow;
  - nest 1, Knocker raid, nest 2 (pair) and nest 2 cleared;
  - jump start;
  - any Seizer spawn and any face opening.
  - With D-all, as v01.
- **Pass (v02 builds):**
  - Automation at 22–30;
  - **nest 2 cleared before 55 min;**
  - **0 Seizer spawns; 0 faces opened;**
  - no two firsts of new threat types within 3 min;
  - no 8+ min stretch without a new building, research or threat;
  - D-all: as v01.

## P2: hours 2–3
- **Runs:** 180 min, seeds 0–3, builds **T; N+R+F-all+S-all; N+R+F-all+S-all+P** (12 runs).
- **Log:**
  - each nest dig-in, assault start, clear, its guards and assault length;
  - every-raid Knockers starting;
  - T3 start and each ring grow;
  - T3 done, the pry, and the breach raid (start, end, side 2 open);
  - with +P: each P1 raid (length, haul, bricks used, downs);
  - each research finish, heat upgrade, jump start and cold;
  - raid points per raid; seconds at `max_alive`;
  - any Seizer spawn.
- **Pass (v02 builds):**
  - **0 Seizer spawns in 0–180;**
  - T3 at 95–115;
  - **side 2 opens at 165–190, never before 165;**
  - no two new threats (nest, Knocker step, breach raid) within 5 min;
  - no 8+ min stretch without a new research, upgrade, building, threat step, raid or stage gift. **Compare with and without +P in 120–165**;
  - raids in min 100–120 are 1.3–2× the points of raids in min 50–60;
  - < 60 s per raid at `max_alive` outside an assault;
  - nest fights rise with each nest but stay under 180 s;
  - ≤ 1 down per nest;
  - ≤ 3 jump starts in hour 2; ≤ 1 cold per 20 min for a builder bot;
  - +P: P1 raids last 5–8 min, and ≤ 1 frost down per 4 raids with 2 bricks.

**Send back:** one CSV per run (seed, build, event, minute), plus a one-line pass/fail per item.
