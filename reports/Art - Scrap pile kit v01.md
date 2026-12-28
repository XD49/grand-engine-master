# Art: scrap pile (making spot) as a hand-placed kit, v01 (parts list, not built)
2026-12-09, Art seat (ART-1). Source: concept A, `ArtSource/Buildings/ScrapPile/v01_concept/ScrapPile_v01_A.png` (Art pick, not judged by the director). Footprint is 2.2 x 2.0 m, at most 0.9 m tall.

**Why a kit:** concept A is a few hundred small pieces. One Tripo low-poly mesh would melt it into a grey blob with gear-shaped stains. A kit keeps the read ("make things here", not ore): a few large, clear silhouettes (anvil, vice, gears, plates) over a low mound.

## Parts (8 pieces, all rigid, nothing moves)
| # | Piece | Made with | Size | Tris (aim) | Notes |
|---|---|---|---|---|---|
| 1 | **Anvil** | Tripo (image-to-model from a crop of concept A, smart_low_poly, face_limit ~500) | 0.55 x 0.2 x 0.3 m | 500 | The key read. Placed front-left, on the snow. One piece, so no segmentation |
| 2 | **Stump + vice** | Tripo (crop of concept A, face_limit ~500) | 0.35 dia x 0.55 m | 500 | Second read; wood is the only warm colour on the pile. One piece |
| 3 | **Mound core** | Blender: a low displaced half-dome | 2.0 x 1.8 x 0.5 m | 150 | Base for everything; dark scrap tile with baked shadow. Snow cap on top faces |
| 4 | **Steel plates** (3 shapes, instanced 6-8 times, leaning and stacked) | Blender: flat boxes with cut corners and bolt holes painted in | 0.4-0.8 m | 3 x 12 | Flat and rigid (iron never bends); the "bent" look comes from the angles they lie at. Plate tile with rivet border (as the turret mantlet tile) |
| 5 | **Gears** (2 sizes, 3 instances) | Blender: the `gear()` helper from `tools/art/art_turret_v01b.py` | 0.5 m and 0.3 m dia | 150 + 100 | Gives the pile its silhouette; worn brass on one, steel on the others |
| 6 | **Pipe pieces** (2 lengths, 3 instances) | Blender: 8-sided cylinders, one with a flange | 0.1 dia x 0.4-0.7 m | 2 x 40 | Sticking out of the mound at angles |
| 7 | **Loose bolts + small bits** | Blender: one merged mesh of ~12 tiny boxes and nuts | scattered in a 2.2 m ring | 120 | Ground clutter, one draw call; could become a ground decal instead |
| 8 | **Snow skirt** | Blender: a flat ring with a soft edge | 2.4 m dia | 40 | Sits the pile into the ground; frost tile |

**Total about 1,800 tris** (instances counted once per placement: about 2,200 as placed). One 256 atlas: the two Tripo textures, plus the scrap, plate, brass and frost tiles. Texel density is about 100 px/m with fix 2 of `Art - Tripo to PS2 look v01.md`.

## Pivots and names (for the Coder)
- Root `Scrap` at the footprint centre on the ground. Everything is static, so no extra pivots.
- One empty, `SCR_Make`, on top of the anvil: where a "make here" prompt or an icon would sit.
- No wreck: a scrap pile can't be wrecked.

## Cost and time
- Tripo: 2 x 45 = **90 credits**. No segmentation and no new concepts: the crops come from concept A.
- About **4 h**:
  - crops + 2 Tripo runs: 0.5 h
  - Blender pieces: 1.5 h
  - placing / composition to match concept A: 1 h
  - atlas, bake, export, sheet: 1 h
- Can start only after the director has seen the batch 1 sheet and kept A (Lead's hold).

## Reuse
The plates, gears, pipes and bolts are a general **scrap kit**. The same pieces can dress wrecks, the edges of ruins, the "scrap" ore node and the expedition field, at no extra cost.
