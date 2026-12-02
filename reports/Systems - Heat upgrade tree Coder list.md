# Heat upgrade tree: Coder list and bot plan (for home)
office-Systems, 2026-12-03. The rule is `reports/explore/Systems - Heat upgrade tree.md`. The director picked "four" on of-sys-heat-upgrades (12-02, 18:53Z). **The names stay PROPOSED** (GM's names are in use until a names card). Every number is a knob.

---

## Blocker: the heat curve comes first
Six of the nine nodes tune knobs from **heat carry-over Option A** (`reports/explore/Systems - Heat carry-over.md`): `heat_half_life_s`, `cool_start_s`, `cool_fade_s`, `carry_frac`, `luck_per_heat`, `cold_power`. Carry-over has **no card or pick yet**. Until it's picked, home can build Step 1 and Steps 3–4 (Relief valve, Stoker's pace), which work with today's engine.

## Step 1. Tree rows in `techs.csv` (data only)
- Add 9 rows: `water_jackets_1/2`, `banked_fire_1/2`, `steady_cycle`, `relief_valve`, `stokers_pace`, `advanced_timing`, `cold_start`. Use the costs and research times from the tree file §2. Every row requires `automation`, and each second node requires its first.
- Coal and crude are not in `parts` today. Either let `Progress.HasParts` take Coal and Crude, or leave fuel out of the cost for now (Systems is fine either way, but coal makes them feel like engine work).
- `cold_start` stays hidden until the jump start card is picked.

## Step 2. The upgrades set knobs (needs carry-over A)
- On research done, each node overrides one knob (the tree file §4 table, "After full branch" column). One helper, such as `Progress.Done.Contains(id) ? after : Knobs.Get(...)`, keeps the knob as the default.
- Water jackets: `heat_half_life_s` 15 → 11 → 8. Banked fire: `cool_start_s` 190 → 250 → 310, then `cool_fade_s` 20 → 40. Steady cycle: `carry_frac` 0.6 → 0.4. Advanced timing: `luck_per_heat` 0.01 → 0.015.

## Step 3. Relief valve (works today)
- New knob `relief_valve_per_stage` 0–2, default 0; the node sets it to 1.
- In `EngineCore.CheckMelt()`: if a valve is left this stage, don't call `Power.OnMeltdown()` or count `GameState.Meltdowns`. Instead, set heat to `HeatIdle`, use up one valve, and log `Telemetry "valve_lifted"`. Refill at the ship.
- On screen: UI decides the text ("Valve lifted" is GM's word). Sound: a sharp steam blow, not the meltdown.

## Step 4. Stoker's pace (works today)
- New knobs `hot_hands_mult` 1–1.3 (node: 1.15) and `hot_hands_at` 50–90, 70.
- While rev heat ≥ `hot_hands_at`, hand-mining and hand-feeding speed ×`hot_hands_mult`. No other speeds change.

## Step 5. Cold start (later)
Only after the jump start card is picked: `cold_power` 0.5 → 0.7 and relight from 1 hand-fed coal.

## Bot plan (PC1, home)
| Batch | Runs | Measure | Pass |
|---|---|---|---|
| T1 | 60 min, seeds 0–3, one batch per branch fully bought vs none | bars per hour, meltdowns per hour, ships per hour | No single branch adds over +10% bars per hour |
| T2 | Governor branch vs none | meltdowns per hour, valves used | Meltdowns drop; Relief valve used ≤ 1 per stage |
| T3 | All four branches | bars per hour vs none | Total gain ≤ +25% |
