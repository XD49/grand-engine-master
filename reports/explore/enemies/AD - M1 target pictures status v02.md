# AD - M1 target pictures status v02

Art Director, Sun 6 Dec 2026 ~19:20. v02 = the Lead's calls on the v01 blockers (Kindler scale settled, Siphon cap not applied) + the true-scale shot spec at the end. Checked against reports/Studio - Locked.md (rows lead-roadmap-calls, lead-enemy-look-v01, art-master-look-v01, lead-enemy-attacks-v01) and the roadmap rows M1-A3 / M1-A4.

**Roadmap:** M1-A3 = "Target pictures in the game camera: Master, Siphon, Kindler, Swarf (Art, you approve)". M1-A4 = "Models, textures and rigs" for the same four. **Size budget (locked):** swarm 150-400 tris. The 3k raider cap is a Lead proposal, not approved, so it is not applied.

All target files are in reports/explore/enemies/target/ unless a path is given.

## Summary

| Unit | Target picture | Director judged | Not judged yet | Missing before M1-A4 |
|---|---|---|---|---|
| **Master (look A)** | master_target_AD_v01_a.png + _a_back.png | Look A (art-master-look-v01): model at a true 1.8 m with longer legs, rigid parts | The Tripo model (ArtSource/Creatures/Master/tripo_v01 + seg); any game-camera picture | The true-scale shot (below) and his yes on it. Legs are short in the picture, so the model must fix them |
| **Siphon** | Look C, grey iron with hook claws. Tripo input = ArtSource/Creatures/Siphon/tripo_v02/target.png (Lead), from siphon_target_AD_v01_c.png | Look approved (lead-enemy-look-v01). Attacks locked (lead-enemy-attacks-v01) | The current rig rigid_v03 (3,727 tris) and its crowd shots (rigid_v03/siphon_v03_crowd_gamecam_128 / _256.png); the 128 vs 256 atlas pick | His yes on the game-camera shot, with the sinking bodies fixed (feet on the ground) and the atlas picked. No trim pass (Lead call). M1-A2 animation test still open |
| **Kindler** | kindler_target_AD_v01_a.png + _a_side.png (Lead call: A) | Look approved (lead-enemy-look-v01). Hunts the Master; **size settled in lead-enemy-attacks-v01: 3 m long, ~1 m shoulder, 1.5 m = the fin tops** (replaces the 1.5 m shoulder) | The Tripo rig (ArtSource/Creatures/Kindler/tripo_v01/rigid_v01, 2,988 tris, 24 parts); no game-camera picture | The true-scale shot and his yes |
| **Swarf** | **swarf_target_AD_v03.png** (one subject, chunky; Lead running Tripo: face_limit 300, quad false, smart low poly). Older: v01 a/b/c (1,981 tris = too many); v02 a/b/c (4-blade pinwheel, Swarf/tripo_v02) | **Nothing.** No Locked row for the Swarf look | The look itself; v02 and v03 models | The Lead's card: the v03 model beside the v02 pinwheel in a swarm shot (renders wait for a free PC). Then his yes |

## What blocks M1-A4 (in order)

1. **Swarf look card** (Lead): the only unit with no director yes at all.
2. **The one true-scale shot** (spec below): this is the M1-A3 row itself and answers his "cannot feel the real scale" note for all four at once.
3. **Siphon:** feet on the ground and the 128 vs 256 atlas pick, judged in that shot.
4. **Master:** the model checked against the target (legs at a true 1.8 m) before rigging. The same shot shows it.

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

## The one true-scale shot (M1-A3 job 2, for the Lead to render when the PC is free)

**Goal:** one picture in the real third-person game camera with all four M1 units at true size, plus a door the director knows from life. It answers "I cannot feel the real scale" and is the M1-A3 game-camera picture for the Master, Siphon and Kindler in one render.

**Set-up script (builds the scene, does not render):** reports/explore/enemies/scale/true_scale_shot_AD_v01.py. Open an empty Blender scene, run it, check the yaws by eye, then render. It is not tested yet (quiet rule), so check the console line it prints for each unit: the scale factor and the raw size.

