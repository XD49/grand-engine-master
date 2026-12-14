# Stoker v12b rig: import note for the Coder (MOB-RIG-3, 2026-12-15)

The file is `ArtSource/Characters/Stoker/G/stoker_G_v12b_rig.blend`, with the FBX `G/v12b/stoker_G_v12b.fbx`. v12 and v11c are kept.

## Changes from v12
- Feed pose (frame 61): the held stick is re-aimed so its far end sits in the open basket. Only the stick's own key changed, so it turns in the grip; the arm pose is the same as before. The stick is held mid-shaft: about 35 cm sticks out behind the gripper.
- `emberL_G` moved from the torso onto `core_drum`, inside the basket. Its power is 2.5 W × heat (Blender driver on the `heat` value in `c12_embers`).
- The grille-ring glow on the drum (`c6seg1.0` 0.12, `c6hot1.0` 0.09) is also × heat.
- Empty or cold basket: hide `core_embers` + `core_fuel` and set heat 0. Then no light and no glow anywhere on the core.

## FBX
- Exported: all meshes, both pivot empties, the ember light; Blender custom properties (joint data, rest_q, notes) as FBX user properties.
- Settings: Unity axes (forward -Z, up Y), scale "all", flat faces, vertex colours linear (`glow` is the ember glow share), textures embedded.
- One baked take, frames 1..81: stand 1, mid_stride 21, crouch_pick 41, feed 61, sit_on_log 81.
- The heat drivers do not travel in FBX. In Unity drive the ember emission, the grille-ring emission and the light intensity from one heat value in code.
- Light units differ between Blender (watts) and Unity: set the Unity light by eye.

It is the v11c textured rig (1024 maps in `tex_v11c/`, albedo B) plus the parts shown on the director's board v02. Rig, part names, axes and joint limits are unchanged; the joint table is in `joints_v12.md` / `joints_v12.json`.

## Triangles
- 7,374 without the held stick, 7,394 with it. The player budget is 7,452.
- v11c was 7,196.
- Taken out: 120 (the solid dome and the single ember shape on the drum's back).
- Added: 182 basket, 24 socket liner, 96 embers, 16 fuel.

## Parts
- `torso`:
  - New: an open soot liner tube inside the chest socket, faces pointing inward.
  - The old glowing firebox face now uses `m12_soot`.
  - The socket is dark; nothing in the body glows any more.
- `core_drum` (the door; hinge pin +Z, 0..150):
  - Grille, fan and the new open cage basket are one mesh, so they swing and lift off as one.
  - The basket is 8 bars, 2 hoops and a sooted back plate.
- `core_embers` (child of `core_drum`, fixed):
  - The coals and the two glowing stick tips.
  - Own material `c12_embers`.
  - Hide it for an empty basket.
- `core_fuel` (child of `core_drum`, fixed):
  - Two sticks lying in the basket.
  - Hide it when no wood is in.
- `stick`: the held stick in `hand_L`, unchanged.

## Pivots
- `pivot_core_hinge`:
  - Child of `torso`, on the door pin, at world (0.124, -0.096, 0.712) in rest.
  - Local Z = pin axis.
  - Same place as `core_drum`'s origin.
- `pivot_core_lift`:
  - Child of `core_drum`, on top of the carry handle, at world (0.0, -0.083, 0.849) in rest.
  - To lift the core off, unparent `core_drum` from `torso` and hold it at this point. Embers and fuel come with it.

## Materials
- `m11c_atlas*`: unchanged v11c atlas (albedo / normal / rough / metal, 1024).
- `c6seg`, `c6hot` (grille ring glow): unchanged.
- `c6blade`, `c6steel`: unchanged.
- `m12_soot`: socket and liner. Base colour 0.016 / 0.014 / 0.013 (linear), roughness 0.97, no metal.
- `c12_basket_iron`: base 0.035 / 0.033 / 0.032, roughness 0.7, metallic 0.6.
- `c12_basket_soot`: base 0.015 / 0.013 / 0.012, roughness 0.95.
- `c12_embers`:
  - Base 0.05 / 0.02 / 0.01, roughness 0.7.
  - Emission colour 1.0 / 0.20 / 0.02 (linear).
  - Emission strength = vertex colour R × heat. Vertex colour R is the glow share per piece: 1.0 hot, 0.45 warm, 0 black char.
  - Heat is 1.0 in the file. Drive it from the core's heat (0 = cold), so dying embers fade piece by piece.
- `c12_fuel_wood`: base 0.16 / 0.10 / 0.06, roughness 0.85.

## Lights
- `emberL_G` (point light, 2.5 W × heat, child of `core_drum`, at the basket centre). It swings and lifts off with the drum.

## Frost rule (dead set, one line)
- frost = clamp((normal.z − 0.25) / 0.55) × clamp((noise(object pos × 28) − 0.30) / 0.20).
- Where frost is present:
  - albedo blends to the rime texture (`Characters/Frost/v01/rime_albedo_256.png`, box-mapped, scale 6);
  - roughness blends to 0.85;
  - metallic is multiplied by (1 − frost).
- Glow is off on the dead set.

## Not in this file
- The sitting log from the board is a world prop, not part of the robot.
