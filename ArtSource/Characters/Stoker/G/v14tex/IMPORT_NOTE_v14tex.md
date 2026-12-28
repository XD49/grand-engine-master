# Stoker G v14tex: the v14 body with the v11c look on the new parts

The rig, bones, take and shapes are the same as v14 (`../v14/IMPORT_NOTE_v14.md`). Only the materials and UVs changed.

## Materials
- `m11c_atlas` is the limbs, unchanged. It uses the v11c maps in `../tex_v11c/`, pick B.
- `m14_atlas` is new. It covers `torso`, `chest` and `grille_door`, on UV map `atlas`, with its own maps in `../tex_v14/`:
  - `stoker_v14_albedoB` (sRGB);
  - `stoker_v14_rough`, `stoker_v14_metal` and `stoker_v14_normal` (linear);
  - each comes at 1024 and at 128. The game uses 128, like the limbs.
- The dead set is `stoker_v14_albedoDead` + `stoker_v14_roughDead`, the same as the v11c dead set.
- `m14_grille_glow` is the ring segments. It is kept as its own material; drive its emission from heat, as before.
- These are unchanged: `c12_basket_iron` (bars), `m14_embers` (drive from heat), `c12_fuel_wood`, `m6wood` (stick) and `m11c_atlas_m6visor`.
- The old stand-ins `m14_body`, `m14_iron` and `m12_soot` are gone from the body.

## Numbers
- Texel density at 1024: torso 660, chest 653, grille door 552 texels/m. The v11c limbs are 570-600.
- Mean values match v11c:
  - albedo B: 0.33 here, 0.31 on the limbs (sRGB mean);
  - metal: 0.47 here, 0.46 on the limbs;
  - rough: 0.54 here, 0.55 on the limbs.
- Mask cover:
  - soot 14% (just outside the door, up the chest front, the door centre);
  - wear 16% (most on the door rim and spokes);
  - rust 0.9% (seams only);
  - oil 9% (at the shoulder knuckles, waist ball, hip races and door hinge);
  - ash 2% (streaks under the door).
- The back of the chest has seams, weld beads and rivet rows in the normal map.

## Files
- `stoker_G_v14tex.fbx` has its textures embedded.
- The rig is in `../stoker_G_v14tex_rig.blend`.
- Tools, in `tools/art/stoker_body_v14/`:
  - `tex14.py` unwraps and bakes the data maps (Cycles, for baking only);
  - `grade14.py` grades the maps;
  - `wire14.py` wires them onto the rig;
  - `export14tex.py` exports.
