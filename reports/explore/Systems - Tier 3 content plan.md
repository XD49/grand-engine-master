# Tier 3 content plan (Systems, explore)
office-Systems, 2026-12-03. **DECIDED: the director picked CLINKER on of-sys-tier3-resource (2026-12-03 20:17).** v2, with GM's lore folded in. Numbers and names stay PROPOSED until the build checks them. **Names DECIDED (director, of-sys-tier3-names, 12-03):** fired steel is now *tempered steel*; tier 3 is *Clinker and the north*; tech names are in the Coder spec §6. Coder spec: `Systems - Tier 3 and Grow Coder spec.md`. This answers R2 from the third-hour pacing sheet. After ~120 min research is used up, tier 3 "The new resource" is empty, and tier 2's "steel" has nothing behind it.

**Aims:**
- Keep it small: 1 new resource, 1 tier 3 material, 2 steel parts, 1 top part.
- Reuse the meshes we have (coal, ore rock, bar, gear, lens, crater, wreck) with new colours.
- Engine words only.

**Names:** Clinker (DECIDED); Liner iron and Seizer bearings were the options not picked. Don't use these as names: crown, plug, cam (locked rename keys), slag (the wrecked colour), or anything that sounds like luck.

---

## 1. What's behind "steel" (tier 2)
**Hot-cast steel.** GM agrees. Steel is the Master's own material: the Ancients worked stone, iron and bronze, and the god's heat lets the Master cast steel. Tier 2 "Steel" means the Master turns their iron into his steel.
- **Rule:** iron ore smelted while the engine runs hot comes out as **steel bars** instead of iron bars, at `steel_share` 0.5. "Hot" means H is at least `steel_hot_h` 60 on the carry-over curve.
- **The steel window stays below the red zone** (GM's caution). Steel is cast only while H is under `RedStart − steel_red_margin` 8 (`EngineCore.cs:41`). So steel never rewards pushing into meltdown risk, and there's never a "gamble for steel" (the sin is not stopping, ch10 §9). The window grows as the tolerance techs move the red zone up.
- **Why it's good:** it gives a reason to keep the god hot in hour 2 and later, after the heat upgrades are bought. No new building is needed.
- **Unlocked by:** one new tech, **steelcast**, added to column 3 (tier 2): 400 s, Circuit 20 + Gear 30, 6 embers.
- **Art:** the iron bar mesh, darker, with a blue-grey sheen.

## 2. The new resource: three options (card of-sys-tier3-resource) — DECIDED: A, Clinker
| | **A. Clinker** ★ (fuel) | B. Liner iron (ore) | C. Seizer bearings (salvage) |
|---|---|---|---|
| Lore (GM) | The Siphons' stolen fires burned in the nest for generations, and the ground fused into hot clinker | The walls of God Engine cylinders that burst in the Great Burnout, sunk deep. The god re-lines its own bores | The Seizer is a dead Ancient engine block, and its bearings are Ancient work. The god takes back what was its own |
| Where | Every cleared nest's crater holds ~120 clinker (`crater_clinker_amount`). This is what **Locked sys-nest (12-01)** already promises: "a new fuel beyond coal" | Rich veins behind side 3, mined with the big drill only | Salvaged from each Seizer wreck (on top of 20 gears + 4 circuits) |
| What it does | Burned in the chamber like coal. A clinker burn ships hotter (`clinker_heat_bonus` +15 H): more bars, more steel, **and more Noise** (`clinker_noise_mult` 1.5), so raids grow too | Smelted **only while hot** into liner bars | Used as they are |
| Tier 3 material | **Fired steel**: steel bars cast in a clinker burn | **Liner bar** | **Bearing** |
| How you get more | Clear more nests. The nest loop (R3) is the supply | Build out side 3 | Kill more Seizers |
| Risk | A slow fighter gets less. Hotter burns are nearer the red, but the steel window guard (§1) still holds | Plain, with less tie to the fighting | ~1 Seizer per 18 min. Too scarce for a whole tier |
| Art reuse | Crater + the coal lump, recoloured with a glowing crust | Ore rock, recoloured | Wreck + a small round part |

**Systems' pick: A (GM's pick too).** It fulfils a Locked promise that isn't built yet, ties the third hour to the nest loop, and keeps heat as the main dial. B is the safe fallback. C could be a small bonus on top of A, but it can't carry a tier.

