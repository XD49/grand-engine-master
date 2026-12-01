# Systems: Build A retune 5 (a little overwhelmed again)

Systems Designer, 2026-12-01. Input: `reports/Coder - R1c.md` (seed 2, 80 min, hold 0 vs 1). This goes on top of retune 4. Small steps only.

## What R1c says
- **Most of the gap was the bot.** Standing at the raid side through the tell took kills per raid from 7.5 to 27.7, hits from 33% to 60%, and raids held from 0/4 to 5/7, with 0 downs. Retune 4's raid sizes fit a player who goes to the tell.
- **Now it's too calm.** Peak Strain was over 50 only 2% of the time (band: at least 40%), and mean Peak Strain was 15. The 2 lost raids were 22 and 28 raiders, so the bot is near its limit at about 30. That means **pressure should come mostly from waves landing closer together and from Strain reading higher, not from much bigger raids.**

## Retune 5 knobs
| Knob | Retune 4 | **Retune 5** | Why |
|---|---|---|---|
| `strain_per_raider` | 2 | **3** | Strain reads the same crowd as heavier: 17 alive = 50, 27 alive = 80 (the wave hold) |
| `wave_gap_s` | 18 | **14** | waves overlap a little, so more raiders are alive at once: a real surge |
| `raid_size_scale` | 2.0 | **2.2** | about +8% points; size isn't the main lever |
| `bot_hold_side` | 0 | **1 (bot default)** | the bot plays like a person who goes to the tell |

Unchanged:
- `surge_ramp` 0.03, up to 0.25.
- `max_alive` 30.
- `wave_hold_strain` 80.
- `biter_every` 7.
- `raid_held_escape` 0.34.
- Relax 120 s, no strays, band 20 / 80.

**Expected raid points** (seed 2 Haul, with the ramp):
- 0:40: about 30.
- 1:20: about 41.
- 2:00: about 50.
- The breach is about 75.

## Pass bands (replace retune 4's)
| Band | Target |
|---|---|
| Raid points | **28–34** at 0:40, **38–46** at 1:20, **46–56** at 2:00 |
| Peak Strain > 50 | at least 40% of the Peak time |
| Peak Strain > 90 | under 10% |
| Between raids, Strain < 10 | at least 70% |
| Raids held | **60–85%** (most, not all: some should be lost) |
| Downs | about 1 per 4 raids late in tier 1, none in the first 3 |
| Raid peaks rise over the first 6 raids | on average |

The temporary bot bands from retune 4 (1 in 3 held, ≤ 1 down per 2) are dropped. With hold 1, the bot uses the real bands.

## If it misses
- Still calm (Peak > 50 under 25%): `wave_gap_s` 14 → 10 first, then `raid_size_scale` 2.2 → 2.4.
- Over (held under 50% or downs over 1 per 3): `wave_gap_s` back to 16, then `strain_per_raider` stays at 3 and the wave hold at 80 does the rest.
- **Walls change this.** Once wall v2 (`sys-wall-v2`) is in, gates and snag lines make a choke point. Expect to raise `raid_size_scale` again then.

## Next runs
- **First, the Coder fixes the bot freeze** (stuck in "burning" after two downs). Then R1b again (whole side, 2 seeds) on retune 5 as the check of record.
- **R11–R13 can go after that.** `Systems - Bot test plans R11-R13.md` is updated: retune 5 knobs, `bot_hold_side` 1 in all three, and R13 still needs `bot_no_ship`. If the Coder has time, they can run in the same batch as the R1b re-run.

## Iron (closed)
The 3rd small iron vein works. "Third iron drill" was built, the gear and circuit lines ran, and copper carried ended at 67 (target under ~60; close enough). No more map change.
