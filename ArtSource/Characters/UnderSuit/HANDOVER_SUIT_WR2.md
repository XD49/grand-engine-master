# Under-suit + zipper handover (SUIT-WRINKLE-2 + ZIP-JOIN-2 + COLLAR-HEIGHT + SHOULDER-CAP, 2 Jan 2027)

Files sit on disk only (git holds no fbx/png): `D:/Game Dev/art-out/body-own-1/wr2/handover_sc/` (SHOULDER-CAP; `wr2/handover/`, `handover_zj/`, `handover_zj2/`, `handover_cb/` and `handover_ch/` are superseded, do not use; the balaclava with the lowered hem stays in `handover_ch/balaclava_hem/`)

| File | What |
|---|---|
| `PL_UnderSuit.fbx` | the suit, skinned to the mixamorig armature (41 bones), rest pose, 2379 tris (1268 verts), metres, -Z forward, Y up |
| `tex_256/` | **use this**: `PL_UnderSuit_A` (albedo, sRGB), `_N` (tangent normal, OpenGL = Unity), `_MS` (RGB metal, A smoothness), `_T` (tint mask, linear) |
| `tex_512/` | same maps at 512, spare; adds nothing at game distance |
| `PL_SuitWeave_DN.png` | tiling weave for the URP Lit **detail normal**: UV0, tiling 49.2, strength 0.25 (halved + finer after the WRINKLE-2 gate: at .5 / 24.6 it read as a square grid) |
| `HANDOVER_facts.json` | the numbers above + bones used per vertex count |

What changed from the old suit:
- The folds are now real shapes from a Blender cloth run, baked into `_N` + AO. The old painted channels and bands are gone.
- There is one edge loop each at the inner elbows, knee pits, above the ankle cuffs and the waist, for the biggest bunches (+344 tris).
- ZIP-JOIN-2 (director: the zip did not connect; he likes the old chest zip's look): the zip is ONE mesh strip from the bottom stop at the crotch end to the slider under the collar top. It follows the cloth with no step at the collar base and has the old chest zip's width (11 mm) and plain dark-metal material the whole way, the same on the collar. There is no painted tape and no checker. The old chest tube and collar tube are gone; the slider and pull tab are kept. The strip has 20 mm sections on the body and 7 mm on the collar, and its weights are blended from the nearest suit face, so it bends smoothly on a head turn. The zip totals 224 tris; the suit is +76 tris over the gated WRINKLE-2.
- COLLAR-HEIGHT (director: "I meant the height ... bring back the width"): COLLAR-BACK is undone, so the collar is as wide as in zj2. The back and sides are lowered so the collar shows the same height as at the front: 86-90 mm before, 52-54 mm now; the front stays 52-54 mm. The rolled lip, the zip strip, the weights and the tris are unchanged.
- BALACLAVA HEM (goes with COLLAR-HEIGHT): the balaclava's lower edge at the back and sides now tucks 28 mm under the lower collar lip (51 verts moved, up to 36 mm down). Without it, a gap into the collar shows from behind. File: `handover_ch/balaclava_hem/PL_Balaclava_01.fbx` plus tex. Same 289 verts / 552 tris, UVs and weights as `mask3f/handover/PL_Balaclava_01.fbx`, and it replaces that file only together with this suit.
- SHOULDER-CAP (director: "bone weight painting on the shoulder ... rise some vertices up"): the two dark leather shoulder caps were rigid loose shells (73 verts each) lying over the shoulder joint. When the arm hangs they bridged the bend and stood 8-10 mm off the cloth (the raised oval in game); with the arms raised they sank into it. Re-weighting them to the cloth did not help (measured). The caps' look is now painted into the cloth's own texture under them (albedo, metal/smooth, tint mask, a dark seam round the edge; the fold normals stay) and the shells are deleted (-146 verts, -252 tris). The patch now bends exactly with the cloth. Script `shoulder_cap_bake.py`, checks `shoulder_cap_check.py`, sheet `wr2/SHOULDERCAP_phone.jpg`.
- On the collar's front centre strip (the zip plus about 1.5 cm each side), the Head weight was moved to Spine2. The zip now stays near the midline on a head turn. The balaclava still tucks in with no gap.
- Wear, soot, oil, light frost and salt are in the albedo and smoothness. They also lower the tint mask, so they keep their look in any suit colour.

Tint: albedo x (suit colour x 2) where `_T` is white. This is the same rule as before and one colour per player.

Nothing changed in the body proportions, the collar's height and outline, or the weights outside the collar strip.

Scripts: `tools/art/body_own_1/undersuit/` (wrinkle2_*.py, collar_zip_weights.py, zip_strip_wr4.py, paint_undersuit11.py, export_suit_wr2.py).

**Status:** HELD until the director's WRINKLE-2 verdict (Lead). Do not import yet.

**Known, later job (not in this handover):** the bent elbow folds into a pinched star point. This is the suit's elbow skinning, not the texture. The Lead logged it as its own job.
