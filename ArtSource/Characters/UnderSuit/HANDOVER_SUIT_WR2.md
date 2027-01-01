# Under-suit + zipper handover (SUIT-WRINKLE-2, 2 Jan 2027)

Files sit on disk only (git holds no fbx/png): `D:/Game Dev/art-out/body-own-1/wr2/handover/`

| File | What |
|---|---|
| `PL_UnderSuit.fbx` | the suit, skinned to the mixamorig armature (41 bones), rest pose, 2555 tris, metres, -Z forward, Y up |
| `tex_256/` | **use this**: `PL_UnderSuit_A` (albedo, sRGB), `_N` (tangent normal, OpenGL = Unity), `_MS` (RGB metal, A smoothness), `_T` (tint mask, linear) |
| `tex_512/` | same maps at 512, spare; adds nothing at game distance |
| `PL_SuitWeave_DN.png` | tiling weave for the URP Lit **detail normal**: UV0, tiling 49.2, strength 0.25 (halved + finer after the WRINKLE-2 gate: at .5 / 24.6 it read as a square grid) |
| `HANDOVER_facts.json` | the numbers above + bones used per vertex count |

What changed from the old suit:
- The folds are now real shapes from a Blender cloth run, baked into `_N` + AO. The old painted channels and bands are gone.
- There is one edge loop each at the inner elbows, knee pits, above the ankle cuffs and the waist, for the biggest bunches (+344 tris).
- The zip now runs all the way up: a mesh tube up the collar front, with the slider and pull tab at the top (+104 tris).
- On the collar's front centre strip (the zip plus about 1.5 cm each side), the Head weight was moved to Spine2. The zip now stays near the midline on a head turn. The balaclava still tucks in with no gap.
- Wear, soot, oil, light frost and salt are in the albedo and smoothness. They also lower the tint mask, so they keep their look in any suit colour.

Tint: albedo x (suit colour x 2) where `_T` is white. This is the same rule as before and one colour per player.

Nothing changed in the body proportions, the collar's height and outline, or the weights outside the collar strip.

Scripts: `tools/art/body_own_1/undersuit/` (wrinkle2_*.py, collar_zip_weights.py, zip_tab_wr1.py, export_suit_wr2.py).

**Status:** HELD until the director's WRINKLE-2 verdict (Lead). Do not import yet.

**Known, later job (not in this handover):** the bent elbow folds into a pinched star point. This is the suit's elbow skinning, not the texture. The Lead logged it as its own job.
