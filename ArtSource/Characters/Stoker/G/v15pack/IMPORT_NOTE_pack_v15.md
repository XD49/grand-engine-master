# Heat pack v15 (PACK-V15): the salvaged upper part of the v15g Stoker, worn on the player (saved at heat 0)

The pack is now cut from the locked v15g body, not the old v14b one. The placement is pack v3, unchanged.

## What it is made of
- `chest`: the front of the v15g chest tube, cut free at the waist, the arm sockets and the neck. The robot's own closed back wall (with its 2 ribs) is taken out and refitted onto the cut. One closed shell, 0 open edges.
- `grille_door`: the v15g door as locked (6 spokes on every 2nd of the 12 ring bars, hex mid ring + boss).
- `basket`, `fuel`, `embers`: the fire basket, shortened to half depth to fit the cut (as in v3).
- `pk15_lash`: rope lashings + rag pad (stand-off between the hot wall and the board).
- `pk15_harness`: scrap board on the coat, shoulder straps with anchor plates top and bottom, waist rope.

Cut edges are made by exact boolean with jagged closed cutters, so every cut face is a real closed face. The cut faces and the scrap board are UV'd onto a plain steel plate of the v15g atlas.

## Rig and parenting
- Skeleton: the player's `Armature` (Body_B, 67 bones). Body_B itself is not in the FBX.
- Rigid on the **Chest** bone (never UpperChest): `chest` (+ children `grille_door`, `basket` -> `fuel`, `embers`) and `pk15_lash`.
- Skinned with the coat's own weights (14 groups): `pk15_harness`.
- The swing is not tuned; it waits for the new run animation.

## Materials (6)
| Material | Where | Note |
|---|---|---|
| `m15_atlas` | salvage, cut faces, board, anchor plates | the v15g atlas maps (`../tex_v15g/`, albedoB pick) |
| `m14_grille_glow` | the 24 glow spans of the ring | glow map `stoker_v15g_glow` into emission colour |
| `m14_embers` | embers | flat |
| `pk_strap`, `pk_rope`, `pk_rag` | straps, rope, rag | flat colours (0.10,0.095,0.09) / (0.16,0.13,0.09) / (0.13,0.115,0.095) |

Use the same Unity materials as the mob for `m15_atlas`, `m14_grille_glow` and `m14_embers`. Textures are not embedded in this FBX (they are in `../v15gtex/stoker_G_v15gtex.fbx`).

## Heat: one value drives the mob and the pack
Same formula as `../v15gtex/IMPORT_NOTE_v15gtex.md` (v15f method):

| Value | h = 0 | h = 1 | Curve |
|---|---|---|---|
| `m14_grille_glow` emission strength | 0 | 2.0 | 2.0 · h^1.6 (colour = glow map) |
| `m14_grille_glow` base colour | (0.030, 0.027, 0.025) | (0.11, 0.035, 0.012) | straight line |
| `m14_grille_glow` roughness | 0.85 | 0.5 | straight line |
| `m14_embers` emission strength | 0 | 6 | 6 · h^1.3 |
| fire light energy | 0 | 2.5 | 2.5 · h |

- The fire light is not in the FBX. Add a point light as a child of `basket`, at the basket centre.
- If the pack and the mob share one material instance, one heat value drives both. If the pack needs its own heat (the player's fire), give it its own instance with the same formula.

## Numbers (rest pose)
- Tris: 5,472 in all. chest 1,876, grille_door 1,412, basket 576, embers 84, fuel 24, pk15_lash 372, pk15_harness 1,128.
- Salvage tris 3,972 (v3: 1,821).
- Size: 32.7 cm wide, 38.5 cm high, 21.1 cm out from the coat (v3: 32.5 / 38.5 / 19.7).
- Top 1.448 m, 7.3 cm above the shoulder joint (1.375 m); bottom 1.063 m.
- Board on the coat: 0 of 148 points with more than 5 mm of air; most sunk 0.3 cm.
- Hood clearance in 9 head poses (cm, + = clear): rest 3.8, look up 3.4, look down 4.2, turn L 2.1, turn R 2.1, up+turn L 1.8, up+turn R 1.7, tilt L 5.4, tilt R 2.2 (v3 lowest was 0.3).
- Game camera (behind, 16:9, 70 degree vertical FOV): the pack's top sits at 47.5% of the frame height, below the centre; it spans 38-45% of the frame width.

## Files
- `stoker_pack_v15.fbx`
- `pack15_HIGH3.blend` (the built scene on Body_B, camera `cam`), `info15_HIGH3.json`, renders `HIGH3_*.jpg`
- Built by `tools/art/stoker_body_v15/pack15.py`, exported by `tools/art/stoker_body_v15/export_pack15.py`.
- v3 (`../v14/pack/`) is kept.
