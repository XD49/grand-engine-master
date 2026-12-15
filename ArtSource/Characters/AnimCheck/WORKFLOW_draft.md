# From a generated model to a body that walks in Unity: draft workflow

ANIM-1, Art seat, 10 Dec 2026. This describes what worked on the masked player (body **B**) and how long each step took. It is a draft for the director to check.

## Words used on this page
- **Mesh**: the 3D surface of the character (its triangles).
- **Skeleton / bones**: the invisible stick figure inside that moves the mesh. Unity's **Humanoid** system needs certain bones with certain names.
- **Weights**: for every point on the mesh, which bone moves it and by how much. Bad weights make cloth stretch or tear.
- **Rest pose**: the pose the model is stored in, usually arms out in a "T".
- **Retarget**: playing an animation made for another skeleton (here the free Quaternius mannequin clips) on our skeleton.
- **Rigid gear**: a solid object such as a tank, a hose loop or a strap that should move as one piece with a single bone and never bend.
- **Gate**: a check point. We stop, render pictures, and the Lead looks before going on.

## The steps

| # | Step | What happens | Time measured |
|---|------|--------------|---------------|
| 1 | Generate | Tripo turns the concept picture into a textured mesh. Its automatic rig gives a first skeleton (that skeleton is body **A**). Costs credits. | about 0.2 h, done earlier in ART-2 |
| 2 | Clean up the import | Import, scale to 1.81 m, turn to face forward, apply. Check the mesh is one piece and count the triangles (8.3k here). | 0.05 h (a script) |
| 3 | Skeleton at the real joints | Place 36 bones by measuring the mesh: hips, 4 spine bones, neck, head, collarbones, arms, a forearm twist bone, mitten hand (thumb + index), legs, feet, toes. Use the exact Unity Humanoid names. | 0.15 h |
| 4 | Weights | Sort every point into torso / left arm / right arm / left leg / right leg by its nearest limb. Then blend smoothly across each joint (shoulder, elbow, hip, knee) and smooth 3 times. Blender's automatic weights failed on this coat, so we do it by rule. | 0.3 h first time; now minutes |
| 5 | Rigid gear | Colour the backpack, the hose loops and the side cables to check the selection, then bind them 100% to one bone (UpperChest). Nothing that hangs may be split between two bones. | 0.3 h, needed 3 rounds (see "What went wrong") |
| 6 | Rest pose | Turn the arms to a T-pose and store it as the rest pose. In Unity this matters less than expected: Humanoid uses its own T-pose. | 0.05 h |
| 7 | **Gate 1**: skeleton | Front and side renders of the mesh with the bones drawn on top. | 0.05 h |
| 8 | **Gate 2**: stretch test | One pose every 20 frames: arms up, arms forward, elbow bent, wrist turn, deep squat, high knee, spine twist, head turn. Close-ups on each joint, with all bodies side by side. | 0.1 h |
| 9 | Export | FBX with the settings below, plus every texture as a PNG beside the FBX. | 0.05 h |
| 10 | **Gate 3**: real clips | Retarget Idle, Walk, Jog and Sprint from the free mannequin onto our body. Contact sheet and GIF per clip, front and side, with the mannequin beside ours. | 0.3 h first time (lessons below); now about 10 min of rendering |
| 11 | **Gate 4**: Unity | The Coder imports the FBX as Humanoid and plays the clips. Done 10 Dec: all bodies came in valid with no T-pose fixing. | Coder's time |

**Total for one body, now that the scripts exist: about 1 to 1.5 h**, plus the generation. The first body took about 2 h of Art time across rounds 1 to 3.

## Rules learned

**Skeleton**
- Use the Unity Humanoid bone names exactly.
- Put joints where the mesh really bends, measured on the mesh. A coat hides the body, so guess the elbow from the sleeve's fold.

**Weights**
- Rule-based, by limb.
- Coat skirt: front and sides go half to the thighs at the hem, the back stays on the hips.

**Hanging things** (hoses, cables, straps)
- Each one rigid on one bone, never split between two. A cable split between the chest and a thigh draws a stretched line as soon as the leg moves.

**Mittens**
- Two finger bones (thumb + index) are enough for gloves. Unity is fine with missing fingers.

**Export settings**
- FBX, scale "FBX all".
- Forward = -Z, up = Y. No leaf bones.
- Animation baked.
- Textures embedded **and** saved as PNG beside the FBX, because Unity showed the embedded-only FBX as grey.

## What went wrong, and the fix
1. **Hoses turned to spaghetti in the squat**: they were weighted chest-to-hips. Fix: rigid on UpperChest.
2. **One cable drew a line from hand height to the hip in the Unity run**: the side cables and the hose ends where they plug into the coat had the coat's thigh weight. Fix: both added to the rigid gear. In a very deep squat short spikes remain where the rigid hoses meet the coat; walk and run are clean.
3. **The reference rig faces the other way** (+Y instead of our -Y). Fix: turn it 180°, or everything plays mirrored front-to-back.
4. **The reference clips also move the whole object** (root motion). Fix: ignore that for the preview; Unity handles root motion itself.
5. **Correcting the pelvis and spine for rest-pose differences tilted the body 14° forward.** Fix: only correct the limbs (collarbone 22–33°, upper arm 31–33°). Pelvis and spine bones just point differently in the two rigs.
6. **Baked clips vanished on save.** Fix: mark them to keep (a "fake user").
7. **Forearms sink into the bulky coat** at the belt pouches in walk and run. Tested:
   - **A slimmer coat (B2):** did not help; the worst sink stayed 9.2 cm.
   - **The arms spread 10° wider:** helped. Worst sink went from 9.2 cm to 3.9 cm in the walk and 0 in jog and sprint.
   - **A wider rest pose:** does nothing in Unity.

   **Fix: spread the arms on the Unity side**, either with the Avatar's arm "Down-Up" muscle range or a code offset of about 10°.

