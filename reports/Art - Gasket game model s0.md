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
