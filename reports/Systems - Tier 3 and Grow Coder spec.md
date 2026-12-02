# Tier 3 (Clinker) and nest Grow: Coder spec (for home)
office-Systems, 2026-12-03.

**DECIDED by the director (2026-12-03):**
- **GROW** on of-sys-third-hour (20:16);
- **CLINKER** on of-sys-tier3-resource (20:17).

The rules are in:
- `reports/explore/Systems - Third hour pacing sheet.md` §4;
- `reports/explore/Systems - Tier 3 content plan.md` (v2).

**Names are DECIDED** (of-sys-tier3-names). **Numbers are PROPOSED** until bot P3 checks them.

**Tags used below:**
- **[BUILD]**: a Coder must write code.
- **[NUMBER]**: only a value, a `knobs.csv` row, or a CSV row.

Every [BUILD] item reads its numbers from knobs, with the default given.

**Build order:** 1 → 2 → 3 → 4 → 5 → 6. Steps 1 and 2 don't need the new items, so they can ship first.

**Builds on:**
- the nest raids Coder list (nests 1–5 setup);
- the heat carry-over A1 list (H, `RedStart`).

Neither is in code yet (`Nest.cs` has one `nest_hp` today).

---

## 1. Pry bar per tier (the R1 fix) [BUILD]
Today only tier 1 earns a pry bar (`Fight.cs:569–576`, `Tier1Done`, `Tier1Cols` 2).
- Make it general. Tier *k* is complete when every tech in columns ≤ `tier_cols[k]` is researched. Each completed tier gives `Charges++`, with the same `OpenCount + Charges < 4` cap and the same flash and telemetry (`tier{k}_complete`).
- `tier_cols` [NUMBER]: string, default `2,5,8`. Tier 1 = columns 0–2; tier 2 = columns 3–5 (+ steelcast); tier 3 = columns 6–8.
- `tier_pry_min` [NUMBER]: string, default `0,0,330`. A pry bar earned for tier *k* can't start a breach before this minute.
  - Tier 3's bar (side 4) waits until 330 (the tiers.csv tier 4 target), because tier 4 has no content yet.
  - The old `tier2_pry_min` 195 isn't needed now that tier 3 content exists.
- **Test:**
  - Research columns 0–5: you hold a second pry bar, and side 3 opens with it.
  - Research columns 6–8 at minute 170: a third bar is held, but a breach can't start before 330.

## 2. Nest Grow (nests 6 and on) [BUILD] + [NUMBER]
- **[BUILD]:** from nest 6 (`Nest.Made ≥ 6`), use nest 5's setup plus steps, where `s = Made − 5`:
  - nest hp = nest 5 hp + `nest_repeat_hp_step` × s;
  - Seizer hp = nest 5 Seizer + `nest_repeat_seizer_step` × s, capped at `nest_repeat_seizer_max`;
  - raid mult = nest 5 mult + `nest_repeat_mult_step` × s, capped at `nest_repeat_mult_max`;
  - guards: one more per step, alternating, Glowplug first, capped at `nest_repeat_guard_max` guards in all.
- **[NUMBER]:**
  - `nest_repeat_hp_step` 15
  - `nest_repeat_seizer_step` 50
  - `nest_repeat_seizer_max` 600
  - `nest_repeat_mult_step` 0.05
  - `nest_repeat_mult_max` 1.6 (the raid cap)
  - `nest_repeat_guard_max` 9
  - `nest_repeat_on` 0/1, default 1. 0 means today's repeat of nest 5.

| Nest | Nest hp | Guards | Seizer | Raid mult |
|---|---|---|---|---|
| 5 | 105 | 2 Knockers + 3 Glowplugs | 300 | ×1.4 |
| 6 | 120 | 2 Knockers + 4 Glowplugs | 350 | ×1.45 |
| 7 | 135 | 3 Knockers + 4 Glowplugs | 400 | ×1.5 |
| 8 | 150 | 3 Knockers + 5 Glowplugs | 450 | ×1.55 |
| 9 | 165 | 4 Knockers + 5 Glowplugs | 500 | ×1.6 (cap) |
| 11+ | +15 each | 4 Knockers + 5 Glowplugs (cap) | 600 (cap) | ×1.6 |

