# Coder: R1b re-run (2:20 h, the whole first side), retune 3, bot tier-1 build fixed, 2 seeds

Status: **not committed**. Tests: no failures, 1 skipped (casino words). The bot ran at speed 8 with think time on.
Logs: `GrandEngine/PlaytestLogs/bot_2026-12-01_17-06-40.txt` (seed 1) and `bot_2026-12-01_17-52-51.txt` (seed 2).
Knobs: retune 3 (surges and rests, 3 waves, `surge_ramp` 0.05 up to 0.5, no strays, band 20–80, `wave_hold_strain` 90, `relax_s` 120), **but `raid_size_base`/`raid_size_scale` stay 6 / 2.6** (Systems' correction).

## Verdict: the economy now holds up; the raids beat the bot
- **The stall is gone.** The bot ships for the whole run. Haul is 7453 and 4705 bars (R1b: about 1000). Tier 1 is **complete at 2:03** in seed 1 (band 1:55–2:20). Seed 2 has 2 techs left.
- **Raids are now the problem: 0 raids held out of 23.** Downs: 25 in 12 raids (seed 1) and 8 in 11 (seed 2). The target is about 1 per 4.
- **Strain sits at the top:** almost every raid peaks at Strain 100 from raid 4 on. Peak is over 90 for 26–32% of the time (band: under 10%).

## Against the pass bands
| Band | Target | Seed 1 | Seed 2 |
|---|---|---|---|
| Automation | 0:30–0:45 | 0:27 | 0:28 |
| First nest | 0:45–1:00, killed by 1:10 | 0:37, killed 0:48 | 0:38, killed 0:52 |
| Raid points | ~30 at 0:40, 45–55 at 1:20, 70–90 at 2:00 | 42 / 64 / 81 | 35 / 55 / 70 |
| Tier 1 complete | 1:55–2:20 | **2:03** | no (2 left) |
| Breach won | by 2:30 | failed at 2:04 (downed; 124 raiders in 3 waves) | not reached |
| R3: Peak Strain > 50 | ≥ 40% of Peak | 72% | 58% |
| R3: Peak Strain > 90 | < 10% | **32%** | **26%** |
| R3: between raids Strain < 10 | ≥ 70% | 98% | 99% |
| R3: each raid peaks higher (first 6) | on average | 3 of 5 rises (stuck at 100 from raid 4) | 3 of 5 (stuck at 100 from raid 3) |
| Downs | ~1 per 4 raids, none in the first 3 | 25 in 12 (first in raid 1) | 8 in 11 (first in raid 2) |
| Raids held | (most) | 0 / 12 | 0 / 11 |

Raid points run high in seed 1 because its Haul grows fast (1488 at 40 min) and the ramp is on top (+50% by raid 11). The raids grow 19 → 81 raiders. The bot has only its gun and the stroke: it kills 13–24 per raid, whatever the size.

## What I changed in the bot (`BotPlayer.cs`)
1. **The build plan goes past "two labs":** a gear assembler line (output chest → assembler → belt → chest), more iron drills to chests, a circuit assembler line (bars on a filtered belt plus gears from the gear chest), and **big iron drills** after Deep drilling.
2. **The engine is fed first:** after Automation, raw ore the bot carries goes in the hopper while it's under half full, before it is hand-crafted into research parts. Ore for the next building is kept back. (Using this from minute 0 broke the opening, so it waits for Automation.)
3. **A step that can never fit is skipped** (no free vein, no room) and doesn't block the steps after it.
4. Retune 3 in `knobs.csv`, plus the surge ramp in `Director.cs` (`SessionRaids`, reset on each Play start; points × (1 + 0.05 × raids so far, at most +0.5)).

## Findings for Systems
- **The map caps tier-1 iron.** Only 2 small iron veins are inside the power field, and both are used by minute 10. Drills need power, so the "third, fourth and fifth iron drill" steps were always skipped. The 2 big veins need the big drill (Deep drilling, about 1:20–1:40). Iron is the bottleneck: copper bars pile up (up to 160 carried) while iron runs short. Is this intended? Options: one more small iron vein in the field, or a wider early field.
- **Raids vs one gun:** with the economy working, raid size follows Haul as designed (seed 2 is close to the bands), but a lone Driver with a gun can't hold 40–80 raiders. Downs and "Peak > 90" are far over. Systems' next lever was `wave_hold_strain` 90 → 80. That will help a little, but the bigger gap is defence (no turrets or walls yet). Part of it is the bot (66% hits, no kiting), so the downs may be too high compared with a person.
- **Nests work:** 4 of 5 and 5 of 5 killed, in 42–56 s each, with 1–2 strokes.

## Bot limits still open
- **The circuit line jams:** copper bars fill the belt end and block the iron bars behind them, so the circuit assembler waits for iron. The bot still hand-crafts circuits. Fix: two filtered inserters (one iron, one copper) or two belts. Not done.
- One run broke a lab (seed 1 finished with 1 lab). The bot doesn't repair.
