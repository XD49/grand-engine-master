# Systems: bot plan for PC1: R3 reruns + first-raid fight + surge variants + wall v3

office-Systems, 2026-12-02. One batch for the Playtester on PC1. It unblocks four Systems tasks at once: the R3 verdict, the fight-numbers check (sys-fight-numbers-v1), growing surges (sys-pressure B) and wall v3 (#34). R11–R13 (`Systems - Bot test plans R11-R13.md`) come after this batch, once R3 is clean.

## Common setup
- **Build:** the newest `night/engine-draft1-unity` commit when PC1 starts. It must have Coder 2's fight knobs (`fight_*` read in `Fight.cs` / `Gleaner.cs`) and the ReadyToBurn tray-full fix. Write the commit hash in the report.
- **Knobs:** knobs.csv as committed, except the per-run changes below. Write any other change in the report.
- **Bot:** `bot_think_lo/hi` 2/4, `bot_aim_err_deg` 4, `bot_react_s` 0.3 (today's values). Speed 8, as the earlier passes.
- **Seeds:** 0 and 2, the same as the a03e855 sequence, so the results compare.
- **Logs:** keep the full jsonl. Systems reads these events: `raid`, `raid_group`, `raid_end`, `front`, `strain`, `mood`, `downed`, `raider_hit`, `gleaner_kill`, `hunter_kill`, `hunter_pounce`, `knocker_charge_hit`, `break_in`, `wave_breach_tile`, `building_destroyed`, `wrecked_by_gleaner`, `gleaner_escape`, `ship`, `reload`, `dash`.

## Batch 1: the six R3 passes (40 min each, seed 0)
These replace the void 11e0244 passes and the cut-off a03e855 set. Live surge (variant S1, below).

| Run | `bot_hold_side` | `bot_wall_mode` | What it checks |
|---|---|---|---|
| 1a | 0 (not defending) | 0 no walls | R3 losses, undefended |
| 1b | 0 | 1 walled | R3 losses + wall v3 breaks in |
| 1c | 0 | 2 port open 8 m | R3 losses through the funnel |
| 1d | 1 (defending) | 0 | R3 held + **first-raid fight** |
| 1e | 1 | 1 | held behind walls + wall v3 |
| 1f | 1 | 2 | held at the opening |

## Batch 2: surge variants (60 min each, `bot_hold_side` 1, `bot_wall_mode` 1)
Both surge settings run so the director can pick from the logs. Nothing is locked yet.

| Run | `surge_ramp` / `surge_ramp_max` | Seed |
|---|---|---|
| 2a | **S1 live:** 0.03 / 0.25 | 0 |
| 2b | S1 | 2 |
| 2c | **S2 Retune 3:** 0.05 / 0.5 | 0 |
| 2d | S2 | 2 |

Batch 1 and batch 2 also give six defended first raids (1d, 1e, 1f, 2a–2d) for the fight check.

## Batch 3: only if the first raid is too hard
Run it only if more than 2 of the 7 defended first raids end with the bot downed. Then rerun 1d and 2a with `fight_siphon_aggro_m` 8 → **5**, 20 min each (it only needs the first raid). If those are still too hard, stop and send the logs. Systems retunes; don't change anything else.

## Pass bands (Systems reads these; PC1 just runs and pushes)
**R3 losses (Batch 1, tier 1 raids), from `Systems - R3 smoke fronts numbers.md`:**

| Pass | Buildings destroyed per raid |
|---|---|
| 1a undefended, no walls | 6–10 |
| 1b undefended, walled | 3–6 |
| 1c undefended, port open | 4–7 |
| 1d defended, no walls | 1–3 |
| 1e defended, walled | 0–2 |
| 1f defended, at the opening | 0–1 |

The first raid comes by 12 min. Raids keep coming after that: at least 3 in 40 min if the bot ships at the clean rhythm (about 1 burn per 0.6 min).

**Fight (all defended runs):**
- The first raid (10 Siphons + 3 hunters) is survivable: the bot is downed in at most 2 of the 7 first raids.
- Downs: none in the first 3 raids, then about 1 per 4 raids (0.15–0.35 per raid over 60 min).
- Fights happen at 5–15 m: most `raider_hit` and kill events have the bot 5–15 m from its target. Kills past 25 m mean the range cap is not applied.
- Siphons do fight back now: `raider_hit` events come from Siphons once one is within 8 m.

**Surges (Batch 2):**
- On average, raid peaks rise over the first 6 raids, in both S1 and S2.
- Strain: in raids, over 50 for at least 40% of the Peak time and over 90 less than 10%. Between raids, under 10 for at least 70% of the time.
- Raids held 60–85%. Downs as in the fight band. If S2 pushes downs over 0.35 per raid late in the run, that points to S1.

**Wall v3 (1b, 1e, 2a–2d):**
- Raiders break in: at least one `break_in` / `wave_breach_tile` in most walled raids, so a breach leads to a fight.
- A Siphon alone takes about 60 s to break a tile; a pack of 8 takes about 8 s (`wall_hp` 60).
- If walled and undefended loses fewer than 3 buildings, the wall is too strong. The fix is `front_holes_max` +1 or `wall_hp` 60 → 45 (Systems decides after the logs).
- The camera fade over walls can't be checked by the bot. It goes on the director's next play.

## What PC1 sends back
- The 10 logs (13 with batch 3) pushed to `reports/playtest/`, with a short table like the a03e855 one: run, seed, hold, wall, raids (held/lost and minute), burns, downs, buildings destroyed.
- Any freeze or stuck bot, with the minute it happened. A frozen run is void; rerun it once.
