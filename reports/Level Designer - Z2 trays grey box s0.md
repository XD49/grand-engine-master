# Level Designer: Z2 trays stage 0 grey box (FBX for the Coder)

Level Designer, 2026-12-02. Lead rule 17: layout geometry comes from the Level Designer and Art, not from code. This replaces `LayoutMarks.MakeTrays` (the code grey box).

**Files:**
- **FBX:** `GrandEngine/Assets/_Game/Art/Layout/LD_Trays_Z2_s0.fbx` (44 objects).
- **Blend:** `ArtSource/Environment/Trays/LD_Trays_Z2_s0_v01.blend`.
- **Script:** `tools/blender/make_ld_trays_z2_s0.py`. Run it with `blender -b --factory-startup --python tools/blender/make_ld_trays_z2_s0.py`.
- **Renders:** `ArtSource/Environment/Trays/renders/LD_Trays_Z2_{iso,front,eye,plan}_v01.png`.
- **Board picture:** `reports/board/img/Level Designer - Z2 trays grey box s0.png`.

**Sources:**
- `reports/engine-brief/Systems - Engine trays.md`, the LOCKED Z2 section;
- `Resources/Data/trays.csv` (commit 7a86b84);
- the Coder's `MakeTrays` for the tray depth (1.6 m into the face, 0.4 m proud, top at 1 m).

## Format
- **Units:** metres (1 unit = 1 m).
- **Export settings:** FBX_SCALE_ALL, axis_forward −Z, axis_up Y. These are the same as Art's exports; Art's `PH_Gasket_s0_v04.fbx` re-imports in the same frame.
- **Pivot:** the engine centre (0,0,0).
- **One face only, the south face:** the face line is at 23.5 m south of the centre. Tiles are centred on whole metres (`Grid.ToWorld`). Rotate it 90° for east, north and west.
- **Checked:** a re-import gives bounds x ±11.55, 21.9–27.5 m south, height 0–4.9 m. `Lever_pivot` is at (0, 24.4 m south, 3.9 m).
- **Colliders:** separate meshes named `COL_<part>`, simple boxes. Hide their renderers and add MeshColliders.
  - The stairs have one solid block per step, so they're walkable with a step height of 0.2 m or more.
  - The aprons, the low bay, the gutter, the rims and the floor colours have no collider.
- **Waiting on the Coder:** I sent this format to the Coder on 2026-12-02. If they want something else (Z-up, one FBX per face, a ramp collider), I re-export.

## Parts (o = metres out from the face line; x = along the face, east +)
| Object | What | Numbers |
|---|---|---|
| `Basin_inL`, `Basin_inR` (+ COL) | stone intake basin, a sunk tray | inL x −11.5..−9.5, inR x 9.5..11.5; o −1.6..+0.4; top 1.0 m; floor sunk to 0.55 m; walls 0.15 m |
| `BasinFuel_*`, `BasinOre_*` | the two halves' floors (dark = fuel, rust = ore) | fuel = the inner column (±10), ore = the outer one (±11) |
| `BasinDivider_*`, `BasinRim_*` | iron divider at ±10.5; iron rim on the front edge | rim 1.0–1.1 m |
| `Plinth_outL/out/outR` (+ COL), `Plate_*` | brass offering plates on a plinth | outL x −4.5..−2.5, out −1.5..+1.5, outR 2.5..4.5 (2.5 cm gaps); o −1.6..+0.4; top 1.0 m |
| `Gutter` | brass gutter along the face (part of the face) | x −4.5..+4.5, 1.55–1.7 m |
| `Stair_L`, `Stair_R` (+ COL) | walkable flights | start at x ±8.5 (the outer edge of the foot tiles ±7..8) and climb inward along the face; o 0.45..1.65 (1.2 m wide); **20 risers of 0.195 m, treads 0.28 m (35°)**; the top tread ends at x ±3.18 |
| `StairStringer_*` | open stringers under the treads | so belts and inserters fit under the high part |
| `StairRail_*` (+ COL) | outer rail, top half of each flight and the landing | 1.0 m |
| `Landing_L/R` (+ COL) | landing at 3.9 m | x ±3.18..±2.0 |
| `Pulpit` (+ COL), `PulpitRail` (+ COL) | the Pulpit deck | x −2..+2, o −0.6..1.65, top 3.9 m (`pulpit_h`); front rail 1 m |
| `Lever_pivot` | empty: where the lever station goes (it's held) | (0, o 0.9, 3.9) |
| `Apron_L/R` | no-build stair-foot apron, hazard yellow, flat | x ±6.5..±8.5, o 0..3 |
| `LowBay` | ground outline of the low centre bay | x −5.5..+5.5, o 0.4..4 |

**The walk:**
- foot to Pulpit is 5.3 m of flight, 1.2 m of landing and about 2 m to the lever, so about 8.5 m;
- with the climb that's about 3–4 s, inside Systems' "about 4 s".

## Joins
- **With Art's Gasket v04:** the basin columns at ±10 (fuel) and ±11 (ore) line up with Art's belt lanes through the 24 m port. The court is in the same frame (pivot at the centre). Nothing of mine reaches the Gasket: it ends 4 m out, and the Gasket is 25 m out.
- **With the engine face:** the trays sit 1.6 m into the face. The engine model needs a recess about 23 m wide (x ±11.5), 1.6 m deep and about 1.9 m high behind the trays. The grey "GhostEngineStep" in the blend shows the cut. The outline engine in code (a solid bottom step) hides the back of the trays until that recess exists. **Art / the relic face owner: please keep that recess.**

## Points for Systems and the Coder
1. **Under the low end of each flight** (below 2 m, x ±5.6..±8.5, o 0.45..1.65), nothing can be built.
   - The apron covers tiles ±7..8 only, so tile ±6 (rows 0–1) also needs no-build.
   - **Proposal:** `stair_apron_along` 3 (tiles ±6..8). Systems' call.
2. **The flights run in front of the side plates at 2.6–3.3 m.** Inserters and belts to outL and outR still fit under them, and the plates have open sky (the flight is in front of them, not above).
3. **In the low bay**, the flight is above 2.3 m wherever it crosses the bay, so the factory camera still sees the Casting Wheel.
4. **The Pulpit lever station is held:** only the pivot empty is in the file.

## The phase 1 build line (A): no 3D
The line is the power field's outline, and it grows with every stage (`Radius` = base + 8 × stage). It's a live overlay (LineRenderer), not level geometry, so it stays in code as UI. The square ring and the quarter split come from the numbers in `Level Designer - Phase 1 build line symmetric.md` §1.

If the Lead counts it under rule 17, Art can make a ground-decal style for it (a lit line and a dashed line). The positions still come from `Power.Radius`.
