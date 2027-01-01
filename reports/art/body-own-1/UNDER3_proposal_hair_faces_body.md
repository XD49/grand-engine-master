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

## (c) Body shape: v2, redone without stacking (1 Jan 2027; the director withdrew the v1 approval: "try again with right method")

Body shape comes from scaling sets of Mixamo bones, with five sliders: height, shoulders, chest and waist, arms, legs. It is looks only, with no effect on play. There is one male and one female base body.

Picture: `reports/art/body-own-1/BODY_SHAPE_sliders_v2.jpg`, made by `tools/art/body_own_1/undersuit/slider_test2.py` on the UNDER-4 suit. (v1, `BODY_SHAPE_sliders.jpg` and `slider_test.py`, STACKED the scale down each chain: forearm .72/1.32, shin .77/1.32, upper chest .70/1.48, neck .72/1.36. Do not use it.)

**Method v2**
- Every child of a scaled bone, inside the set too, has `inherit_scale = NONE`. A slider number is each bone's FINAL size. Children still follow the parent's tail.
- Chest: the Left/Right Shoulder heads are put back where they were after scaling. The chest grows round fixed shoulder joints. Measured: the joints do not move at .82 or 1.22.
- In the T-pose renders the feet are kept on the ground.

**Weak points first**
- Chest reads mostly from the side. From the front the fixed shoulder joints hold the width, so the front change is small.
- Arms above 1.18: the sleeve cuff (on the forearm bone) swells past the glove.
- Legs above 1.18: the thighs bulge out past the hips. The pelvis belongs to Hips and stays.
- Judged in Blender renders at 420 px. Not yet checked in Unity.

**The sliders** (s = slider value; each bone's final size)

| Slider | Bones (mixamorig:) | Axis | Tested | Allow |
|---|---|---|---|---|
| height | Spine, Spine1, Spine2, Neck, Left/Right UpLeg, Leg | bone length (Y) | .92–1.08 (top of head 1.69–1.90 m; base 1.79) | .92–1.08 for looks; Coder 5 starts at .95–1.05 (1.73–1.86 m) until the climbs pass |
| shoulders | Left/Right Shoulder (collar bones) | length | .80–1.25 | .80–1.25 |
| chest and waist | Spine1, Spine2 girth = s; Spine girth = 1 + (s−1)·0.8; shoulder joints fixed | girth (X, Z) | .82–1.22 | .82–1.22 |
| arms | Left/Right Arm, ForeArm | girth | .80–1.28 | .80–1.18 |
| legs | Left/Right UpLeg, Leg | girth | .82–1.28 | .82–1.18 |

**Rule for the game** (Coder 5's side)
- The game bakes sizes into a mesh copy; joints must land where the Blender test puts them (shoulder joints fixed for chest).
- Mixamo FBX clips can carry bone-scale keys. They must be ignored or stripped, or the clips overwrite the sliders. My test strips them.
- Height changes leg length, so foot IK or the ground offset must read the height slider.

**Female base on v03's joint places** (Coder 5's ask)
- v03 joints: shoulder joints 37.1 cm apart, hip joints 17.3 cm apart, top of head 1.79 m.
- A mesh can be WIDER than the joints without trouble: wider hips round the same hip joints, breasts on Spine2, a narrower waist all work.
- A mesh cannot be much NARROWER than the joints: the shoulder must cover the arm joint, or the arm bends outside the body when raised. On v03's joints she keeps a man's shoulder width and arm length.
- So on v03's joints exactly she reads as a tall (1.79 m), broad-shouldered, athletic woman. That can look right for a soldier, not for an average build.
- My proposal: keep v03's skeleton and joints, and give her a default of height .95 and shoulders .85 through the same sliders. The climbs must pass at .95 anyway. That gives about 1.73 m with narrower shoulders, and no second rig.

**What this asks of every garment** (my rules from now on)
1. Skin only to the Mixamo bones. No helper bones. It is done this way already: the suit, head, gloves and feet are weighted to Mixamo bones only.
2. Keep the weights soft across the joints (as now), so a scaled limb fades into its neighbour and does not step.
3. Test each new garment with `slider_test2.py` at the "allow" ends, T pose and run pose, before delivery.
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
