# Level Designer: Z2 trays stage 0 grey box (FBX for the Coder)

Level Designer, 2026-12-02. Lead rule 17: layout geometry comes from the Level Designer and Art, not from code. This replaces `LayoutMarks.MakeTrays` (the code grey box).

**v02 (2026-12-02): Systems' mechanic review applied** (`reports/engine-brief/Systems - Z2 trays grey box review.md`). The director asked how inserters reach a high tray: now nothing is high. The basins are pits and the plates are low dishes, all inside a 2 m open recess in the engine's bottom step, so ground belts run straight in and an inserter on the mouth tile (row 0) picks off a plate.

**v03 (2026-12-02):** no geometry change. The mouth arches and valves are gone (Art's `PH_EngineOutline_s0_v03` owns them; Lead OK). The file is turned 180° so it is world-aligned: the south face lands at Unity −Z (Coder's pick).

**Files:**
- **FBX:** `GrandEngine/Assets/_Game/Art/Layout/LD_Trays_Z2_s0.fbx` (same path, 49 objects).
- **Blend:** `ArtSource/Environment/Trays/LD_Trays_Z2_s0_v03.blend` (v01 and v02 kept).
- **Script:** `tools/blender/make_ld_trays_z2_s0.py` (VER v02). Run it with `blender -b --factory-startup --python tools/blender/make_ld_trays_z2_s0.py`.
- **Renders:** `ArtSource/Environment/Trays/renders/LD_Trays_Z2_{iso,front,eye,basin,plan}_v03.png` (the v02 renders show the old arch panels).
- **Board picture:** `reports/board/img/Level Designer - Z2 trays grey box s0 v02.png` (the v01 picture is kept).

**Sources:**
- `reports/engine-brief/Systems - Engine trays.md`, the LOCKED Z2 section, and `Resources/Data/trays.csv` (commit 7a86b84);
- Systems' v02 fix list (above).

