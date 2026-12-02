# West face "The Drive End": salvage numbers check (Systems, explore)
office-Systems, 2026-12-03. **The west face is DECIDED A, the Drive End (director, 12-03). The salvage numbers here are still PROPOSED until the build checks them.** This checks GM's option A (`wt-gm/reports/explore/GM - West face (side 2).md`) against the tier 4 plan (`Systems - Tier 4 content plan.md`, Line Shafts).

**Verdict: it works.** The buried bronze bearing blocks can be salvage that pays for **about half** of tier 4's shaft bearings, with **no new resource and no new item type**. Prying a block gives a ready Shaft bearing.

---

## 1. What tier 4 needs (from the tier 4 plan)
- One **Shaft bearing** every `bearing_every` 6 tiles along a shaft. Recipe: 1 drive chain + 1 circuit + 1 tempered steel. A drive chain is 2 steel plate + 1 gear, so each bearing costs 4 steel bar + 1 gear + 1 circuit + 1 tempered steel in all.
- Shafts run from each open face, up to `shaft_len_max` 30 tiles, or 45 after **longshafts**.
- Bearings needed:
  - 4 faces × 5 = **20** at 30 tiles;
  - 4 × 7–8 = **~30** at 45 tiles;
  - plus replacements, because raiders target bearings: ~1 per raid near a shaft (bot P4 measures this).

## 2. The blocks: where they lie and how many
| Face | Old shaft line | Blocks | Why |
|---|---|---|---|
| **West (the Drive End)** | the deepest, still whole | **7** (`block_count_west`), every 6 tiles out to 42 | The crank came out here (GM lore) |
| South, east, north | shallow, broken | **3** each (`block_count_other`), the first 18 tiles only | Partly lost in the Burnout |
| **Total** | | **16** | about half of the ~30 bearings needed |

- **Where:** each block lies on the straight line out from its face's socket, **exactly where that face's shaft will run**. The player lays the shaft along the old trench and finds bearings already in place.
- **When:** all 16 blocks wake when side 4 opens. The cycle closes, and the old lines show through the frost (GM's shared lore: all four fire in order). Before tier 4 they can't be seen, so they don't clutter hours 1–3.
- **The look** (GM): a stone trench running out from each face, with dark bronze blocks half under frost. The west trench is long and whole; the others are short and broken.

## 3. The pry action
- **Hold E at a block** for `block_pry_s` 4 s. This reuses the pry-bar hold from the breach (`Engineer.cs:270`), with no pry bar charge used.
- **Result:** 1 Shaft bearing in hand (the existing tier 4 item). Placed on its own shaft tile, it counts as a bearing at once, with no carrying ("restore, not build").
- **Cost and risk:**
  - Prying makes Noise, `block_pry_noise` 5 (a ship is 7), so a run of prying calls a raid sooner.
  - Blocks outside the warm ground: the pry takes ×1.5 longer (frost), and heat strays come as usual.
- **Needs:** `lineshafts` researched (column 9). Before that, blocks show but can't be pried, with the hint "needs Line shafts".
- Each block gives 1 bearing, once.

## 4. Does it fit the tier 4 costs?
| | Without salvage | With 16 blocks |
|---|---|---|
| Bearings made in the assembler | ~30 | ~14 |
| Steel bar for bearings (4 each) | ~120 | ~56 |
| Tempered steel for bearings | ~30 | ~14 |
| The first shaft (west, 7 bearings) | costs 7 bearings | **free** |

- **Drive chains are still needed:** research columns 10–11 cost 30, and driven belts need 1 per 4 tiles. So salvage speeds the start but doesn't empty the recipe.
- It also helps the pacing: the first west shaft runs ~5 min after column 9, with no wait on tempered steel. Tier 4's first beat lands sooner, without changing research.
- **Risk:** before longshafts (30 tiles), only 5 of the west's 7 blocks are in reach. 5 + 9 = 14 of the 20 bearings needed, about 70%, which is a bit high. After longshafts, 16 of ~30, about 53%. That's fine, because the high share comes early, when the first shafts should be quick. If the bot shows the recipe barely used before longshafts, set `block_count_other` to 2. The target is 40–60% over all of tier 4.

## 5. Knobs (all new, PROPOSED)
`block_count_west` 7 · `block_count_other` 3 · `block_spacing_tiles` 6 · `block_pry_s` 4 · `block_pry_frost_mult` 1.5 · `block_pry_noise` 5 · `blocks_wake_on_tier` 4

**Build size:** small. It needs a block object (the bearing-block mesh in dark bronze), a hold-E action, a give-item step, and a trench decal. Art: a recolour plus a ground decal.

**Bot check (P4):** the share of bearings from salvage is 40–60%; the first west shaft runs ≤ 8 min after `lineshafts`; prying adds no more than 1 raid per 10 min.

---

## 6. How B (coolant) would work as tier 5
GM's B, "The Coolant Side", adds a new resource. It doesn't fit tier 4 (no new resource), but it's a good **tier 5**. This matters if the pacing card picks "fast" or "a bit slower" (both need more tiers).
- **Where:** the last coolant springs past the Gasket (the existing Coolant spring point of interest), out past the west wall. Pale pools in the ice.
- **How you get it:** a **spring pump** (build menu: 2 steel plate + 1 drive chain + 1 circuit) on a spring fills **coolant casks** onto a belt. They're carried items, so no pipes are needed.
- **What it does** (the other half of Clinker):
  - **Quench:** feed coolant after a ship and H drops fast. The engine can go straight to a cool re-ignite without the carry-over start near the red. This is the safe way to run Clinker hot burns back to back.
  - **Cooled bearings (GM name):** shaft speed can go past ×2 to ×2.5 without wearing bearings.
  - **Quenched steel** (tier 5 material): **steel bar** + coolant in the assembler (GM agreed 12-03; was tempered steel). It feeds tier 5's top parts.
- **The tension:** springs are out past the edge, in the cold. Pumps are raid targets, and the pools freeze over while the engine is cold (A1), so the pumps stop.
- **Naming guard:** keep it clear of **Water jackets**, the heat upgrade tree's rename. "Coolant jackets" may be too close; GM to name.
- **Size:** it needs a new resource, a pump building, 2–3 parts, research columns 12–14, pool art, and a director yes. Do it only after the pacing card is decided.

### Tier 5 names (GM, PROPOSED, 12-03) — held until the pacing card is decided
- **Spring pump** (building) · **Coolant cask** (item) · **Quench** (tech: fast H drop after a ship) · **Cooled bearings** (in place of "coolant jackets": the old bronze blocks have coolant channels; clear of Water jackets) · **Quenched steel** (material).
- Lore line: "The god's coolant came back through the west; the springs past the wall still move."
- GM's flag: tempered → quenched is backwards from real metalwork (quench, then temper). **Fix, agreed by GM (12-03):** quenched steel is made from **steel bar** + coolant, not tempered steel. The order reads right, and tempered steel stays tier 3's material. Use this when tier 5 comes back.
