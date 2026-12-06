# AD - M1 target pictures status v01

Art Director, Sun 6 Dec 2026 ~18:50. Checked against reports/Studio - Locked.md (rows lead-roadmap-calls, lead-enemy-look-v01, art-master-look-v01, lead-enemy-attacks-v01) and the roadmap rows M1-A3 / M1-A4.

**Roadmap:** M1-A3 = "Target pictures in the game camera: Master, Siphon, Kindler, Swarf (Art, you approve)". M1-A4 = "Models, textures and rigs" for the same four. **Size budget (locked):** raider 1.5-3k tris, swarm 150-400.

All target files are in reports/explore/enemies/target/ unless a path is given.

## Summary

| Unit | Target picture | Director judged | Not judged yet | Missing before M1-A4 |
|---|---|---|---|---|
| **Master (look A)** | master_target_AD_v01_a.png + _a_back.png | Look A (art-master-look-v01): model at a true 1.8 m with longer legs, rigid parts | The Tripo model (ArtSource/Creatures/Master/tripo_v01 + seg); any game-camera picture | Game-camera picture at true 1.8 m next to a 2.1 m door (the scale he said he cannot feel); his yes on it. Legs are still short in the picture, so the model must fix them |
| **Siphon** | Look C, grey iron with hook claws. Tripo input = ArtSource/Creatures/Siphon/tripo_v02/target.png (Lead), from siphon_target_AD_v01_c.png | Look approved (lead-enemy-look-v01). Attacks locked (lead-enemy-attacks-v01) | The rigid model rigid_v02 / v03 and the game-camera crowd shots (rigid_v03/siphon_v03_crowd_gamecam_128 / _256.png); the 128 vs 256 texture choice | His yes on the game-camera shot. The sinking bodies he saw must be fixed (pivot or feet on the ground). **rigid_v02 = 3,339 tris, over the 3k raider cap** (needs a trim pass or the cap lifted). M1-A2 animation test (walk, kneel, carry) is still open |
| **Kindler** | kindler_target_AD_v01_a.png + _a_side.png (Lead call: A) | Look approved (lead-enemy-look-v01). Hunts the Master (lead-enemy-attacks-v01) | The Tripo model (ArtSource/Creatures/Kindler/tripo_v01, 2,988 tris, 24 parts, in budget); no game-camera picture | **Scale open:** at a 3 m length the picture gives about a 1 m shoulder, not the locked 1.5 m (scale_sheet_AD_v01.png). Decide which number wins, then the game-camera picture and his yes |
| **Swarf** | **New: swarf_target_AD_v03.png** (one subject, chunky). Older: v01 a/b/c (Lead call A, 1,981 tris = too many); v02 a/b/c (4-blade pinwheel, Tripo run in Swarf/tripo_v02, count not reported to me) | **Nothing.** No Locked row for the Swarf look | The look itself; v02 and v03 | His yes on a look (card with a picture, v03 vs the v02 pinwheel); a model at 150-400 tris; a game-camera swarm shot (20-50 of them at third-person distance) |

## What blocks M1-A4 (in order)

1. **Swarf look card:** the only unit with no director yes at all. Show v03 next to the v02 pinwheel, both in the game camera.
2. **Kindler scale:** 3 m long and 1.5 m shoulder do not fit the picture. A Lead call or a card is needed before the rig.
3. **Game-camera pictures for all four** (that is the M1-A3 row itself). Only the Siphon has one (rigid_v03 crowd shots). One shared shot at true scale (Master 1.8 m, Siphon 1.3 m, Kindler, a few Swarfs, a 2.1 m door) would cover his "cannot feel the real scale" note in one picture.
4. **Siphon fixes:** sinking bodies, 3,339 tris over cap, 128 vs 256 atlas pick.
5. **Master:** a model check against the target (legs at true 1.8 m) before rigging.

## Swarf v03 target (M1-A3 job 1)

**File:** reports/explore/enemies/target/swarf_target_AD_v03.png (1536x1024, one subject, Codex run SWF-T3).

**Why it should land in 150-400 tris:** one six-sided puck (about 24 tris) and three solid hooked wedges (about 20-30 tris each). Clean geometry is about 100-120 tris, so Tripo has room to spare. No thin plates, holes or small parts for Tripo to waste faces on. The outline is a three-point spinning star, which reads at swarm size from the third-person camera. The blue-white spark is the only colour, so a swarm reads as moving lights at night.

**Note:** the small cap on top merged into the puck. That is good for the count; the glow can sit on the top face.

**Exact image prompt** (as sent, also in _codex/prompt_swarf_target_v03.txt):

> Draw one single picture for a 3D artist, used as the input for an image-to-3D tool: one small game object alone, centred, whole in frame with wide margin all round, seen in three-quarter view from about 35 degrees above like a third-person game camera, on a plain flat mid-grey background, even soft studio light, a faint soft contact shadow only, no fog, no snow, no ground texture, no props, no text, no labels, no numbers, no border. Style: a very low-poly game model like an early 2000s console game, about 300 triangles: a few big chunky solid shapes with hard flat faces and sharp edges you can count, every part thick and solid, nothing thin, no plates thinner than a finger, no holes, no gaps, no smooth curves, no bevels, no modelled rivets, bolts, hinges, cables or small parts (only painted marks on the flat faces). Material: grey frozen wrought iron, cold blue-grey, painted frost on the top faces, soot and a little rust at the edges. The object, called a Swarf: one tiny machine the size of a dinner plate, one unit of a swarm of thousands, it spins along the ground like a thrown star; no legs, not a spider, not an insect, no face. Shape: one thick six-sided iron puck as the body, about as tall as a third of its width; three thick wedge-shaped teeth stick out sideways from the puck, evenly spaced, each a solid triangular wedge as thick as the puck, all hooked the same way so the outline reads as spinning; a low six-sided cap on top of the puck with one small round blue-white spark glow in its centre (the only colour). The outline must read clearly as a three-pointed spinning star when the object is tiny on screen. Output exactly one PNG file, exactly 1536 x 1024 pixels; [save/format line].

**Proposed Tripo settings** (no credits spent; the Lead runs it):

| Setting | Value | Why |
|---|---|---|
| Task | image_to_model, single image swarf_target_AD_v03.png | One subject; no multiview needed for a flat star |
| Model | the same model version as the Siphon / Kindler runs | Keeps the look consistent |
| face_limit | **300** | Middle of the 150-400 band |
| quad | **false** | Triangles, so the count is honest and GLB output is allowed. quad=true forced FBX on the v01 / v02 runs |
| smart low poly | **on** if the plan allows it with face_limit (like the Siphon A_smartlow run), else off | Hard flat faces |
| texture | on, standard (not HD); **PBR off** | We re-bake to one small atlas (128 px is enough at dinner-plate size) |
| auto size / orientation | align to the image, then we scale to 0.3 m across in Blender | Dinner-plate size |

**Fallback, no credits:** if the result comes over 400 tris, or the teeth come out soft, the shape is simple enough to block out by hand in Blender: a 6-sided cylinder and three extruded wedges, about 120 tris, about 10 minutes for LD or Art. Do this later, not now (home PC quiet rule).