## Round 4: the director's look (A's weights, B's feet)
**What he saw:** A's mask stays calm and A's coat front stays in front of the knees. B's feet sit better.

**A2 = A with B's feet** (only the ankle, foot and toe joints moved; only the boot re-weighted). It works:
- the boots bend like B's;
- everything above the shin is exactly A, which the measurements confirm (same mask and arm numbers as A).
- Time: 0.3 h.

**Why B's mask wobbles** (measured over the walk, jog and sprint clips):
- **B nods with the head bone.** B's mask follows the head bone fully. Against the chest it moves about twice as far as A's in the walk (22 mm vs 11 mm).
- **A hides the nod.** A's generator glued about 40% of the mask to the shoulders and the chest, so half of the clip's head bob never reaches it. The price: A's mask changes shape more (16�45 mm, pulled by the shoulders when the arms swing). It reads as soft, not as wobble.
- **B also has a crease at the chin.** B splits the mask between the neck and head bones there, so the lower mask lags the upper mask (5�24 mm).

**Why B's coat front lags the legs:**
- B gives the front hem only 50% to the thighs.
- A gives 90�96%, like trousers, so the hem rides on the thigh and stays in front of the knee.

**Our rule can be changed to match (tested as B3):**
- **Mask:** the whole mask goes on the head bone. Its shape change drops to 0 mm. But it nods fully with the head, so calming the head belongs in the animation: in Unity, a smaller Head/Neck range in the Avatar muscle settings, or a head-steady layer.
- **Coat front:** the front hem goes fully on the nearer thigh. In the high knee it now matches A.
- **Still open:** in the deep squat B and B3 show a dark flap hanging between the knees that A doesn't have (the middle of the coat, shared 50/50 between the thighs). It needs one more rule tweak.

**Lesson for the next character:**
- Start from the generator's rig and weights.
- Then fix by rule only the parts we measure as wrong: joint positions such as the feet, rigid gear, and the mask on the head bone.
- Our full rule rig stays the fallback when the generator's rig fails.

## Round 5: hoses cut free, and the texture is darker than it looks
**Hoses fused into the coat:** the generator modelled the hose ends grown into the coat.
- Binding them solid alone moved the spikes to where they join the coat.
- The fix: cut the mesh along the line where hose meets coat, then bind the cut-off hose solid to the chest (A2b).
- The hoses now hang free. In the deep squat, edges stretched over 25 cm went from 54 to 9.

**Texture brightness: measure it, don't trust the render.**
- The generator's colour map is very dark: median albedo 0.02, mean 0.07 (linear).
- Our Blender test light is strong (sun 3.5 plus a grey sky), so it looked mid grey.
- New check at export: the mean albedo should be about 0.18�0.25 linear (washed-out grey).
- Lifting it: brighten the mid-tones and take out 15% of the colour. This keeps the detail.

## Checks at each gate
- **Gate 1:**
  - Bones sit inside the body at the real joints.
  - Height 1.81 m.
  - Faces forward.
  - Names are Humanoid.
- **Gate 2:**
  - No tearing at the shoulders, elbows, knees or hips in the 8 poses.
  - Nothing hanging stretches.
  - Gear stays solid.
- **Gate 3:**
  - Feet and arms match the mannequin's timing.
  - Knees bend the right way.
  - No limb passes deep (more than about 3 cm) into the body.
- **Gate 4 (Unity):**
  - Imports as a valid Humanoid without fixing.
  - Textured, not grey.
  - Walk and run show no stretched lines and no arms in the coat.

## Bodies and verdict
- **B (our rule-based rig): use this one.** First in Blender and in Unity.
- **A (the generator's own rig):** the baseline. Close behind, but its hose tips still fan out by the hips in deep poses.
- **C2 (closed rigid parts, each part on one bone):**
  - Never tears.
  - Looks like a toy.
  - Its joints overlap visibly, even after the joint-ball pass.
  - A proper rigid body would need parts modelled for it: sleeves and cuffs that nest inside each other, ball-and-cup joints, a skirt made of plates. That is real modelling time (an estimated day per character), not a script.
- **B2 (slimmer coat):** tested and not recommended (see item 7).
- **A2 (A + B's feet):** the director's pick after round 4. See above.
- **B3 (rule test):** mask on the head bone and coat front on the thighs. Shows that our rule can match A; it is a test, not a pick.

Scripts: `tools/art/anim_lib.py`, `anim_bodies.py`, `anim_gates.py`, `anim_retarget.py`, `anim_g3_sheets.py` (Blender 5.1, run in the background, no paid calls).
