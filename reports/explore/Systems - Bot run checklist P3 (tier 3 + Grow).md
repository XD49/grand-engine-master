# Bot run checklist P3: tier 3 (Clinker) + nest Grow (for home, PC1)
office-Systems, 2026-12-03. Send this out **once tier 3 and Grow land in code** (spec: `reports/Systems - Tier 3 and Grow Coder spec.md`). Runs on PC1 at home. The pass lines are PROPOSED until the director sees the first results.

## 0. Before you run (5 min, one debug session)
Tick each line. If one fails, stop and send it back to the Coder.
- [ ] `knobs.csv` has every spec knob at its default: `tier_cols` 2,5,8 · `tier_pry_min` 0,0,330 · `nest_repeat_on` 1 · `steel_red_margin` 8 · `crater_clinker_amount` 120.
- [ ] F12 can spawn Clinker, SteelBar, SteelPlate, TemperedSteel and HeatCore. Alt shows their names.
- [ ] Telemetry writes these events: `tier1_complete` `tier2_complete` `tier3_complete` · `nest_spawn` (number, hp, Seizer hp, guards) · `nest_clear` · `seizer_fight` (length, parts broken) · `steel_cast` (count, H, RedStart) · `clinker_gathered` · `clinker_burn` (H_ship) · `research_done` (id) · `stage_end` (gift) · `breach_start` / `breach_end` · `raid_start` (points) · `max_alive_s` (per raid).
- [ ] Spec spot tests pass (spec §1–§6): the second pry bar opens side 3; nest 6 has Seizer 350; H 85 with the red at 90 casts 0 steel; a clinker burn ships +15 H.

## 1. Runs
| Build | Knobs | Seeds | Length | Runs |
|---|---|---|---|---|
| **T** (control) | `nest_repeat_on` 0 · `tier_cols` 2 · columns 6–8 hidden (`tier3_content` 0 if the Coder adds it; else skip T) | 0–3 | 180 min | 4 |
| **G** (decided) | all defaults above | 0–3 | 180 min | 4 |
| **G-slow** | G + `research_time` 1.5 (the pacing card's "a bit slower") | 0–3 | 180 min | 4 |

That's 12 runs in all. G-slow is only there to give the pacing card numbers; drop it if time is short.

## 2. What to log (one CSV per run: seed, build, event, minute, values)
- **Tiers:** the minute of each `tierN_complete`, each pry bar, and each breach start and end.
- **Nests:** for each nest: number, spawn and clear minutes, nest hp, Seizer hp, guards, Seizer fight length, downs.
- **Steel and clinker:** steel cast per 10 min; **every** `steel_cast` with H ≥ RedStart − 8 (there should be none); clinker gathered per hour; clinker burns per hour.
- **Research:** the minute of each `research_done`, especially columns 6–8.
- **Raids:** points per raid, and seconds at `max_alive` per raid (inside or outside a nest assault).
- **Economy:** bars per hour for hours 1, 2 and 3; stage ends and gifts.

## 3. Pass / fail (build G)
| # | Line | Pass | Fail → who |
|---|---|---|---|
| P3-1 | Steel window | **0** steel cast at H ≥ RedStart − 8 | any → Coder (bug) |
| P3-2 | Tier 3 minute | 115–135 | < 105 or > 150 → Systems (costs) |
| P3-3 | Research gaps in 120–170 | no gap > 8 min | gap > 8 → Systems (column 6–8 costs) |
| P3-4 | Grow fight length | Seizer fight rises nest to nest, **< 180 s** up to nest 9 | ≥ 180 s → Systems (`nest_repeat_seizer_step`) |
| P3-5 | Downs | ≤ 1 down per nest fight | more → Systems |
| P3-6 | Crowding | < 60 s per raid at `max_alive` outside a nest assault | more → Systems (`nest_repeat_guard_max`, `nest_repeat_mult_max`) |
| P3-7 | Clinker supply | ≥ 1 clinker burn per 10 min after the first crater | fewer → Systems (`crater_clinker_amount`) |
| P3-8 | Economy | bars per hour in hour 3 ≥ hour 2 | lower → Systems |
| P3-9 | No dead spot | no 8+ min stretch in 120–180 without a new research, upgrade, building, threat step or stage gift | any → Systems |
| P3-10 | Side 4 hold | no breach of side 4 before 330 (`tier_pry_min`) | any → Coder (bug) |

**Compare T vs G:** G must beat T on P3-9 in all 4 seeds. That's the reason for the whole change.

## 4. Send back
- The 12 CSVs, plus one line per pass item per build (PASS / FAIL + the value).
- The worst seed's minute-by-minute for 120–180.
- Put the files in `reports/playtest/p3-tier3-grow-<date>/` on PC1. The Home Lead tells the Office Lead.
