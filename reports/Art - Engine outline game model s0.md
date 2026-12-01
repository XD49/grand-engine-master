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

## v03 (2026-12-02): the GM intake arches
- **Spec:** the GM's brief (`reports/engine-brief/GM - Trays, forecourt and smoke fronts v0.md`, section 4) inside Systems' limits: one arch per basin at x ±10.5, cut into the recess back wall only, visual only.
- **File:** `PH_EngineOutline_s0_v03.fbx`, 4,052 verts / 6,764 tris, 35 nodes. The recess is the same as v02 (x ±11.5, 2.0 m, open notch). COL_Engine is unchanged: the arches have no collider.
- **Shape:** the opening is 1.6 × 1.8 m with a round head (r 0.8) and a 0.15 m sill. It runs 0.6 m straight in, then the floor slopes down into a chute 2.0 m deep. The tunnel faces are M_PH_IntakeDark #4A4542, which is dark but not near-black.
- **Arch_<face>_<end> (8, one mesh each):**
  - a 0.2 m carved band (2.0 m outer), 0.04 m proud of the wall, in M_PH_IntakeBand
  - 16 tick notches (4 up each side, 8 round the head)
  - the brass keystone (M_PH_Brass) with the open-valve mark: a dot over an open notch
- **Valve_<face>_<end> (8, own node):** a lifted poppet head (0.8 m disc), fillet and stem in the top of the opening, in M_PH_IntakeValve. It is its own node so the code can hide it or drop it shut later.
- **Not modelled:** the ruin state (frost, rubble on the sill, valve missing) and the restored state (clean, heat shimmer). Those are stage 1 work or code toggles.
- **Hierarchy added:** `Arch_{S_W,S_E,E_S,E_N,N_E,N_W,W_N,W_S}` and `Valve_*` under EngineOutline. Step0 is now a single mesh: one box minus the recesses and tunnels, with an EXACT boolean.
- **v02 is kept** (`-- --ver v02 --arches 0`).
- **Renders:**
  - `renders/FC_EO_iso_v03.png`
  - `FC_EO_arch_close_v03.png` (eye level)
  - `FC_EO_recess_game_v03.png` (game camera on the south recess)
- **Check against trays v02 (2026-12-02):** fits (recess, pits, sill above the basin rim, stairs and pulpit clear). The LD's mouth panels doubled my arches; the proposal is that this file owns them. Renders: `renders/FC_EO_trays_v02_{arch_close,game}_v03.png`.

## v04 (2026-12-02): the GM's fixes, plus colours in the FBX
- **File:** `PH_EngineOutline_s0_v04.fbx`, 4,068 verts / 6,796 tris, 35 nodes. v03 is kept.
- **Chute:** a 0.5 m lip at the 0.6 m mark, then the floor slopes down to −0.9 m, out of sight. **Step0 now runs from −1.0 m**; the game ground hides everything below 0.
- **Deep faces:** everything past the lip is M_PH_IntakeDeep #34302D.
- **Valve:** a 0.56 m disc centred at 1.68 m (crown 1.95), so the dark opening shows below it.
- **Bug fixed:** the FBX carries the node Base Color, not the viewport colour. Every earlier export (outline v01–v03, Gasket v04/v05) came into Unity as 0.8 grey. Both scripts now copy the colour before export. The Gasket gets it with v06.
- **Render:** `renders/FC_EO_trays_v02_arch_close_v04.png`. The mouth now reads as a dark hole.