### Models to load

| Unit | File | True size | Measured as | Place (x, y) m | Turn |
|---|---|---|---|---|---|
| Master | ArtSource/Creatures/Master/tripo_v01/seg/tripo-out/master1-seg-eca69238/model.glb | 1.8 m tall | height | (0, 0), back to the camera | faces +Y |
| Siphon | ArtSource/Creatures/Siphon/tripo_v02/rigid_v03/Siphon_rigid_s0_v03.fbx | 1.3 m tall | height | (-1.2, 4.5) | faces the camera |
| Kindler | ArtSource/Creatures/Kindler/tripo_v01/rigid_v01/Kindler_rigid_s0_v01.blend (append all) | 3 m long (fins 1.5 m, shoulder ~1 m) | longest horizontal | (2.2, 7.0) | 3/4 side, head towards the Master |
| Swarf x5 | v03 model from the Lead's run (script looks in ArtSource/Creatures/Swarf/tripo_v03/tripo-out/); falls back to tripo_v02/.../model.fbx | 0.3 m across | longest horizontal | (0.2, 3.0), (0.8, 3.4), (1.2, 2.8), (-0.4, 3.6), (1.0, 4.1) | spun 10/70/140/200/290 deg |
| Door | grey-box frame made by the script: 2 posts + lintel, top at 2.1 m, 1.1 m wide | 2.1 m | built to size | (-2.6, 6.5) | faces the camera |

**Scale factor:** the script computes it for each unit as true size / measured bounding box. The Tripo exports are about 1 unit across, so expect roughly x1.8, x1.3, x3 and x0.3. It also puts the bottom of each unit on z = 0, so any sinking left over is in the model, not the placement.

**Ground:** 1 m checker tiles in two greys, x -8..8, y -3..13. Metres can be counted in the picture.

### Camera (from the game, GrandEngine knobs.csv fight_cam_* and Fight.cs, hip view, not aiming)

| Value | Game | Blender (Z-up, Master at origin facing +Y) |
|---|---|---|
| Pivot | Master + 1.65 m up + 0.6 m right | (0.6, 0, 1.65) |
| Distance behind the pivot | 1.2 m | camera at (0.6, -1.16, 1.96) |
| Pitch | 15 deg down (start value; mouse range -15..60) | rotation X 75, Y 0, Z 0 |
| Field of view | 60 deg vertical | sensor fit Vertical, angle 60 deg |
| Frame | 1920x1080 (the game's default window) | same; Eevee |

**Light:** one cold sun at 40 deg elevation from the front-left, strength 3, with sharp shadows (contact shows sinking). World grey-blue (0.32, 0.34, 0.38). No fog, no post-processing: this is a scale check, not a mood shot.

**Shot B (optional, same scene, one more render):** camera LineupOrtho, an orthographic side view from the left (ortho scale 10). It shows every unit side by side on one ground line with the door, so heights compare directly.

### What must be readable (check list before it goes on a card)

1. **Master = 1.8 m:** in shot B, the head is 0.3 m under the door top. In shot A he sits left of centre and does not cover the Siphon or the Kindler.
2. **Feet on the ground:** every unit casts a contact shadow and nothing sinks into the floor (the director's Siphon note).
3. **Siphon = 1.3 m:** reaches about the Master's chest in shot B. The sack and the stalk lamp read at 4.5 m.
4. **Kindler:** 3 m long, fin tops at 1.5 m, shoulder ~1 m. At 7 m in shot A it still reads as the big threat, bigger than the Siphon by length, not height.
5. **Swarf:** at 3-4 m each one reads as a three-point star with a blue spark. About a third of a checker tile across. Five of them read as a group, not as litter.
6. **Count the metres:** the checker shows the 4.5 m and 7 m distances, so the director can judge leap and rush distances too.

If any unit reads wrong, change only that unit's scale or placement and re-render. Do not re-pose the camera: it must stay the game camera.
