# Head cover handover (MASK-3f, was MASK-3e / MASK-3d): knit balaclava + M goggles

Art, 2 Jan 2027. The shape was locked by the director ("I like M"). MASK-3e changed only the goggles texture set (one-sided lens frost; glass UVs scaled up). MASK-3f changes only the goggles texture again (grainy crust frost instead of spiky fingers, visible breath fog on his right lens). Mesh, ids, weights and tris are the same as MASK-3d. Use the MASK-3f files. Files are on disk only (git holds no fbx or png):
`D:/Game Dev/art-out/body-own-1/mask3f/handover/`. Art does not write into Unity.

## Files
| file | what |
|---|---|
| `PL_Balaclava_01.fbx` | knit balaclava + the mixamorig armature (rest pose), skinned |
| `PL_Goggles_01.fbx` | padded band, two lenses, four studs, back strap + the same armature, skinned |
| `tex/PL_<part>_A/T/R/M/N.png` | colour, tint mask, roughness, metal, tangent normal (OpenGL, Y up, Blender convention) |
| `HANDOVER_facts.json` | ids, tris, verts, bones used, map sizes, tint node names |

Export settings: metres, FBX_SCALE_ALL, -Z forward, Y up, no leaf bones, deform bones only, face smoothing. This is the same rig as PL_UnderSuit. Both parts bind to the character's existing skeleton.

## The two parts (each swappable alone, per player)
| part | gear_id | tris | maps | bones |
|---|---|---|---|---|
| PL_Balaclava_01 | HEAD.BALACLAVA.KNIT_01 | 552 | 256 | Head, HeadTop_End, Neck, Spine2, a few shoulder verts |
| PL_Goggles_01 | EYES.GOGGLES.BAND_01 | 460 | 512 | 100% Head |

The total is 1012 tris. `gear_id` and `per_player` come through as FBX custom properties (user properties in Unity's importer).

## Colour inputs (two, set separately, per player)
Shader rule, the same as the suit: `base = lerp(A, A * Tint * 2, T)`. So Tint (0.5, 0.5, 0.5) keeps the painted colour.
- **Suit tint**: the suit, hands and feet use it, as now.
- **BalaclavaTint**: the balaclava's own input. By default it equals the suit colour (the director's pick). The player can change it apart from the suit.
- Goggles: T is black, so they take no tint. The Mix node in the goggles' material is inert.
- Glass: roughness .12, metal .25 from the maps. The painted sky band is baked into A.

## Cover-worn switch
- While PL_Balaclava_01 is worn, turn the head mesh **PL_UnderHead** renderer off. No skin is drawn under the knit.
- The collar and body stay as they are.
- The knit neck is tucked **inside** the suit collar (join a). Never scale the collar to fit it.
- The goggles can be worn with or without the balaclava. Without it, they were not fitted to the bare head (not asked for yet).

## Checked
- The FBX files were re-imported in Blender: tris, vertex groups, custom properties and UVs came through.
- Collar check on the final mesh: head turned 60 with a nod, from behind, and looking up.

## Not done / watch
- The balaclava has 189 verts weighted partly to HeadTop_End. It follows Head unless that bone is animated on its own.
- The glass reflection is painted. The real reflection depends on the scene's probes.