## v05 (2026-12-02): the Casting Wheel slot and the flywheel bay (Systems parts list A7/A8, final)
- **File:** `PH_EngineOutline_s0_v05.fbx`, 4,204 verts / 7,068 tris, 35 nodes. Same names as v04. v04 is kept, but use v05.
- **Slot (per face, cut in Step0 + Step1):** the notch's open top runs back over the Casting Wheel and the bevel shaft. It is x ±1.2, from the recess back wall (o −2) to o −7.1, from y 1.0 up to the sky.
- **Flywheel bay:** x ±3.5, o −7.0..−8.0 (r 16.5..15.5), from y 1.0 up through step 1. The slot and bay together read as a T from above. The flywheel, Casting Wheel and bevel shaft are not in this file; the LD's grey box has them.
- **Colours:** the FBX Base Color is now the sRGB hex value, matching the LD's files (Unity reads FBX colours as sRGB). The v04 colours were linear and came in too dark ("near-black stone", the GM's note). The stone now reads mid-tone and the mouths are the darkest thing on the face.
- **COL_Engine is unchanged** (solid to 3 m). The slots sit behind the trays, where the player can't walk.
- **Checked with the LD's trays v03** (world-aligned, Face_S). The trays sit in the south recess; their mouth panels are gone and the arches are only in this file.
- **Renders:** `renders/FC_EO_slots_trays_v05.png`, `FC_EO_slots_v05.png`, `FC_EO_trays_v03_game_v05.png`.

## v06 (2026-12-02): COL_Engine cut round the slots (LD grey box clash)
- **File:** `GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v06.fbx`. The visible meshes are the same as v05 (4,204 verts / 7,068 tris, 35 nodes).
- **What changed:** `COL_Engine`'s core box now gets the same cut as the steps: the Casting Wheel slot (x ±1.2, o −2..−7.1) and the flywheel bay (x ±3.5, o −7..−8), from y 1.0 up, on all 4 faces. The side boxes are unchanged. The collider is 176 verts / 300 tris.
- **Check:** I re-imported it and ran the LD's own triangle test. Both reserves are clear on all 4 faces. Control boxes on the collider top and on the slot floor (y < 1.0) still hit, so it stays solid there.
- **Not changed:** the intake recess (x ±11.5). Its ±12.5 widening was dropped, because the tray redo may remove the recess.
- **Rebuild v05:** `-- --ver v05`.

## v07 (2026-12-02): the intake mouths are also cut out of COL_Engine (Lead)
- **File:** `GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v07.fbx`. Same as v06, plus one box per mouth cut out of `COL_Engine`: x 10.5 ± 0.8 (both sides of each face), from the sill 0.15 to the crown 1.95, and 2 m deep from the recess back wall. The collider is now 248 verts / 444 tris. The visible meshes are unchanged.
- **Check:** with the LD's triangle test, all 8 mouths now have side walls in the collider (v06 had none), and the slots stay clear. The recess is still not widened.
- **Rebuild v06:** `-- --ver v06`.

## v08 (2026-12-02): intake A, the trays stick out (sys-trays-out A, locked)
- **File:** `GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v08.fbx`, 8,008 verts / 13,332 tris, 59 nodes. v07 is kept.
- **The intake recess is gone.** The recess shrinks to the plate bay: x ±5, 2 m deep (o −2..0), open top. The Casting Wheel slot and the flywheel bay are unchanged. Behind the trays (x ±10..15), the face is solid at 23.5.
- **The "Lips" mouths (GM §5):**
  - One arch per basin, cut into the outer face, centred x ±11.5 (fuel) and ±13.5 (ore).
  - Each is 1.4 m wide, with the sill at 0.1 (the brass lip) and the crown at 1.3. The carved band is 0.2 m with 16 ticks and the open-valve keystone. The bands of the two arches meet at x ±12.5.
  - 0.6 m straight in, then the chute drops out of sight, as in v04.
  - The poppet valve sits in the head (0.44 m disc at 1.0 m), still its own node.
  - Names: `Arch_<Face>_<Side>_Fuel|Ore`, `Valve_<Face>_<Side>_Fuel|Ore`.
- **Smaller than the v03–v07 arches** (1.6 × 1.8). This lets the hood brow stay at about 1.8 m, as Systems and the GM asked.
- **Hood:** `Hood_<Face>_<Side>`, one brow per side over both mouths. It runs x ±10.3..14.7 and projects 0.3 m from the face, over the back 0.3 m strip only. The slab is 1.55..1.75 with a sloped cap to 1.97 at the wall. Material M_PH_IntakeBand. Look only.
- **COL_Engine:**
  - The side boxes now run from x ±5 (the plate bay), so the face is solid to 3 m behind the trays.
  - The 16 mouths are cut out of it: x ± 0.7, sill to crown, 2 m deep from the outer face.
  - The slot and bay cuts are as in v06.
