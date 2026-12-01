# Art - Frozen ore patch game model, stage 0 (frost step 5, v09)

Art Director, 2026-12-02. This builds the director-locked frost round 4 pick (O1 Blob) as game files. The Lead OK'd it with the card at the end.

Card: `reports/board/img/Art - Frost crust step 5 ore patches.png` (now shows v09).

**v09 (2026-12-02, director YES on art-frost-s5 with "make coal a bit darker"):** only coal changed. Its bed goes #8A7E70 to #6E6458 and its rim #6A6662 to #585450; the lumps stay #2E2C2E at the 0.26 floor, so it is darker but never near-black and still separates from the court dust #7A756C. Iron and copper are rebuilt with the same look. Use v09; v08 is kept.

## Why 3 files
Frozen ore only appears as the ring-0 starter **pair** copied onto a sealed face (`Layout.FrozenSlots`, `ShapeVeins[0]`). A pair is two 2 x 2 veins 3 m apart, a 5 x 2 tile foot. The types are Iron, Coal and Copper. That gives one prefab per ore type.

## Files
| File | What |
|---|---|
| `GrandEngine/Assets/_Game/Art/Ore/PH_OrePatch_{Iron,Coal,Copper}_s0_v09.fbx` | The game models |
| `GrandEngine/Assets/_Game/Art/Ore/{oredecal,frostdecal}_<Ore>_v09.png` | The decal textures the FBX references (128 px/m, 16 colours, alpha) |
| `tools/blender/make_frostcrust_r5.py` | Generator (imports the r4 module; never overwrites an FBX) |
| `ArtSource/Environment/FrostCrust/PH_FrostCrust_r5_v09.blend` | Source scene |
| `ArtSource/Environment/FrostCrust/renders/crust_r5_*_v09.png` | Frozen and thawed renders per ore, plus a game-distance view |
| `tools/comfy/make_frostcrust_r5_sheet.py` | Builds the card |

**Superseded, not used:** v05, v06, v07 and v08 in the same `Art/Ore/` folder.
- v05 had pale iron nuggets that read as frost and flat coal, and its PNGs were not next to the FBX.
- v06 had the PNGs fixed but the same colours.
- v07 had the colours fixed, but its loose bits went up to 0.18 m past the 1 m pad.
- v08 was the approved look with the lighter coal.
- They can be deleted (with the `.fbm` folders and the `.meta` files Unity made). I left them because I don't delete files outside a clean rebuild.

## Format
- **Frame:** the same as the Gasket and the outline. 1 unit = 1 m, Y up, forward −Z, FBX_SCALE_ALL. The mesh is turned 180°, so it is world-aligned.
- **Pivot:** the centre of the pair's 5 x 2 foot, on the ground. The long axis runs along Unity X; the veins are centred at x ±1.5.
- **Placing it:** put the pivot at the foot centre. Rotate 90° about Y when the pair runs along Z.
- **Hierarchy:**
```
OrePatch_<Ore>
  OreDecal      quad 10 x 6 m at y 0.03, UVs 0..1, M_OreDecal_<Ore> (alpha blended)
  Stones        4 loose ore stones in the spill
  Frost         empty: hide it (or fade it) when the face opens and the ore thaws
    FrostDecal  quad 10 x 6 m at y 0.055, M_FrostDecal_<Ore> (alpha blended)
    Ice         shard clusters + two arcs of frost-crown shards, M_Ice (sRGB #DCEBF7)
```
- **No colliders.** Drills still sit on the 2 x 2 vein squares; this file is decor only.
- **What it replaces:** the code's `Layout.MakePatchLooks` blob and the `Deposit.Freeze` Crust/Ice boxes for these patches.
- **Decal material:** the two decals need a transparent (alpha-blended) material with the PNG on Base Map, sampled with point filtering. Draw OreDecal before FrostDecal; their 0.025 m height gap already sorts them.

## Cost
- **Per patch:** 924 verts / 1,548 tris. OreDecal 4, FrostDecal 4, Stones 32, Ice 884.
- **Density:** the average is √(924 / 125.5 m²) = 2.7. The Ice alone is 884 verts on 4.8 m², about 13.6, over the stage-2 check of ≤ 5.
- **Why it ships anyway:** the ice is the locked look, and four frozen faces cost about 6k tris, tiny against the 300k frame target.
- **If needed:** a thinner ice LOD (fewer shards per cluster) can follow.

## Outline rule (O1, LD's wording)
- The shape is a superellipse round the vein box with 2-3 lobes.
- Every vein stays whole with ≥ 0.25 m margin.
- Spill is at most `patch_pad_m` (1 m), with loose stones in it. Loose bits, nuggets and the scuff halo also stay inside that 1 m (LD final, v08).
- Each patch has its own seed, and the same seed is used frozen and thawed.
