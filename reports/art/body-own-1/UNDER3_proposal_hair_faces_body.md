# UNDER-3 proposal: hair, faces, body shape (Art, 2027-01-01)

Picture: `reports/art/body-own-1/UNDER3_f_hair_proposal.jpg`. This is a proposal; nothing here is built for the game yet.

## (a) Hair: modelled pieces that swap on one head

**Weak points first**
- The pieces are script-built shape blocks. They show the size, silhouette and cost of each style; they are not the final look.
- Seen close, they still read a little like helmets.
- The hairline is a hard mesh edge. Real hair needs a soft, broken edge.
- The beard edge is ragged and patchy.
- The strand texture is procedural. On blond and grey it reads as a wavy pattern.

**What the picture shows**
The same UNDER-3 head (858 tris) with each piece, then one piece in five tints.

| Piece | Extra tris | Notes |
|---|---|---|
| crew cut | 300 | thin shell, the default "shaved for the suit" look |
| side part | 650 | combed over, volume on top |
| slick back | 500 | flat top, fuller at the back |
| messy medium | 900 | clumps, fringe on the forehead, covers the top of the ears |
| long, tied | 588 | slick back + ponytail tube + band; the ponytail needs 2 extra bones or a spring script on the head bone (Coder) |
| beard | 606 | separate piece, can sit under any hair; over budget (aim 350) |

- Tints use one grey hair texture times a colour, the same method as the suit. The five tints are black, dark brown, light brown, blond and grey.
- Every piece is skinned to the head bone only, so it cannot clip the collar. The long piece is the exception.

**To make the real set** (my estimate: about 1.5–2 days for 5 hair pieces + 1 beard)
- Shape each piece by hand from these blocks: big clumps and a parting.
- Add one ring of alpha hair cards along the hairline and the beard edge (about +60–100 tris each). This is what removes the helmet edge.
- Paint one 256 px hair strip texture, grey, with alpha.
- Budget: 300–900 tris per piece. A 4-player co-op crowd is still far under any limit.

## (b) Faces: how many CC0 skins and head shapes

**Licence**
- MakeHuman `LICENSE.md`, section C: the bundled assets (base mesh, targets, modifiers, textures) are "released under CC0 1.0 Universal".
- The program code is AGPL. We take none of it: we only read the data files.
- I will log each skin file in the source log when it is used.

**Skins available** (MakeHuman 1.1 asset server, `download.tuxfamily.org/makehuman/assets/1.1/base/skins/textures/`)
There are 20 plain diffuse skins, plus 2 "special_suit" files I would skip.

| | male | female |
|---|---|---|
| young, light | 3 variants | 3 variants |
| middle-aged, light | 2 variants (we use one now) | 2 variants |
| old, light | 2 variants | 2 variants |
| young, dark | 1 | 1 |
| middle-aged, dark | 1 | 1 |
| old, dark | 1 | 1 |

- There is no East Asian or South Asian skin in this set. For those we would tint a light skin or find another CC0 source.
- Each face costs one 512 px head texture (about 170 KB in the game) and no extra mesh.
- The painter already moves any hm08 skin onto our head.

**Head shapes**
- The hm08 targets are CC0 too: age, weight, muscle, and the African/Asian/Caucasian face blends, plus nose, jaw, cheek, brow and ear sliders.
- Our head builder fits head C onto the MakeHuman head. So a new head shape is a new set of slider values, run through the same script, and gives a new 858-tri head.
- Realistic offer: **6 male + 6 female heads × their matching skins**, so 12 faces.
- The female heads need the female body in (c), because the neck and collar must fit.

**Cost:** about 0.5 day for the first 6 faces once the method is final, then about 1 hour per extra face.

## (c) Body shape: DECIDED by the director (2027-01-01), replaces my earlier option table

Body shape comes from scaling sets of Mixamo bones, with five sliders: height, shoulders, chest and waist, arms, legs. It is looks only, with no effect on play. There is one male and one female base body.

Picture: `reports/art/body-own-1/BODY_SHAPE_sliders.jpg`. It shows each slider at both tested ends, in the T pose and the run pose, on the UNDER-3 suit. It was made in Blender by `tools/art/body_own_1/undersuit/slider_test.py`.

**Weak points first**
- Arms at the high end: the forearm gets thicker, but the glove cuff does not (the hand bone is not in the set), so a step shows at the wrist above about 1.15.
- Legs at the high end: the thigh grows past the hip, because the pelvis belongs to the Hips bone and stays. It looks swollen above about 1.15.
- Chest at the high end reads as a balloon, not as muscle, because bone scale is a plain stretch.
- Shoulders: the collar-bone length change is hard to see even at its ends. It is worth keeping only together with chest.
- These were judged in renders of 420 × 640 px. I saw no hard pinch at the shoulder, elbow, hip or knee. Bone scale blends across a joint the same way the weights do, and our weights fade smoothly, so scale does too.

**The sliders** (s = slider value)

| Slider | Bones (mixamorig:) | Axis | Tested | Allow |
|---|---|---|---|---|
| height | Spine, Spine1, Spine2, Neck, Left/Right UpLeg, Leg | bone length (Y) | .92–1.08 | .92–1.08 |
| shoulders | Left/Right Shoulder (collar bones) | length | .80–1.25 | .85–1.20 |
| chest and waist | Spine1, Spine2 girth = s; Spine girth = 1 + (s−1)·0.8 | girth (X, Z) | .85–1.18 | .88–1.15 |
| arms | Left/Right Arm, ForeArm | girth | .82–1.25 | .85–1.15 |
| legs | Left/Right UpLeg, Leg | girth | .85–1.22 | .88–1.15 |

**Rule for the game** (Coder 5's side)
- Only the bones in a set are scaled. The first child outside the set keeps its own size: Unity counter-scales it (in Blender, `inherit_scale = NONE`).
- Without this, the girth of the arms would also fatten the hands, and the height set would fatten the feet.
- Mixamo FBX clips can carry bone-scale keys. Any scale keys must be ignored (or stripped on import), or the clips overwrite the sliders. My test strips them; I did not check whether these clips have any.
- Height changes leg length, so foot IK or the ground offset must read the legs slider.

**What this asks of every garment** (my rules from now on)
1. Skin only to the Mixamo bones. No helper bones. It is done this way already: the suit, head, gloves and feet are weighted to Mixamo bones only.
2. Keep the weights soft across the joints (as now), so a scaled limb fades into its neighbour and does not step.
3. Test each new garment with `slider_test.py` at the "allow" ends, T pose and run pose, before delivery.
4. Hard pieces (shoulder caps, later armour plates) are weighted to one bone each, so they ride the scale and do not bend.

**What the female base needs**
- A second body built on the same Mixamo skeleton: the same bone names and the same T pose. Her joint positions are her own, set in her FBX bind pose.
- The source is the CC0 MakeHuman hm08 with the female targets (breast, hips, waist, proportions). It goes through the same body scripts as the male, and about 2,000 tris in the same budget.
- The sliders work on her unchanged. They scale bones, not the mesh.
- Garments that must be refitted (re-run on her body through the same script, then fixed by hand at the chest and hips):
  - the under-suit (chest, waist and hip panels move; collar and cuffs stay);
  - coats, armour and anything else worn on the torso;
  - trousers and anything over the hips.
- Pieces that do not need refitting: gloves, boots, helmets and hats, the backpack, and hair (head-bone pieces fit any head built on the same head template).
- Female faces come from the CC0 female skins and targets in (b).
- Cost: about 1 day for the female body and her under-suit. After that, +30–40% on each torso or hip garment.
