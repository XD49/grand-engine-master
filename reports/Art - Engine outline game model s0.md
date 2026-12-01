# Art - Engine outline game model, stage 0 (v01)

Art Director, 2026-12-02, made on the Lead's go-ahead under rule 17: layout geometry comes from models, not code. This replaces the grey stand-in that the code builds today (`EngineCore.MakeOutline` with `LayoutMarks.Build` steps) at engine_scale 1.5. It is not the relic: the relic is the director's model, and the director decides whether its face gets the recess.

## Files
- **Game model:** `GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v01.fbx`. 492 verts and 860 tris without the collider. 19 nodes.
- **Source:** `ArtSource/Environment/EngineOutline/PH_EngineOutline_s0_v01.blend`, made by `tools/blender/make_engine_outline_s0.py`. The script never overwrites.
- **Renders:** `ArtSource/Environment/EngineOutline/renders/FC_EO_iso_v01.png` (with the Gasket and the LD's trays), `FC_EO_recess_with_trays_v01.png`, `FC_EO_recess_south_empty_v01.png`.

## Sizes (from the code, R 23)
- **Steps:** 4 steps of 2.2 m: 47, 37, 27 and 17 m square, 8.8 m high in all.
- **Intake_0..3:** the coloured strips on the ground at each face, in `Grid.Dirs` order (0 N +Z, 1 E +X, 2 S −Z, 3 W −X). Each is 46 x 0.3 x 0.05 m, centred 23.28 m out. The code recolours these renderers through `e.rims[i]`.
- **Core:** the pit disc, 5.6 m across, at 8.82–8.88 m. The code sets its emissive material.
- **Sockets:** Socket_0..5, r 0.3, on a 3.4 m ring at 9.1 m, at the code's angles (i + 0.5)/6 turn. The code recolours them through `socketVis`.
- **Empties:** FireAt at 10 m and CoreLight at 12 m. Add the Light component in code.

## The tray recess (the LD's Z2 trays, on all 4 faces)
- **Recess:** cut into the bottom step at x −11.5..+11.5, 1.6 m deep (face 23.5 → back wall 21.9 m) and 1.9 m high, with a 0.3 m lintel up to the step top at 2.2 m.
- **Check:** the LD's basins (21.9–23.9 m, top 1.0) and plates sit exactly in it, as the renders show.
- **No Pulpit slot is needed in this outline.** The deck at 3.6–3.9 m is above step 0 (top 2.2 m) and in front of step 1 (face at 18.5 m). The relic will need its own check.

## Format (the same as the Gasket)
- **Units and axes:** 1 unit = 1 m, Y up, forward −Z, up Y, FBX_SCALE_ALL. Tick Bake Axis Conversion on import.
- **Pivot:** the engine centre on the ground, world-aligned (Unity X/Z = world x/y). Place it at the origin with no rotation.
- **Hierarchy:** `EngineOutline` > Step0..3, Intake_0..3, Core, Socket_0..5, FireAt, CoreLight, COL_Engine.
- **COL_Engine:** one hidden mesh, 3 m high like today's BoxCollider, with the recess left open so the trays' own colliders work. Use a MeshCollider (convex off), or split it into boxes.
- **Materials:** M_PH_EngineStep0..3, M_PH_EngineRim, M_PH_EngineCore, M_PH_EngineSocket.

## Open
- **Axis convention:** the Coder hasn't answered (world-aligned vs per-face modules). The LD's tray file is a south-face module that lands at Unity +Z as exported. This outline has the recess on every face, so it fits either choice.

## v02 (2026-12-02): open notch, 2.0 m deep
- **Why:** Systems' tray fix with the LD's v02 trays: basins sunk (rim +0.1 m, floor −0.45 m), plates on 0.5 m plinths, both fully inside the recess so belts and inserters reach them. My read was that this works at pitch 35 if the recess has no lintel and the basin rims and plate fronts get a lit brass lip (that's on the LD's side).
- **Change:** `PH_EngineOutline_s0_v02.fbx`. The recess is x ±11.5, 2.0 m deep (back wall at 21.5 m) and open to the sky (no lintel); COL_Engine matches. 460 verts / 812 tris. Same names and format as v01.
- **Not modelled yet:** the GM's mouth arch on the notch back wall. It needs the GM's shape.
- **v01 is kept** (`-- --ver v01 --depth 1.6 --lintel 1` rebuilds it). The Coder should use v02; v01 can leave Assets when the Lead says.
- **Renders:** `renders/FC_EO_iso_v02.png`, `FC_EO_recess_with_trays_v02.png` (shown with the LD's v01 trays), `FC_EO_recess_south_empty_v02.png`.
