# Systems: Build A retune 4 (raids sized to what one gun can hold)

Systems Designer, 2026-12-01. Input: `reports/Coder - R1b re-run.md` and its two logs. This goes on top of retune 3 (B, surges and rests, locked). B's shape stays: fewer, bigger raids, rising through the session. Only the sizes and the Strain scale change.

## What the re-run says
- **The economy holds.** Haul is 7453 / 4705, Automation is at 0:27, and tier 1 completes at 2:03 in seed 1. No economy changes beyond the iron note below.
- **Raids are lost from the first one.** Raid 1 (19 Siphons) was lost with 11 killed and 8 got away. The bot kills 9–22 per raid, whatever the raid size, while raids grow 19 → 66.
- **Strain at 100 is partly a scale bug, not only pressure.** `strain_per_raider` 3 means 34 alive = 100. Every raid over about 35 pins Strain at 100, so "Peak > 90" can't pass with B-sized raids, however well you fight.

## How much is the bot, how much is the tuning
I worked this out from the logs (seed 2):
- The gun fires 5 shots a second, and a Siphon has 3 hp. That's up to 100 kills a minute in theory.
- The bot fired 2,459 shots. Each nest takes about 225 hits (45 hp at 0.2), so the 5 nests ate about 1,100–1,250 shots. **That leaves about 110 shots per raid, about 22 s of firing in a raid that lasts about 60 s.**
- So the bot spends about two thirds of each raid walking (37–39 defend trips), not shooting. Its aim (61–66% hits) is fine.

**Estimate:** a person who stands at the raid side during the tell fires for about 40–45 s, roughly double the bot. That's about 30–40 kills per raid at 2:00.
- To hold a raid you must kill 66% (`raid_held_escape` 0.34), so a person holds about 45–55 raiders late in tier 1, and the bot about 25.
- **Split:** about half the gap is the bot (positioning), and half is tuning (B raids at 2:00 are 70–80, past what one gun holds in a raid window; M1 has no turrets, they're tier 2).

**Check to confirm (Coder, cheap):** add `shots`, `hits` and `fire_s` (seconds firing) to each `RAID LOST` / `RAID HELD` line. Also add a bot-only knob `bot_hold_side` (1 = during the tell the bot walks to the raid side and stays in Fight there until the raid ends). Run R1c on seed 2 for 80 min: once with retune 4 and `bot_hold_side` 0, once with 1. If the 1 run roughly doubles kills per raid, the person estimate stands.
A raids-off run isn't needed: the economy already holds with raids on.

## Retune 4 knobs
| Knob | Now (retune 3, size 6/2.6) | **Retune 4** | Why |
|---|---|---|---|
| `raid_size_base` / `raid_size_scale` | 6 / 2.6 | **6 / 2.0** | Haul 1,000 → 26 points, 2,500 → 33, 4,500 → 39 (before the ramp) |
| `surge_ramp` | 0.05 | **0.03** | still rises each raid, more gently |
| `surge_ramp_max` | 0.5 | **0.25** | late raids are at most +25%, not +50% |
| `strain_per_raider` | 3 | **2** | 50 alive = 100, so a full B surge reads high but not pinned |
| `max_alive` | 40 | **30** | no 40-strong blob on one gun; the rest queue behind |
| `wave_gap_s` | 12 | **18** | the gun clears a wave before the next lands |
| `wave_hold_strain` | 90 | **80** | the planned first lever |
| `biter_every` | 5 | **7** | fewer Siphons go for the Driver, so downs track raid size less steeply |

Unchanged: `raid_held_escape` 0.34 (I'm not moving the goal to fit the bot), relax 120 s, no strays, band 20 / 80, Noise.

**Expected raid points** (seed 2 Haul, with the ramp):
- 0:40: about 28.
- 1:20: about 38.
- 2:00: about 48.

The breach is 1.5 × raid size, so about 72 instead of 124.

## New pass bands for raid points (replace retune 2's)
| Time | Old band | **New band** |
|---|---|---|
| 0:40 | ~30 | **26–32** |
| 1:20 | 45–55 | **34–42** |
| 2:00 | 70–90 | **44–54** |

- Strain bands stay B's (retune 3).
- **For the bot**, add these until `bot_hold_side` exists:
  - At least 1 raid in 3 held.
  - Downs at most 1 per 2 raids.
- With `bot_hold_side` 1, the real targets apply:
  - Most raids held.
  - About 1 down per 4 raids, none in the first 3.

## Risks
- **Too soft for a good player?** The bot is the weak case. If people hold everything, raise `surge_ramp` back to 0.05 first, since it's the director's "each surge adds intensity" knob.
- **The wall pick (sys-wall) changes this.** Low walls and gates slow raiders at chosen choke points, so a person holds more. Re-check sizes once walls are in.
- R11–R13 (`Systems - Bot test plans R11-R13.md`) run on retune 4, after R1c.

## Iron veins in the power field (note)
- **What happens:** only 2 small iron veins sit inside the early power field. They're used by minute 10, and the 2 big veins need Deep drilling (about 1:20–1:40). From minute 10 to minute 80, iron caps tier 1, and copper piles up (160 carried).
- **Intended?** Partly. One scarce ore is good Factorio pressure, and it makes Deep drilling feel big. But 70 minutes with no way to grow iron is a wall, not a choice. It also hides the circuit line's real pace.
- **Recommendation:** add **one more small iron vein inside the early field**, on the raid side if possible, so expanding iron means building where raids come. Don't widen the field: that moves the defence edge and the wall work.
- **Check:** in the next run, iron should no longer be the only thing short between 0:10 and 1:20. Copper carried should stay under about 60.
- The circuit belt jam is a bot limit (two filtered inserters fix it). It isn't a map problem.
