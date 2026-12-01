# Art - Gasket game model, stage 0 (v04, port B 24 m)

Art Director, 2026-12-02. Director rule: the Coder makes no layout geometry in code, not even grey boxes. LD and Art model the layout, and the Coder imports it.

## File
- **Game model:** `GrandEngine/Assets/_Game/Art/Layout/PH_Gasket_s0_v04.fbx`. 4,344 verts and 6,708 tris without colliders. 45 nodes.
- **Source:** `ArtSource/Environment/Forecourt/PH_Gasket_s0_export_v04.blend`, made by `tools/blender/make_gasket_export_s0.py`. The script never overwrites.
- **Check renders:** the FBX re-imported into an empty Blender scene. `ArtSource/Environment/Forecourt/renders/FC_fbx_reimport_{plan,overview,port}_v04.png`.

## Numbers (from the LD's yard sheet)
- **The line:** centre line at 48.5 m from the engine centre. 1 m thick (48..49 m), top 0.6 m, on a low footing.
- **The port:** one 24 m port per face, −12..+12 m. Inside it is a flush sill, 0.06 m high, that you can walk over.
- **Wall pieces:** 8 pieces of 33.5 m, ±12..±45.5 along each face.
- **Corners:** the 6 m corners (±45.5..48.5) stay open.
- **Piers:** two per port at ±12..13.6, each 1.6 m square, 2.4–3.4 m tall, on a plinth. The brass stroke dots 1-3-4-2 are on the port face.
- **Belts:** belts stay out of the file (the game builds them). The ±10 fuel and ±11 ore lanes cross the sill with nothing in the way.

## Format (proposed to the Coder 2026-12-02; changed if the Coder answers differently)
- **Units and axes:** 1 unit = 1 m, Y up. Exported like the creatures and buildings (forward −Z, up Y, FBX_SCALE_ALL). On import, tick **Bake Axis Conversion**.
- **Pivot:** the engine centre on the ground (0,0,0). The file is world-aligned to `Grid.ToWorld`, so Unity X = world x and Unity Z = world y. South is −Z and east is +X. Place it at the origin with no rotation.
- **Hierarchy:**
```
Gasket
  Face_S / Face_E / Face_N / Face_W
    Wall_<face>_<end>  x2   (e.g. Wall_S_W, Wall_S_E: whole, broken and stub tiles plus the footing, one mesh)
    Sill_<face>             (walkable, no collider)
    Piers_<face>
    PierDots_<face>         (brass)
    Fallen_<face>           (rubble outside the court; decor, no collider)
    COL_Wall_<face>_<end>   (box 33.5 x 1 x 0.6, hidden in Blender, no material)
    COL_Pier_<face>_<end>   (box 1.9 x 1.9 x 3.4)
```
  Make colliders from `COL_*` (BoxCollider from the bounds, or MeshCollider) and turn their renderers off.
- **Materials:** flat colours: M_PH_GasketStone, M_PH_GasketBroken, M_PH_GasketFooting, M_PH_GasketRubble, M_PH_Sill, M_PH_SillWorn, M_PH_Pier, M_PH_Brass.

## Fixed on the way
- **Foundation tiles sit on the game grid.** Tiles are centred on whole metres, so the block joints are at x.5. Each piece is a half block at the port edge (12..12.5) and then 33 whole tiles (12.5..45.5).
- **The v04 grey box had an overrun.** It laid 34 blocks from the corner end, so each piece ran 0.5 m into the port or the corner. The export fixes this; the v04 card renders still show the old blocks.

## Open: needs the LD (and the Coder)
- **The line sits between two tile rows.** The 1 m wall centred on 48.5 m spans 48..49 m, so it covers half of tile row 48 and half of row 49. A wall built "on the foundation" therefore needs a rule: which row, or should the line move to 48 m or 49 m?
- **The port edge falls mid-tile.** The 24 m port edge at ±12 is the middle of tile 12, so the port's end tiles are half tiles. The sill has half strips there.

## v05 (2026-12-02): director locked the port at 25 m (the LD's grid numbers)
- **File:** `GrandEngine/Assets/_Game/Art/Layout/PH_Gasket_s0_v05.fbx`, 4,168 verts / 6,444 tris. Same format, names, pivot and COL_* boxes as v04. Run: `... make_gasket_export_s0.py -- --ver v05 --port 12.5 --half 49 --pier 13.5`.
- **Wall:** tile row 49 (48.5..49.5, centre 49). This row is the one "build on the foundation" uses; the inner face is 25 m from the 1.5x engine face.
- **Port:** tiles −12..+12 (±12.5, 25 m), all whole sill tiles, so there are no half strips any more.
- **Pieces:** 8 of 33 tiles (±12.5..±45.5). The corners are tiles ±46..49, open. The court is 99 m outside.
- **Piers:** on tiles ±13..14, centred at ±13.5, 1.6 m square on a 1.9 m plinth. The 1-3-4-2 dots are on the port face.
- **Check:** re-imported, and every node is on those numbers (south at Unity Z −49). Renders: `ArtSource/Environment/Forecourt/renders/FC_fbx_reimport_{plan,overview,port}_v05.png`.
- **v04 is kept** (rebuild with `-- --ver v04 --port 12 --half 48.5 --pier 12.8`). The tile-row question in "Open" above is answered by v05.

## v06 (2026-12-02): director READING 1 (the far wall)
- **File:** `GrandEngine/Assets/_Game/Art/Layout/PH_Gasket_s0_v06.fbx`, 7,808 verts / 11,904 tris (colliders not counted), 57 nodes. Same format, pivot and names as v05. v05 is kept.
- **Wall:** tile row 73 (72.5..73.5, centre 73), 49 m out from the 1.5x engine face. Wall-position rule: the wall fills tile row N, spanning N-0.5..N+0.5.
- **Pieces:** 8 pieces of 57 tiles each (±12.5..±69.5). The corner tiles ±70..73 stay open. The court is 147 m outside.
- **Port and piers:** as v05. The port spans tiles −12..+12 (25 m); the piers are centred at ±13.5.
- **New, per face:**
  - `Seal_<face>` is an empty holding `SealRubble_<face>`: tumbled blocks 0.6–1.7 m high filling the port, with spill on both sides.
  - `COL_Seal_<face>` is a box ±12.5 × 1.8 m deep × 1.8 m high.
  - The Coder toggles the whole Seal when a face opens.
- **Colours:** the FBX now carries the sRGB colours. v04 and v05 came in plain 0.8 grey.
- **Check:** re-imported, and every node sits on those numbers (south at Unity Z −73). Renders: `ArtSource/Environment/Forecourt/renders/FC_fbx_reimport_{plan,overview,port}_v06.png`.
- **Rebuild older versions:**
  - v05: `-- --ver v05 --half 49 --seal 0`
  - v04: `-- --ver v04 --port 12 --half 48.5 --pier 12.8 --end 45.5 --seal 0`

## v07 (2026-12-02): wall ends stop at the port edge
- **File:** `GrandEngine/Assets/_Game/Art/Layout/PH_Gasket_s0_v07.fbx`. Same as v06 (7,808 verts / 11,904 tris, 57 nodes) except for one change.
- **The change:** the footing no longer overhangs 5 cm into the port (tile ±12). Every `Wall_<face>_<end>` now ends exactly at ±12.5. The corner-end overhang stays. Colliders and the Seal are unchanged (they were already at ±12.5).
- **Rebuild v06:** `-- --ver v06`.
