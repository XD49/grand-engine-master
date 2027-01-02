# BAREHANDS-1: bare hands for the player body (HELD until the Lead releases it)

Director, 2 Jan: "Yes start bare hand too. So we need equivalent slot. For hand too."
He starts bare-handed as well as barefoot. Gloves become gear worn in a hand slot.

Files on disk, outside git: `D:/Game Dev/art-out/body-own-1/hands1/handover/`

| file | what |
|---|---|
| `PL_BareHands.fbx` | both bare hands, 1040 tris / 534 verts. A body part like `PL_BareFeet`, with no gear id. 16 groups: ForeArm, Hand, Index2-4, Thumb2-4 per side, on the current mixamorig armature. |
| `PL_Gloves_01.fbx` | the old `PL_UnderHands`, renamed as the first hand-slot item. `gear_id` HANDS.GLOVES.KNIT_01, `slot` HANDS, `per_player` true. Mesh, weights and pixels are unchanged; the material is renamed `PL_UnderHands` -> `PL_Gloves_01`. |
| `PL_UnderSuit.fbx` | `handover_sc` plus a cuff lift: 2 left-cuff verts pushed out over the bare skin, max 4.6 mm. Maps unchanged: use `handover_sc/tex_256` or `tex_512`. |
| `tex/PL_BareHands_A/N/MS/T.png` | 256 px, one set shared by both hands (mirrored UVs). Same conventions as the feet: A sRGB, N OpenGL, MS = RGB metal 0 + A smoothness (.44 like the feet, nails .62), T black (skin is never tinted). |
| `tex/PL_Gloves_01_A/N/MS/T.png` | the old `PL_UnderHands_*` pixels, renamed. |
| `BAREHANDS_facts.json` | counts, bones, names |

In Unity:
- Show `PL_BareHands` when no gloves are worn.
- Hide it when `PL_Gloves_01` is worn: the glove sits only 1.9-2.6 mm over the skin.
- Skin material: the same shader and settings as `PL_BareFeet`.

How it is made (script `tools/art/barehands_1/make_barehands1.py`):
- Geometry: the CC0 MakeHuman hand on our wrist, with its CC0 weights mapped to the same Mixamo bones as the gloves. Collapse-reduced, not fattened, then mirrored for the right hand.
- Forearm: cut 65 mm up, so it runs 24-34 mm inside the sleeve. Inside the sleeve it tapers to 70 % and is tucked under the coarse sleeve. The sleeve ends at -33 mm on the left and -42 mm on the right (the wrinkle sim made them uneven).
- Skin: the same CC0 MakeHuman skin photo as the feet, carried through the fitted surface's own UVs, so the nails come with the photo. Tone is matched to `PL_BareFeet_A` per channel. Cold redness on the knuckles and fingertips, a little grime in the palm creases.

Checks:
- `check_barehands1.py`: skin against sleeve in idle, aiming, crouch aiming, run, and wrist bent ±40°.
- `render_barehands1.py`: renders. `sheet_barehands1.py`: makes `hands1/BAREHANDS1_phone.jpg`.
- `export_barehands1.py`: export.

Weak points:
- All four fingers ride ONE Index chain (the rig has only Index and Thumb bones). Only a loose fist works; a tight fist folds the middle, ring and pinky at the wrong joints (thin, pinched fingers). A real fix needs per-finger bones, which is a rig change.
- The "idle aiming" clip leaves the left hand palm-up, about 230 mm off the grip line. Bare skin shows this much more than black gloves did. It is a clip or IK matter, not the mesh.
- One small skin lip shows at the right cuff in a close side view at rest. The right sleeve cuff is crumpled and 9 mm shorter.
- The palm reads a little greyer than the back of the hand; the colour comes from the photo.