## Format
- **Units:** metres (1 unit = 1 m).
- **Export settings:** FBX_SCALE_ALL, axis_forward −Z, axis_up Y. These are the same as Art's exports; Art's `PH_Gasket_s0_v04.fbx` re-imports in the same frame.
- **Pivot:** the engine centre (0,0,0).
- **One face only, the south face, world-aligned:** it lands at **Unity −Z** (the Coder's pick, 2026-12-02). Rotate it by 90° steps about Y for east, north and west.
  - As in Art's Gasket, the 180° turn is applied to the mesh data, so every node has an identity rotation. The export settings stay as above.
  - The face line is 23.5 m from the centre. Tiles are centred on whole metres (`Grid.ToWorld`).
- **Checked (v03):** a Blender re-import puts the meshes 21.5–27.5 m from the centre on the same side as Art's Face_S, at heights −0.55 to 4.9 m. `Lever_pivot` is 24.4 m out at 3.9 m. Basin and plinth colliders end at the face line.
- **Colliders:** separate meshes named `COL_<part>`, simple boxes. Hide their renderers and add MeshColliders.
  - The stairs have one solid block per step, so they're walkable with a step height of 0.2 m or more.
  - The aprons, the low bay, the gutter, the rims and the floor colours have no collider.
- **Root:** an empty `Trays_S` at (0,0,0) parents every part, like Art's `Gasket` root.
- **Ground:** the Coder cuts the game's ground plane at the basin pits in code, so no ground is modelled here.

## Parts (v02; o = metres out from the face line, minus = into the recess; x = along the face, east +)
| Object | What | Numbers |
|---|---|---|
| `Basin_inL`, `Basin_inR` (+ COL) | stone intake basin, a sunk pit | inL x −11.5..−9.5, inR x 9.5..11.5; **o −2.0..0**; **rim +0.10 m, floor −0.45 m**; walls 0.15 m, the front wall's face on the face line. Collider = the pit (floor + walls) |
| `BasinFuel_*`, `BasinOre_*` | the two halves' floors (dark = fuel, rust = ore) | fuel = the inner column (±10), ore = the outer one (±11) |
| `BasinDivider_*` | iron divider at ±10.5 | up to 0.15 m |
| `BasinLip_*` | **lit brass lip** on the front rim | 0.1 m deep, emissive |
| `Plinth_outL/out/outR` (+ COL), `Plate_*` | brass dishes (6 cm walls) on a low plinth | outL x −4.5..−2.5, out −1.5..+1.5, outR 2.5..4.5; **o −2.0..0; top 0.50 m**, dish floor 0.42 m. Collider = a block up to 0.50 |
| `PlateLip_*` | **lit brass lip** on each plate's front edge | 0.1 m deep, emissive |
| `Gutter_L`, `Gutter_R` | brass gutter on the recess back wall | **slopes from 1.2 m at x 0 to 0.6 m at x ±4.5** (the side plates' backs) |
| `Stair_L`, `Stair_R` (+ COL) | walkable flights, **same place** | start at x ±8.5, climb inward; o 0.45..1.65; 20 risers of 0.195 m, **treads 0.25 m (38°)**; the top tread ends at x ±3.75 |
| `StairStringer_*` | thin side boards | **only 0.12 m under each tread top**, so the underside clears 2.2 m at x ±5.5 (rows 0–1 under the flight stay usable from x ±3 to ±5) |
| `StairRail_*` (+ COL) | outer rail, top half of each flight and the landing | 1.0 m |
| `Landing_L/R` (+ COL) | landing at 3.9 m | x ±3.75..±2.0 |
| `Pulpit` (+ COL), `PulpitRail` (+ COL) | the Pulpit deck | x −2..+2, o −0.6..1.65, top 3.9 m; front rail 1 m |
| `Lever_pivot` | empty: where the lever station goes (held) | (0, o 0.9, 3.9) |
| `Apron_L/R` | no-build stair-foot apron, flat | **x ±5.5..±8.5 (tiles ±6..8)**, o 0..3 (rows 0–2); `stair_apron_along` 3 |
| `LowBay` | ground outline of the low centre bay | x −5.5..+5.5, o 0..4 |

**Context only (in the renders, not exported):**
- the ghost engine step with the open-topped 2 m notch (x ±11.5, no lintel);
- ground belts at ±10/±11 running onto the mouth tile, with coal and ore in the west basin;
- an inserter on the mouth tile at x 3, its 0.7 m arm over the east plate, and an out belt on row 1.

**The walk:** foot to Pulpit is about 4.8 m of flight, 1.75 m of landing and about 2 m to the lever. That's about 8.5 m, 3–4 s, inside Systems' "about 4 s".

## Joins
- **With Art's Gasket v04:** the basin columns at ±10 (fuel) and ±11 (ore) line up with Art's belt lanes through the port. Nothing of mine reaches the Gasket: the trays end at the face line, and the aprons and the low bay 4 m out.
- **With the engine face (Art: the outline model):** the bottom step needs an **open-topped notch 23 m wide (x ±11.5) and 2.0 m deep**, with no lintel. The recess floor is the ground (0 m). The mouth arches (tunnel, chute, band, keystone, `Valve_<face>_<end>`) are carved into step 0 by Art's outline v03. Art's arch sill (0.15 m) sits just above my basin rim (0.10 m).
- **Holes in the ground (Coder and Art):** the basin pits go 0.55 m below the ground at x ±9.5..11.5, o −2..0. The game's ground plane and the recess floor need a hole there, or the pit is hidden.

## Points for Systems and the Coder
1. **No-build:** tiles ±6..8, rows 0–2 (`stair_apron_along` 3; Systems said yes).
2. **Under the flights:** rows 0–1 at x ±3..5 keep at least 2.2 m clear (the low end, x ±5.5..8.5, is the apron).
3. **The bot:** its FeedSpots and EngineSpot move to 2.5 m out (Coder, from Systems' list).
4. **Hand feed:** the basins are pits at the player's feet. `mouth_hand_reach_m` 3 still holds; height isn't checked.
5. **The Pulpit lever station is held:** only the pivot empty is in the file.

## The phase 1 build line (A): no 3D
The line is the power field's outline, and it grows with every stage (`Radius` = base + 8 × stage). It's a live overlay (LineRenderer), not level geometry, so it stays in code as UI. The square ring and the quarter split come from the numbers in `Level Designer - Phase 1 build line symmetric.md` §1.

If the Lead counts it under rule 17, Art can make a ground-decal style for it (a lit line and a dashed line). The positions still come from `Power.Radius`.
