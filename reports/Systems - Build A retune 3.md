# Systems: Build A retune 3 (the director's pick: surges and rests, each surge a bit stronger)

Systems Designer, 2026-12-01. **Locked:** `sys-pressure` = **B, surges and rests**. The director: "each surge slowly adds more intensity (adjust in playtest)".
This goes on top of retune 2. The R1b results may move these numbers again.

## What "surges and rests" means in knobs
Fewer, bigger raids with real calm between them, with each raid a little stronger than the one before in the same session.

| Knob | Retune 2 | **Retune 3** | Why |
|---|---|---|---|
| `noise_per_ship` | 10 | **7** | a raid about every 8 min for a steady shipper (was 5–6) |
| `noise_floor_per_min` | 2 | 2 | keep |
| `calm_boost` | 1.5 | **1.0** | no push during calm; the rest is real |
| `raid_size_base` / `raid_size_scale` | 6 / 2.6 | **8 / 3.4** (power 0.33) | about 1.3× bigger: Haul 766 → 39 points, 15,000 → 92 |
| `wave_count` / `wave_gap_s` | 2 / 12 | **3 / 12** | a surge: three waves land close together |
| `relax_s` | 60 | **120** | a longer rest after each raid |
| `stray_per_gap` | 1 | **0** | no strays: calm means calm |
| `band_low` / `band_high` | 35 / 65 | **20 / 80** | wider band: sharper peaks are allowed |
| `wave_hold_strain` | 80 | **90** | hold back a wave only when it's really too much |
| **new `surge_ramp`** | — | **0.05** | each raid in this play session is 5% bigger than the last (points × (1 + 0.05 × raids so far this session)) |
| **new `surge_ramp_max`** | — | **0.5** | the ramp stops at +50% (raid 11 onward) |

- **"Session"** = since the game was loaded. A fresh session starts gentle and builds. Haul still sets the base size, so the ramp is on top of the world's growth.
- **Tune it in playtests:** `surge_ramp` 0.03 is gentle and 0.08 is steep; `surge_ramp_max` caps a long session.
- **Strain pass bands for B** (they replace retune 2's for R11/R12):
  - In raids, Strain over 50 for at least 40% of the Peak time; over 90 less than 10%.
  - Between raids, Strain under 10 for at least 70% of the time (real rest).
  - Each raid's peak Strain is higher than the last over the first 6 raids of a session, on average.
- **Downs:** about 1 per 4 raids late in tier 1 (bigger surges, so slightly more than the old 1 per 5); none in the first 3.

## Second call-down timing (locked, `sys-calldowns` A)
- **Crater fuel** (Crater Bore) unlocks in **late tier 2**, about 4:00–4:45 of play.
- **The second call-down, the Service Crate, also arrives in late tier 2** (it was tier 2 start). The Magneto moves to early tier 3. Neither is in Milestone 1.