- **Test:** with `nest_every_s` 60 in a debug run, nests 6–9 spawn with the table's values, and nest 12 stays at the caps. With `nest_repeat_on` 0, nest 6 is the same as nest 5.

## 3. New items [BUILD]
- Add 5 to `OreType`: **Clinker, SteelBar, SteelPlate, TemperedSteel, HeatCore**, plus values, mend values and colours in `Ore`.
- Mends:
  - SteelPlate 4 [NUMBER];
  - HeatCore 8 [NUMBER];
  - SteelBar and TemperedSteel as bars.
- **Art (through the Office Lead):** recolours only.
  - Clinker = the coal lump with a glowing crust.
  - Steel bar = the iron bar, blue-grey.
  - Tempered steel = the steel bar with a hot edge.
  - Plate = a small flat box (the only new mesh).
  - Heat core = the lens shape, ember colour.
- Grey boxes are fine until the art lands.
- **Test:** each item can be spawned with F12, carried, shelved and fed, and shows its name on Alt.

## 4. Hot-cast steel and the steel window [BUILD] + [NUMBER]
- **[BUILD], in the engine's smelt** (where iron ore becomes IronBar): with **steelcast** researched, if `steel_hot_h ≤ H < RedStart − steel_red_margin`, each iron bar becomes a SteelBar with chance `steel_share`.
  - **Never at or above `RedStart − steel_red_margin`.** This is the director-approved guard: no steel for risking meltdown.
- **[NUMBER]:**
  - `steel_hot_h` 60
  - `steel_red_margin` **8**
  - `steel_share` 0.5
- **Test:**
  - Hold H at 70 with the red at 90: ~50% steel.
  - Hold H at 85 (inside the margin): 0% steel.
  - Before steelcast: 0% steel.
  - Telemetry: `steel_cast` (count, H).

## 5. Clinker: drop and burn [BUILD] + [NUMBER]
- **Drop [BUILD]:** when a nest is killed, its warm crater (already built) becomes a deposit of `crater_clinker_amount` clinker.
  - It can be gathered by hand at any time.
  - With **clinkerburn** researched, a drill can work it.
  - Each crater is used up when empty.
  - **Locked sys-nest:** "the crater gives a fuel beyond coal".
- **Burn [BUILD]:** the chamber takes clinker like coal (`EngineCore.Feedable`, the coal limits). One clinker = `clinker_fuel_value` coal.
  - A batch whose fuel is at least `clinker_burn_share` clinker is a **clinker burn**, with three effects:
    - the ship's heat H_ship is raised by `clinker_heat_bonus`, still clamped under the meltdown rules as today;
    - that ship's Noise is × `clinker_noise_mult` (raids grow, per the GM lore);
    - steel cast in a clinker burn comes out as **TemperedSteel** with chance `tempered_share`.
  - Before clinkerburn is researched, clinker is hand fuel only, with no heat bonus.
- **[NUMBER]:**
  - `crater_clinker_amount` 120
  - `clinker_fuel_value` 1.5
  - `clinker_burn_share` 0.5
  - `clinker_heat_bonus` 15
  - `clinker_noise_mult` 1.5
  - `tempered_share` 0.5
- **Test:**
  - Kill a nest: the crater holds 120 clinker.
  - A clinker burn ships with H 15 higher, and the Noise per ship goes from 7 to 10.5.
  - Tempered steel appears only in clinker burns.
  - Telemetry: `clinker_gathered`, `clinker_burn`.

## 6. Recipes and research [BUILD] (recipes) + [NUMBER] (techs.csv rows)
**Assembler recipes [BUILD]** (`Assembler.Recipes`, 3–4 inputs, v6.4 rule):

| Recipe | Inputs | Time | Unlocked by |
|---|---|---|---|
| SteelPlate | 2 SteelBar + 1 Gear | 8 s | plating |
| HeatCore | 1 TemperedSteel + 1 SteelPlate + 1 Lens | 20 s | heatcore |

**Forge [BUILD]:** the great charge (1 HeatCore + 2 AuriteCut) gives a Power Stroke charge worth `great_charge_value` 2. Unlocked by greatforge.