- **Not in this file:** the trays themselves (the LD's twin pits 2 m out, the apron and the rims). The old `LD_Trays_Z2_s0.fbx` basins sat inside the recess and no longer fit.
- **Renders:**
  - `renders/FC_EO_iso_v08.png` (all 4 faces);
  - `renders/FC_EO_lips_a_v08.png` (one Lips pair with its hood).
- **Rebuild v07:** `-- --ver v07`.

## v09 (2026-12-02): hood under 1.8 m (LD grey box v05 rule)
- **File:** `PH_EngineOutline_s0_v09.fbx`. Same as v08 (8,008 verts / 13,332 tris, 59 nodes) except the hood brows.
- **Hood:** slab 1.52..1.58, with a sloped cap 1.66 at the front and 1.80 at the wall. It still projects 0.3 m over the tray's back strip, per the GM. Change it with `-- --hoodpj 0` if the LD wants it flush (o ≤ 0).
- **Arches and positions:** as v08. One per basin at ±11.5 / ±13.5 (the LD's alternative and the GM's spec), with the plate bay ±5 kept (Systems: hold it until sys-plates-out).
- **Use v09, not v08.**

## v09 checked (LD, 2026-12-02)
- v09 + trays v04 + Gasket v07: 0 clashes (grey box v05c). The brow stays at o 0..0.3; at 1.52 m and up it clears every inserter volume (top 1.0) and the pit. The Coder can switch to v09.

## v10 (2026-12-02): P2 shelf + stairs in the face + deck D-in
**FBX:** `GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v10.fbx` (8,020 verts / 13,356 tris, 59 nodes). **Blend:** `ArtSource/Environment/EngineOutline/PH_EngineOutline_s0_v10.blend`. **Renders:** `FC_EO_*_v10.png`, including `EO_stairs_a/b`. Built with `-- --ver v10` (now the default). v09 is kept.

Per face, using o = metres into the face from the face line:
- **Plate bay filled.** The face is now flat and solid across x ±5 (the director picked P2, a brass shelf out front, modelled by the LD). The collider front is one box per face.
- **Stair slots.** One slot per side at x ±4.6..8.5, o −1.55..0. Each runs from below the ground up through step 0 (2.2) and is open to the sky. Both Step0 and COL_Engine are cut.
- **COL_Engine roof cut** under the flight, the landing and the deck: x −8.5..8.5, o −2.25..0, from 2.2 to the 3.0 collider top. The step 0 roof itself stays solid. To use the deck depth of −2.0 if Systems changes it, rebuild with `--decko 2.0` as a new version.
- **Unchanged:** the deck (x ±2, top 3.9, bronze grate x ±1.2, posts), the shelf and the stairs are the LD's models. The Casting Wheel slot and flywheel bay, the Lips mouths, the hoods and the mouth collider cuts are as in v09.
- **Check:** a Blender ray point test on all 4 faces (bay solid, slots open, roof cut, solid beside and behind) all passed. The LD's clash run with grey box v06 confirms next.
- **Note:** the Casting Wheel slot still starts at o 2.0 (its old recess back wall), so the 2 m in front of it is solid stone under the deck. If the grate should look down onto the wheel, the slot needs to run out to the face. That is a question for the LD and Systems.

## v12 (2026-12-02): the Casting Wheel notch out to the face
- The LD asked for it, and Systems and the Lead OK'd it. The Casting Wheel slot now runs out to the face under the deck grate, so the grate looks down onto the wheel's gate.
- The notch: per face, x ±1.2, o −2.0..0, from z 1.3 up through the step 0 roof (2.2), open above. It starts at 1.3 to stay clear of the face gutter top (1.2). It meets the old slot at o 2.0.
- The cut is in both the visual Step0 and COL_Engine (where the collider is solid to 3.0, the notch is cut up to 3.2). Everything else is as v11.
- The ray point test passed on all 4 faces: notch points are open, points below 1.3 and beside the notch at x 1.5 are solid, and every v11 point is unchanged.
- File: `GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v12.fbx`. The blend is in `ArtSource/Environment/EngineOutline/`; the renders are `FC_EO_*_v12.png`. v11 is kept.
