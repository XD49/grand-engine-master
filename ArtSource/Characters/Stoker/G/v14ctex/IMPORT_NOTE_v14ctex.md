# Stoker G v14ctex: v14btex with the ring glow driven by heat (saved at heat 0)

The rig, bones, take and shapes are the same as v14 (`../v14/IMPORT_NOTE_v14.md`). Two things changed. The fire tube's back bars are now a closed back wall: a 10-sided plate, sooted inside, with two ribs outside (director: keep the heat in; smoke leaves by the chimney). The chest has 972 tris, 896 before; all joints still have a 0 mm gap (`check_v14b.json`). The materials and UVs are new as below.

## Materials
- `m11c_atlas` is the limbs, unchanged. It uses the v11c maps in `../tex_v11c/`, pick B.
- `m14_atlas` is new. It covers `torso`, `chest` and `grille_door`, on UV map `atlas`, with its own maps in `../tex_v14b/`:
  - `stoker_v14b_albedoB` (sRGB);
  - `stoker_v14b_rough`, `stoker_v14b_metal` and `stoker_v14b_normal` (linear);
  - each comes at 1024 and at 128. The game uses 128, like the limbs.
- The dead set is `stoker_v14b_albedoDead` + `stoker_v14b_roughDead`, the same as the v11c dead set.
- `m14_grille_glow` is the ring segments. It is kept as its own material; drive its emission from heat, as before.
- These are unchanged: `m14_embers` (drive from heat), `c12_fuel_wood`, `m6wood` (stick) and `m11c_atlas_m6visor`.
- The old stand-ins `m14_body`, `m14_iron` and `m12_soot` are gone from the body.

## Numbers
- Texel density at 1024: torso 654, chest 646, grille door 547 texels/m. The v11c limbs are 570-600.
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
- `stoker_G_v14ctex.fbx` has its textures embedded.
- The rig is in `../stoker_G_v14ctex_rig.blend`.
- Tools, in `tools/art/stoker_body_v14/`:
  - `tex14.py` unwraps and bakes the data maps (Cycles, for baking only);
  - `grade14.py` grades the maps;
  - `wire14.py` wires them onto the rig;
  - `export14tex.py` exports.
  - `body14b.py` builds the shape with the closed wall;
  - `export14b.py` exports the untextured rig.
- The chest no longer has `c12_basket_iron` faces, because the back bars are gone. The basket object keeps it.

## Heat (new in v14c)
- Up to v14btex the ring segments had an orange base colour with a fixed 0.45 emission, so by day they looked like painted tiles at every heat.
- Now the ring, the embers and the fire light all follow one heat value, h from 0 to 1. The file is saved at h = 0: cold, dark burnt iron, no glow.

| Value | h = 0 | h = 1 | Curve |
|---|---|---|---|
| `m14_grille_glow` base colour | (0.030, 0.027, 0.025) | (0.11, 0.035, 0.012) | straight line |
| `m14_grille_glow` roughness | 0.85 | 0.5 | straight line |
| `m14_grille_glow` emission colour | (1.0, 0.10, 0.02) | (1.0, 0.27, 0.04) | straight line |
| `m14_grille_glow` emission strength | 0 | 1.4 | 1.4 · h^1.6 |
| `m14_embers` emission strength | 0 | 6 | 6 · h^1.3 |
| fire light `emberL` energy | 0 | 2.5 | 2.5 · h |

- Blender's energy unit is not Unity's, so match the light by eye.
- The formula is in the header of `tools/art/stoker_body_v14/heat14.py`.
