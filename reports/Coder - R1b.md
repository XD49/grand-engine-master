# Coder: R1b (2:20 h, the whole first side), retune 2, 2 seeds

Status: retune 2 is built, **not committed**. 28 tests pass, 1 skipped. The bot ran at speed 8 with think time on.
Logs: `GrandEngine/PlaytestLogs/bot_2026-12-01_15-00-57.txt` (seed 1) and `bot_2026-12-01_15-28-25.txt` (seed 2).

## Verdict: not a valid R1b. The bot's economy stalls mid-tier-1
In both seeds the bot stops shipping partway through tier 1. **This is a bot limit, not a game bug.**
- **When:** seed 1 shipped nothing from 72 to 106 min. Seed 2 shipped nothing from **48 min to the end** (its hopper stayed at 5/48).
- **Why:** the bot's build plan ends at "two labs". It never builds assemblers (gears, circuits) or more iron drills. It hand-crafts the research parts (30 gears and 60 iron bars per tech), so all its iron goes into research, and the engine never gets enough to burn.
- **What follows:**
  - Haul stalls at 860–1140 bars.
  - Raids stop growing at 30–32 points.
  - The floor alone brings a raid every 35–50 min, with 30-minute stretches of Strain 0.
  - Tier 1 never completes.
- These runs say little about the tier-1 timeline. The data up to about 45 min is good.

## Against the pass bands (retune 2, R1b section)
| Band | Target | Seed 1 | Seed 2 |
|---|---|---|---|
| Automation | 0:30–0:45 | **0:24** (early) | **0:28** (early) |
| First nest | 0:45–1:00, killed by 1:10 | 0:34, killed at 0:51 | 0:38, **never attacked** (the bot only had 1 stroke and stopped shipping) |
| Knocker at the first nest, then in raids | herald, then every 2nd raid from ~1:00 | yes; Knockers in raids from 0:56 | yes |
| Raid points | ~30 at 0:40, 45–55 at 1:20, 70–90 at 2:00 | 27 / 31 / 32 | 30 / 30 / 30 (stall) |
| Tier 1 complete | 1:55–2:20 | no (3 left) | no (4 left) |
| Breach won | by 2:30 | no | no |
| Peak in band 35–65 | ≥ 50% | 31% | 22% |
| Peak over 80 | < 10% | 31% | 20% |
| Strain > 5, whole run | 35–55% | 13% | 11% |
| Longest Strain 0 after the first raid | ≤ 3 min | 30.8 min | 30.0 min |
| Downs | ~1 per 5 raids, none in the first 3 | 7 in 10 (first in raid 6) | 6 in 9 (first in raid 4) |
| Downs from strays | 0 | 0 | 0 |

## What still reads well (the first 40–45 min, before the stall)
- **Raid points track the cube-root curve:** about 30 at 0:40, as planned.
- **Strays work as intended:** 1–3 per gap, never before the first raid, no downs from strays (11 and 19 strays in total).
- **Nest fights:** the bot killed 3 nests in seed 1, each in 45–57 s with 1 stroke and the gun. The 60 m distance and 20 m spotting work: the bot had to walk out to see it.
- **Fights feel heavy:** the 2-wave raids of 30 points often beat the bot, with 2/8 and 3/6 held. Peak goes over 80 in 20–31% of samples. That may be the bot's aim (60–78% hits) and its trips away from the base, not the knobs.

## Proposed next (needs the Lead's OK)
1. **Extend the bot's tier-1 build plan** (about half a day):
   - an assembler line for gears, and one for circuits after Electronics;
   - 2–3 more iron drills to chests;
   - load the engine before crafting research parts when the hopper is low.
   Then re-run R1b.
2. Until then, Systems can tune from the first 45 min only. The late-tier-1 bands (points at 1:20 and 2:00, tier 1 complete, breach) can't be judged yet.
