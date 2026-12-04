# Heat carry-over (A1): Coder list and bot plan (for home)
office-Systems, 2026-12-03. The rule is `reports/explore/Systems - Heat carry-over.md` (Option A, §2, §5 A1, §8). The director picked A1 on of-sys-heat-carry: one smooth curve, and a cold engine runs the factory at half speed. Every number is a knob. **Build this before Step 2 of the upgrade tree list and before the "Hot" rule in the nest list.**

---

## Step 1. One heat value, H (`EngineCore` + `Power`)
- After a ship: `H = heat_base + (H_ship − heat_base) × 0.5^(t / heat_half_life_s)`, with `heat_base` 30 and `heat_half_life_s` 15.
- Cooling starts at `cool_start_s` 190 s after the ship, if there's no ignition. H then falls to 0 over `cool_fade_s` 20 s. H = 0 is **Cold**.
- While a raid is on, cooling pauses (`cool_pause_in_raid` 1).
- `heat_time_scale` 0.5–2.0 (default 1) stretches every time above. It's the director's on-time slider (point 8).
- Send H to the engine voice and the pistons every frame, including after the ship and while cold (Sound gap 3).

## Step 2. The factory lift follows H (replaces the 40 s Surge)
- `lift = 1 + (gear mult − 1) × (H − heat_base) / (H_ship − heat_base)`. This replaces `Power.Surge` / `SurgeTime` in `Power.cs:26`.
- Cold = `EngineCore.ColdPower` 0.5 (A1, as today, just later). `cold_mode` 1 now; 2 (power cut) is kept for later.
- Remove `ColdAfter` 40, `cool_grace_s` and `cool_grace_t1_s`. **Keep it hot** becomes "ignite while H > `heat_base` + 10": each chained batch still gives +HotStep bars.

## Step 3. A re-ignite starts at the carried heat
- `start = heat_base + carry_frac 0.6 × (H − heat_base)`, never above `RedStart − carry_red_margin` 8. Today it starts at `HeatIdle` 5.
- The rev gauge opens with the needle at that start, with UI's thin red arc for the overheat zone.
- Overheat = today's meltdown, unchanged.

## Step 4. Luck saved at each ship
- Each ship adds `luck_per_heat` 0.01 × (H_ship − heat_base) to that stage's luck. At the stage end, each 1.0 turns one of the 3 offered rewards into its bigger pack. Luck resets each stage.
- Needs a small "better" tier in the reward pool. **No luck number or odds on screen** (C2). Telemetry only.

## Step 5. Screen and sound (UI and Sound, as they answered)
- UI: the gauge ring shows H; a time-left strip shows Hot / Running / Cooling with one "until cold" number. "F  Ignite · running hot" plus a red arc only while a re-ignite could overheat. Red "BLACKOUT" stays for integrity 0 only, never for cold.
- Sound: one engine voice driven by H (hot, idle, sagging idle with missed beats, silence when cold). It steps down with Art's three mouths going dark and coughs 10 s before cold.

## Knobs
`heat_base` 30 · `heat_half_life_s` 6–30, 15 · `cool_start_s` 90–360, 190 · `cool_fade_s` 10–60, 20 · `heat_time_scale` 0.5–2, 1 · `cool_pause_in_raid` 0/1, 1 · `carry_frac` 0–0.8, 0.6 · `carry_red_margin` 8 · `luck_per_heat` 0.005–0.03, 0.01 · `cold_mode` 1 · `cold_power` 0.3–1, 0.5

## Bot plan (PC1, home)
| Batch | Runs | Measure | Pass |
|---|---|---|---|
| H1 | 60 min, seeds 0–3, today's build vs carry-over | bars per hour, ships per hour | Bars per hour within ±5% of today (the half-life is the dial) |
| H2 | Same | meltdowns per hour, the start heat of each rev | Meltdowns no more than +20% vs today |
| H3 | Same | times gone cold, time spent cold | A builder bot goes cold ≤ 1× per 20 min |
