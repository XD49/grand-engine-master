# Stoker G v15ftex: MOB-LOOK-1b fixes on v15e (saved at heat 0)

Same shape, take, six poses (frames 1, 21, 41, 61, 81, 101), root and pivots as v15etex. Four fixes:

1. The hot ring has a new glow (see Heat).
2. The left hand grips the stick.
3. The white patch on the wrist collar is gone.
4. The fuel and the stick are on the atlas.

- Tris: 9,724 (same as before).
- Materials: 3 instead of 5 (`m15_atlas`, `m14_grille_glow`, `m14_embers`).

## Materials
- `m15_atlas` covers every body part, plus the fuel log and the stick. It uses the UV map `atlas`. Maps are in `../tex_v15f/`:
  - `stoker_v15f_albedoB` (sRGB, the pick; A is lighter, C darker);
  - `stoker_v15f_rough`, `stoker_v15f_metal`, `stoker_v15f_normal` (linear);
  - dead set: `stoker_v15f_albedoDead` + `stoker_v15f_roughDead`.
- `m14_grille_glow` covers the 24 recessed spans of the grille ring. It also uses the `atlas` UV, for the new glow map.
- `m14_embers` keeps its own flat material and has no atlas UVs. It is driven by heat.
- Every map comes at 1024 and 128. The FBX embeds the 1024 set. The game uses 128.
- The stick and the fuel are weathered grey-brown wood on the atlas (fuel charred darker). Roughness about 0.8, metal 0.
- The `c12_fuel_wood` and `m6wood` materials are no longer used.

## Heat (v15f: the ring changed, the rest as v14c)
The file is saved at h = 0.

New map: `stoker_v15f_glow` (sRGB, atlas UV). It is the colour the ring glows at full heat, per texel:
- deep red `(0.40, 0.012, 0.002)` at the outer rim;
- orange `(1.0, 0.20, 0.025)` at the inner edge next to the firebox opening;
- the top is 30% dimmer than the bottom (the bottom sits over the embers);
- each of the 24 spans gets its own random brightness between 0.5 and 1.0;
- fine mottling on top, about ±17%.

Wire it straight into the emission colour. Heat drives only the strength.

| Value | h = 0 | h = 1 | Curve |
|---|---|---|---|
| `m14_grille_glow` emission colour | glow map | glow map | not driven |
| `m14_grille_glow` emission strength | 0 | 2.0 | 2.0 · h^1.6 (v14c was 1.4 with a flat colour) |
| `m14_grille_glow` base colour | (0.030, 0.027, 0.025) | (0.11, 0.035, 0.012) | straight line (as v14c) |
| `m14_grille_glow` roughness | 0.85 | 0.5 | straight line (as v14c) |
| `m14_embers` emission strength | 0 | 6 | 6 · h^1.3 (as v14c) |
| fire light `emberL` energy | 0 | 2.5 | 2.5 · h (as v14c) |

- Cold stays dark: at h = 0 the ring has no emission and the same dark base colour as before.
- Above strength 2 the AgX view whitens the ring back to peach. Unity's tonemapper may differ, so tune the 2.0 there, not the map.

## Grip (left hand, stick)
- The stick's local position in `hand_L` moved, in mm (x, z), y unchanged. Rotation keys are unchanged.

  | Pose | Old | New |
  |---|---|---|
  | frames 1, 21, 41, 81, 101 | (-13.4, 58.3) | (-15.0, 85.8) |
  | frame 61 (feed) | (-13.4, 58.3) | (-25.4, 92.3) |

- The stick location keys are now LINEAR at every pose.
- Finger and thumb hinge angles (local y, degrees):

  | Pose | a1 | a2 | b1 | b2 | thumb1 | thumb2 |
  |---|---|---|---|---|---|---|
  | 1, 21, 41, 81, 101 | -18.5 | -16.5 | -18.5 | -19.5 | -24.5 | 58 |
  | 61 (feed) | -19 | -53.5 | 40.5 | -63 | -5 | 70 |

- No part of the hand cuts into the stick in any pose.
- The fingertips touch the stick: gaps 0 to 0.2 mm, and the fingers reach 19 to 22 mm round it.
- It is a clamp grip:
  - the palm rests on top of the stick;
  - the two fingers close down the front past its centre line;
  - the thumb closes on the back.
- The fingers are too short to go right round a 40 mm stick.
- In the feed pose the stick goes into the firebox, as it did before.

## Wrist collar
- Cause: the collar's 12 side faces were flat-shaded. One facet caught the sun at its mirror angle and showed as one white square.
- Fix: the collar sides are smooth-shaded, with a sharp edge kept at both end caps, on both wrists. The maps are unchanged.

## Numbers
- The atlas is 67% used.
- Mean linear albedo: A 0.125, B 0.093, C 0.074.
- Mask cover:

  | Mask | Cover |
  |---|---|
  | soot | 8% |
  | wear | 13% |
  | oil | 11% |
  | grime | 11% |
  | rust | 2% |
  | ash | 1% |

## Files
- `stoker_G_v15ftex.fbx` (1024 textures embedded).
- `../stoker_G_v15ftex_rig.blend` is the textured rig.
- `../stoker_G_v15f_rig.blend` is the untextured rig with the grip.
- v15e files are kept.
- Tools:
  - `tools/art/stoker_body_v15/grip15.py` (the grip);
  - `tools/art/stoker_look_v15/` (tex15, grade15, wire15tex, look15, export15tex).
- `look15.py` takes env `RING_S`, the ring strength, default 2.0.