## 3. Recipes ("M" = the tier 3 material of the picked option)
| # | Part | Made in | Inputs | Time | Notes |
|---|---|---|---|---|---|
| 1 | **Steel bar** | engine (hot-cast) | iron ore while hot, under the red | as smelting | §1 |
| 2 | **Steel plate** | assembler | 2 steel bar + 1 gear | 8 s | Mends ×4 (gear 0.5, circuit 2, lens 6) |
| 3 | **M** | A: engine, steel cast in a clinker burn. B: engine, liner ore while hot. C: salvage | — | as smelting | The tier 3 bar or part |
| 4 | **Heat core** | assembler | 1 M + 1 steel plate + 1 lens | 20 s | The tier 3 top part |
| 5 | **Great charge** | forge (built) | 1 heat core + 2 cut aurite | slow | One Power Stroke charge worth 2. Gives the forge a late use |

New item types:
- A: Clinker, SteelBar, SteelPlate, FiredSteel, HeatCore.
- B and C: the same, with that option's resource and M.

Recipes take 3–4 items (v6.4 rule).

## 4. Research columns 6–8 (tier 3)
Tier 3 opens when side 3 opens (with the R1 fix, by the tier 2 pry bar). **Tier 3 complete = columns 6–8 researched**, which earns the side 4 pry bar.

| Col | Time | Cost | Techs |
|---|---|---|---|
| 6 | 300 s | Steel bar 20 + Circuit 20 + Lens 4, 10 embers | **A: clinkerburn** (the chamber takes clinker) / B: linermining / C: bearingsalvage; **plating** (steel plate); **refining4** (0.7 bars per ore) |
| 7 | 400 s | M 10 + Steel plate 6, 12 embers | **heatcore** (recipe); **plated** (buildings take −25% raid damage once fed 1 steel plate); **warmreach** (warm ground +15 m, one time) |
| 8 | 300 s | Heat core 3 + Lens 6, 15 embers | **greatforge** (great charge); **tolerance4** (red zone up 12 more, which also widens the steel window) |

That's 8 techs, ~2,700 s (~45 min) on one lab. Research runs again from ~125 to ~170, with a new thing every ~5 min, which fixes the D2 dead spot.

## 5. How it fills the third hour (with R1 + nest pick Grow + A)
| Min | Beat |
|---|---|
| ~120 | Tier 2 complete, pry bar earned (`tier2_pry_min` 0 once this content exists) |
| ~125 | Side 3 breach, **tier 3**, column 6 |
| ~125–143 | Nest 6 cleared: the first clinker. The first hot clinker burn |
| ~140–170 | Columns 7–8: plating, heat core, great charge |
| ~170+ | Tier 3 complete, the pry bar for side 4 (tier 4 is a later plan) |

**Pacing note:** tier 3 lands at ~125, not the tiers.csv target of 210 (from the 8–12 h plan). If the director wants it later, raise the column 3–5 costs, or keep `tier2_pry_min`. Don't add filler.

## 6. Knobs (all new)
`steel_hot_h` 60 · `steel_red_margin` 8 · `steel_share` 0–1, 0.5 · `crater_clinker_amount` 120 · `clinker_heat_bonus` 15 · `clinker_noise_mult` 1.5 · `plated_dmg_mult` 0.75 · `warmreach_m` 15 · `great_charge_value` 2

## 7. Needs (through the Office Lead)
- **GM:** done for the resource and steel. Still open: tech names, and keeping the lore craters apart from the Warm Crater (ch2 GAP 6) if B is picked.
- **Art** (after the pick): recolours of 5 items (clinker = coal lump with a glowing crust), plus a clinker glow in cleared craters. No new models except a small flat plate.
- **Coder** (after the pick): 5 item types, 3 recipes, the hot and steel-window rules in the smelt, clinker as a chamber fuel, 9 techs (steelcast + 8), the crater supply, and a tier 3 complete check like Tier1Done.
- **Bot:** a P3 re-run with this content: research gaps ≤ 8 min, clinker per hour, steel cast never in the red, tier 3 minute.
