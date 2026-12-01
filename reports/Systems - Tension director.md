# Systems: raids driven by shipping, held by a tension director

Systems Designer, 2026-12-01. This is an add-on to `Systems - Loop v3.md` (approved, with the **nest**; "nest" replaces "burrow" and "den", GM draft). **Locked 2026-12-01 (card `sys-pressure`): B, surges and rests, each surge a bit stronger than the last.** Knob values in `Systems - Build A retune 3.md`.
Picture: `ArtSource/Board/Loop/pressure_v1.png`.

**The director's ask, in their words:** "Make sure that the rate is triggered by our engine shipping and not through the building progression... I want people to feel a little bit overwhelmed all the time, but not too much and not too little."

## What changes from Loop v3
| | Loop v3 (time and tier) | Now (shipping plus a director) |
|---|---|---|
| When a raid comes | about every 4 min in tier 0, 6 min in tier 1 | when **Noise** fills to 100. Noise fills **only from engine ships**, plus a slow floor |
| How big | 3.7 × √(play minutes) × (1 + Noise/100) | from **Haul**, the bars you have shipped in total: **points = 6 + 1.2 × √Haul** |
| Who keeps it "a little overwhelmed" | nobody | the **tension director**, using a hidden pressure meter called **Strain** |
| Noise from drill surges | yes (today's code) | **no**. Building never calls raids; only the engine does. |

A slow builder ships less, so they get smaller raids at a similar rhythm. A fast builder ships more, so they get bigger raids. The director keeps both in the same pressure band.

## 1. Noise: the raid clock (from shipping only)
- Each ship adds Noise. **noise per ship = 10 × (bars in this ship ÷ your average of the last 5 ships)**, capped at 30.
  - A normal ship adds about 10. A greedy double ship adds about 20.
  - The average makes it scale-free: early hand ships and late factory ships both count about 10.
- **Floor:** +2 Noise per minute, even if you never ship. Nobody waits forever.
- **At 100:** the raid starts (the tell), and Noise resets to 0.
- Typical rhythm: one ship about every 40 s gives about 17 Noise a minute, so a raid about every 5–6 minutes.

## 2. Haul: the raid's size
- **points = 6 + 1.2 × √Haul**, where Haul is bars shipped this world. Siphon = 1 point, Knocker = 6.
- Examples: 25 bars → 12 points; 300 bars → 27; 1,000 → 44; 3,000 → 72.
- **Knockers** still follow v3's schedule (a herald at the first raid after Haul 250, then from tier 1's second half), but they are counted inside the points.
- Peaks stay: the herald raid and the big raid are × 1.3.

## 3. Strain: the hidden pressure meter (0–100)
Strain rises with what the player feels and falls when things are quiet.
- **+2 per raider alive** (counted each second, smoothed over 5 s)
- **+0.5 per % of Driver health missing**
- **+5 per building wrecked** (fades over 60 s)
- **+1 per ore stolen** (fades over 60 s)
- When none of these apply, it falls back to 0 over about 30 s.

## 4. The tension director (keeps Strain in the band)
The target is the **band: Strain 35–65**, "a little overwhelmed". It works in three moods, like a Left 4 Dead style director:

| Mood | When | What the director does |
|---|---|---|
| **Build-up** | between raids, Strain under 35 for more than 60 s | Noise fills **×1.5**, so the next raid comes sooner. After 90 s of calm, **strays** come: 2–4 quiet Siphons with no tell, going for drill buffers. That is the light "all the time" pressure. |
| **Peak** | during a raid | Waves come every 20 s. If Strain goes over 80, **the next wave waits** until Strain drops under 60. If it stays over 90 for 10 s, the last wave shrinks by 30%. |
| **Relax** | after a raid ends | Noise is frozen for 60 s and there are no strays. This is time to mend and breathe. |

Never: no raid while the Driver is down, none in the first 4 minutes, none during the breach, and **no tell during a burn** (it starts when the burn ships, at most 20 s later; Build A retune 1).

## 5. Knobs for playtests (one table, in `knobs.csv`)
| Knob | Start value | What it moves |
|---|---|---|
| `noise_per_ship` | 10 | how often raids come for an active shipper |
| `noise_floor_per_min` | 2 | the longest wait for a player who never ships |
| `noise_ship_cap` | 30 | how much one greedy ship can pull |
| `raid_size_base` / `raid_size_scale` | 6 / 1.2 | how big raids are for a given Haul |
| `band_low` / `band_high` | 35 / 65 | the "a little overwhelmed" band |
| `calm_boost` | 1.5 | how hard the director pushes when it's calm |
| `stray_after_s` / `stray_count` | 90 / 2–4 | the light constant pressure |
| `wave_hold_strain` | 80 | when the director holds back a wave |
| `relax_s` | 60 | the breather after a raid |
| `max_alive` | 40 | a hard cap on raiders at once |

## 6. Bot checks (added to the #10 plan as R11 and R12)
| Run | Setup | Pass band |
|---|---|---|
| **R11 Slow builder** | the defender at half build speed, ships about once a minute, 60 min | Strain in the band 50–70% of play time; a raid at least every 8 min; raids smaller than R12's |
| **R12 Fast builder** | today's bot, ships about every 30 s, 60 min | Strain in the band 50–70% of play time; raids no more often than every 3.5 min; held waves happen but under 1 per raid on average |
| **R11 vs R12** | same seeds | raids per hour within 30% of each other; points per raid follow Haul |
| **R13 Never ships** | the bot builds but never ships, 30 min | a raid about every 15 min from the floor; strays keep Strain off 0 |

**Pass bands revised after Build A (retune 2):** "in the band 50–70% of play time" above is replaced. During raids, Strain is in the band at least 50% of the Peak time and over 80 less than 10%. Over the whole run, Strain is over 5 for 35–55% of the time, with no stretch at 0 longer than 3 min after the first raid. Tier 0 is about 75% factory time, so the band is for fights, and the hum between raids comes from strays.

The bot logs a `STRAIN` line every 10 s and a `MOOD` line on each change, so the curve can be drawn after the run.

## The director's choice (card `sys-pressure`)
Pick the shape of the pressure over time. Each one is a set of knob values, not new code:
- **Steady band (recommended):** what is described above. Always a little pressured, with small dips after raids.
- **Surges and rests:** bigger raids, longer rests (relax 120 s, no strays, band 20–80). Sharper peaks, real calm between them.
- **Rising tide:** pressure climbs through each tier to a big raid, then resets (calm boost grows over time, no relax freeze). It feels like a countdown to a boss.
