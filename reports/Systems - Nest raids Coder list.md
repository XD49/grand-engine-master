# Nest raids 1–5: Coder list and bot plan (for home)
office-Systems, 2026-12-03. The rule is `reports/explore/Systems - Nest raids 1-5.md`. The director picked "heat" on of-sys-nest-raids (12-02, 18:53Z). Every number is a knob.

---

## Now unblocked (12-03)
- **Heat carry-over is A1:** "Hot" means carry-over heat above `heat_base` + `nest_heat_margin` (30 + 10). Build carry-over first; until then the stand-in is `Power.Surge > 0`.
- **The Seizer is decided** (v2 "parts", shape B): build it from `reports/Systems - Seizer fight Coder list.md`, then the two Seizer heat links in Step 3.

## Step 1. Nests scale by number (`Nest.cs`, knobs only)
- `Nest.MaxHp` becomes `nest_hp_base` 45 + `nest_hp_per` 15 × (Made − 1): 45 / 60 / 75 / 90 / 105.
- `nest_spawn` 3 + round(`nest_spawn_per` 0.5 × (Made − 1)): 3 / 4 / 4 / 5 / 5. Add one Glowplug every 2nd wave from nest 2 (2 per wave at nest 5).
- `Fight.cs:238`: the raid multiplier becomes `nest_raid_mult_base` 1.2 + `nest_raid_mult_per` 0.05 × (Made − 1).
- `nest_count_max` 5: after nest 5, nests repeat nest 5's setup.

## Step 2. Guards per nest (`Nest.Make()`)
- Today only nest 1 gets the herald Knocker. Extend that with two tables: `nest_guard_knockers` 1/1/1/2/2 and `nest_guard_hunters` 0/0/2/2/3. Place them around the nest the same way as the herald (`guardAt`).
- Nest 1 keeps exactly the herald. From nest 2, the Knocker counts as the Seizer's escort once the Seizer exists.

## Step 3. Heat links
| Link | Build | Knobs |
|---|---|---|
| The nest smells heat | While Hot and a nest stands, send 2 Siphons a minute from the nest toward the base, outside Noise (no raid points) | `nest_heat_strays_per_min` 0–4, 2; `nest_heat_margin` 5–20, 10 (carry-over only) |
| A meltdown is loud | In `EngineCore.CheckMelt()`, add Noise. A Relief valve lift adds none | `meltdown_noise` 0–25, 15 |
| The Seizer steals heat | A gripping Seizer drains heat to cold in 10 s and blocks ignition (Seizer Coder list Step 5) | `seizer_engine_drain_s` 5–20, 10 |
| The fire comes home | A kill sets heat to 90 on the carry-over curve with a ×1.5 lift, no rev, no overheat risk | `seizer_kill_heat` 90; `seizer_kill_lift` 1.5 |

## Step 4. Text
Replace the nest kill flash (the casino word, ch 11 C2) with a plain line, such as "Nest cleared. The ground goes quiet." UI and GM set the final text.

## Bot plan (PC1, home)
| Batch | Runs | Measure | Pass |
|---|---|---|---|
| N1 | 90 min (to reach nest 4), seeds 0–3, no Seizer | assault length per nest, downs per assault, buildings lost to pressure raids | Each assault inside target ±50% (nest 1: 60–90 s) |
| N2 | Same, with strays on | strays sent while Hot, share of all raider kills | Strays ≤ 15% of kills |
| N3 | After the Seizer lands | as N1 plus Seizer fight length | ≤ 1 down per assault from nest 2 on |