**Effects [BUILD]:**
- `plated`: a building fed 1 SteelPlate takes × `plated_dmg_mult` 0.75 raid damage.
- `warmreach`: warm ground + `warmreach_m` 15, one time.
- `refining4` and `tolerance4`: the same code paths as refining3 and tolerance3 (just values).

**techs.csv rows [NUMBER]:**
- Columns: `id,name,col,slot,prereq,cost,embers,time,desc`.
- Names are DECIDED (§8); ids are final.
- Slots: next free in the column.

| id | name (GM) | col | prereq | cost | embers | time | what it does |
|---|---|---|---|---|---|---|---|
| steelcast | Hot casting | 3 | refining2 | Circuit*20 Gear*30 | 6 | 400 | Iron smelted hot (below the red) comes out as steel |
| clinkerburn | Clinker firing | 6 | steelcast | SteelBar*20 Circuit*20 Lens*4 | 10 | 300 | The chamber takes clinker; a clinker burn ships hotter |
| plating | Steel plate | 6 | steelcast | SteelBar*20 Circuit*20 Lens*4 | 10 | 300 | Steel plate: 2 steel bar + 1 gear |
| refining4 | Refining IV | 6 | refining3 | SteelBar*20 Circuit*20 Lens*4 | 10 | 300 | 0.7 bars per ore at x1 |
| heatcore | Heat cores | 7 | clinkerburn plating | TemperedSteel*10 SteelPlate*6 | 12 | 400 | Heat core: 1 tempered steel + 1 steel plate + 1 lens |
| plated | Bolted plating | 7 | plating | TemperedSteel*10 SteelPlate*6 | 12 | 400 | Buildings fed a steel plate take a quarter less raid damage |
| warmreach | Steam lines | 7 | clinkerburn | TemperedSteel*10 SteelPlate*6 | 12 | 400 | Warm ground grows 15 m |
| greatforge | Heavy charges | 8 | heatcore chargeforge | HeatCore*3 Lens*6 | 15 | 300 | The forge makes a great charge (worth 2) |
| tolerance4 | Engine tolerance IV | 8 | tolerance3 | HeatCore*3 Lens*6 | 15 | 300 | Red zone up 12 more |

Research time: 8 techs in columns 6–8 ≈ 2,700 s (~45 min on one lab), plus steelcast's 400 s in tier 2.

- **Test:** P3 bot: columns 6–8 all researchable from ~125, with no research gap over 8 min.

## 7. tiers.csv [NUMBER]
| tier | name | target_min | reached_when | change |
|---|---|---|---|---|
| 2 | Steel and the east | 105 | sides:2 | notes only: "steel = hot-cast (steelcast)" |
| 3 | **Clinker and the north** (today "The new resource") | **210 → 125** | sides:3 | target matches the decided content (the director saw ~125 on the card) |
| 4 | The logistics leap | 330 | sides:4 | unchanged. Tier 3's pry bar waits until 330 (`tier_pry_min`) |

## 8. Names: DECIDED (director, of-sys-tier3-names, 2026-12-03: all of GM's names)
- **Techs:** in the techs.csv table (§6). The existing series are kept: Refining IV, Engine tolerance IV.
- **Parts:**
  - FiredSteel is renamed **tempered steel** (`TemperedSteel`; temper is a smith's word and matches the Master's temper-band mark);
  - **heat core** stays.
- **Tier 3:** **Clinker and the north**. Side 3 in play order is the north face, and the name mirrors "Steel and the east".
- **Checks (GM):**
  - "Heavy charges" is a different effect from "Charge forge" (col 5).
  - "Steam lines" is not "Water jackets" (the heat-tree rename).
  - Don't use crown, plug, cam, slag, or anything that sounds like luck.

## Bot plan (PC1, home): P3 re-run
180 min, seeds 0–3: today vs this spec. Log:
- tier complete and pry bar minutes;
- nest number, hp and Seizer fight length;
- clinker gathered and burns;
- steel cast, and whether any was cast at H ≥ RedStart − 8;
- research finishes.

**Pass:**
- zero steel cast inside the margin;
- tier 3 at 115–135;
- no research gap over 8 min in 120–170;
- Seizer fight under 180 s up to nest 9;
- < 60 s per raid at `max_alive` outside a nest assault.
