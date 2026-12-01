# Systems: Build A retune 2 (knobs.csv), and when to run R1b

Systems Designer, 2026-12-01. Input: `Coder - Build A items 2, 4, 7.md`, bot logs `bot_2026-12-01_14-22-13.txt` (40 min) and `bot_2026-12-01_14-25-45.txt` (nest test).
These are numbers for the Coder. Nothing here needs the director.

## The Coder's two calls
- **(a) 1 free stroke when the stroke unlocks: confirmed.** Without it, the player must ship about 10 times (about 7 minutes) before the first strike, so "first nest, first Knocker, first strike" can't happen in one go. The second stroke comes from ships while the player scouts the nest: the first "save it for the nest" moment.
- **(b) Strays and nest Siphons don't count as raiders: confirmed for the raid report and the held rule.** They must **still count in Strain** (raiders alive), because they are pressure the player feels. Please check that `aliveSmooth` counts them.
- **Change to strays:** strays are **never biters**. They sneak in for drill buffers and spills (Tension director §4), not for the Driver. In run A, strays downed the bot at 4.4 min, before the first raid.

## What the 40-minute log says (my read)
| | Run A | What it means |
|---|---|---|
| Strain 0–5 | 57% of the time | the factory time between raids. That is right for tier 0 (about 75% factory) |
| Strain 5–35 | 34% | strays, small fights, damage healing |
| Strain 35–65 (the band) | 7% | |
| Strain 65+ | 2% | |
| During raids (Peak) | average Strain 31, **3.8 raiders alive** | raids trickle in: 3 waves 20 s apart, and the bot kills each wave before the next lands |
| Raid size | 13 → 39 points, Haul 766 by 40 min | grows faster than v3 (about 30 at 0:40) |
| Strays | 48 Siphons in 14 visits; the first at 3.8 min | too many, too early |

**The band target was wrong, not the director.** "A little overwhelmed all the time" can't mean Strain 35–65 for 50–70% of all play while tier 0 is about 75% factory time. A raid every 5–7 minutes is the right rhythm. The fix is to make each raid **feel** fuller and to keep a light hum between raids, not to fight non-stop. New pass bands (also written into `Systems - Tension director.md` §6):
- **During raids:** Strain in the band at least 50% of the Peak time, and over 80 less than 10%.
- **Over the whole run:** something going on (Strain over 5) for 35–55% of the time, and **no stretch of Strain 0 longer than 3 minutes** after the first raid.
- Downs: about 1 per 5 raids, none in the first 3. Downs from strays: 0.

## Retune 2 (knobs.csv)
| Knob | Now | **Retune 2** | Why |
|---|---|---|---|
| `raid_size_scale` | 1.2 | **2.6** with a new knob **`raid_size_power` 0.33** (cube root instead of square root) | fits v3 across the whole side: Haul 766 → 30 points, 5,000 → 51, 15,000 → 70, 40,000 → 94. A square root cannot fit both 0:40 and 2:00. |
| *(if no code change)* `raid_size_scale` | 1.2 | 0.9 (keeps the square root) | right at 40 min, likely too big by 2:00. R1b tells us |
| `wave_count` | 3 | **2** | raids land fuller: more raiders alive at once |
| `wave_gap_s` | 20 | **12** | the second wave lands while the first is still fighting |
| `strain_per_raider` | 2 | **3** | 10 raiders alive ≈ 30 Strain before damage |
| `stray_after_s` | 90 | **150** | |
| `stray_min` / `stray_max` | 2 / 4 | **1 / 3** | |
| **new** `stray_per_gap` | (no limit) | **1** | at most one stray visit between two raids. About 6 visits in 40 min, not 14 |
| **new** `stray_after_first_raid` | (time check) | **1** | no strays before the first raid. Run A's strays came at 3.8 min |
| **new** `stray_biters` | (strays bite) | **0** | strays go for buffers, not the Driver |
| `nest_spot_m` | 35 | **20** | you have to go and look |
| **new** `nest_min_dist_m` | — | **60** | a nest digs in at least 60 m from the Driver, so it is never on top of the base |

Everything else stays: Noise per ship, floor, calm boost, relax 60 s, the nest's numbers (the bot killed it in 35 s with 2 strokes + gun, a good first fight), the stroke charge (1 per 10 ships, hold 2), and the retune 1 bite values (3 downs in 6 raids, one from strays; that should drop once strays don't bite).

## When to run R1b (the whole first side, 2:20 h)
**Now, right after retune 2.** Build A is feature-complete, and a 40-minute run can't show items 4 and 7 (the first nest comes at about 46 min). Research pace is on target: Automation at 36 min against v3's 0:40.

- **R1b setup:** the defender bot with think time, 2:20 h of play at speed 8 (about 18 real minutes), **2 seeds**.
- **R1b pass bands** (Loop v3 timeline):
  - Automation 0:30–0:45; first nest 0:45–1:00, killed by 1:10.
  - First Knocker at the first nest; Knockers in every second raid from about 1:00 and in every raid from about 1:20.
  - Raid points about 30 at 0:40, 45–55 at 1:20, 70–90 at 2:00.
  - Tier 1 complete 1:55–2:20.
  - Breach won by 2:30.
  - The new Strain bands above. Downs about 1 per 5 raids late in tier 1.
- **Logs Systems needs:** the `STRAIN` and `DIRECTOR` lines, Haul at each raid, `nest_*` events, `stroke_*` events, research times.
- **After R1b:** R11 (slow builder), R12 (fast builder) and R13 (never ships), 60 min each, using the bot's think time as the speed knob (slow = 6–8 s, fast = 1–2 s).
