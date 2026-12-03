# Knocker A, production v01: export checklist

Source: the director's Tripo Studio model (`studio-director-v01`), cleaned, rigged and animated by hand in Blender 5.1. No Tripo or Meshy credits.

## anim v07: v06 + GM round-1 walk fixes (GM APPROVED round 2, 12-04: locked set; waiting on the board. v04 stays current in game until the board says yes)

- File: `export/KnockerA_anim_v07.fbx`. Source `PH_KnockerA_anim_v07.blend` (not in git), script `animref2/knocker_anim_v07.py`. Same settings as v06.
- walk: the hammer now makes one loop off the floor and lands only at the plant (8-16). The weight settles onto it: the hips drop 4.4 cm deeper than at the foot contacts, and the shoulders tilt toward the hammer.
- Everything else is as v06: plant at frame 8, contacts 0/20, 1.8 m/s, idle 0-90. smash, punch and idle are unchanged.

## anim v06: keyed from the director-approved AI reference picks v02 (in GM review, not yet approved; v04 stays current until it is)

- File: `export/KnockerA_anim_v06.fbx`. Same rig, mesh, axes, texture and export settings as v04/v05. Source `PH_KnockerA_anim_v06.blend` (not in git), script `animref2/knocker_anim_v06.py`.
- smash, punch and idle are the same as v05 (GM round 1: good, no change). `hit_react` and `death` are unchanged from v04.
- **walk is now GM's 3-beat crutch walk.** Right foot contact at 0, then **the hammer plants on the floor from 8 to 16** like a third foot, then left foot contact at 20. While planted, the hammer's contact point is locked to the floor (within 0.003 m) and moves back with the ground (slide 0.0002 m/frame). It plants about 0.75 m wider than its idle rest spot. Same game contract: 0-40, contacts 0/20, 1.8 m/s at 1x, played at 1.33x.
- If the game wants a dust puff or sound on the hammer plant, use walk frame 8.
- **Idle is 0-90 (3.00 s)**, the same as v05, so the coder must update the idle range from 60.
- Rig limit, GM call 12-04: no rig change. There is no ankle bone, so the long feet roll heel/toe in stance, with a sole dip of about 0.018 m. Revisit only if it shows in game.

## anim v05: rig keyframe pass (in GM review, not yet approved; v04 below stays current until it is)

- File: `export/KnockerA_anim_v05.fbx`. Same rig, mesh, axes, texture and export settings as v04. Source `PH_KnockerA_anim_v05.blend` (not in git), script `animref2/knocker_anim_v05.py`.
- Rebuilt: `idle`, `walk`, `smash`, `punch`, keyed on the rig in Blender (Wan clips used for timing only). `hit_react` and `death` unchanged from v04.
- Every frame is keyed (linear). Loops (`idle`, `walk`) carry a Cycles modifier.

| Action | Frames | Loop | Change from v04 |
|---|---|---|---|
| idle | **0-90 (3.00 s)** | yes | **Length changed from 60 to 90 frames: the coder must update the idle range.** Director-approved idle v05 pose, both feet planted, hammer resting exactly on the floor (0.000 m) |
| walk | 0-40 | yes | Same contract: contacts at 0 (right fwd) and 20 (left fwd), 1.8 m/s at 1x, play at 1.33x for 2.4 m/s. Planted foot locked to the floor (max error 0.002 m, no slide). Stance 22 of 40 frames per foot: both feet down 0-2 and 20-22 |
| smash | 0-52 | no | Hit frame 30 unchanged: hammer on the floor at 0.000 m (v04: 0.02 m above). It never goes below the floor (v04 dipped 0.06 m). Feet flat on every frame |
| punch | 0-40 | no | **Hit frame 18 unchanged, reach 2.30 m, now held at full reach to frame 28** (v04: to 24). Bigger pull-back at 10, coil at 14 |

- Walk rig limit: there is no ankle bone and the feet are 1.3 m long, so a planted foot rolls on its heel and then on its toe claws. The sole dips up to 0.017 m under the floor while rolling. Adding an ankle bone is a rig change and needs an Art Director call.

## Files (the Office Lead decides how they reach the Unity coder)

- **Current: `reports/art/tripo/prod-v01/export/KnockerA_anim_v04.fbx`**: armature + mesh + all 6 actions (adds `punch`). Same rig, mesh, axes and texture as rig v02.
- Older: `KnockerA_anim_v03.fbx`, `KnockerA_rig_v02.fbx` (5 actions)
- `reports/art/tripo/prod-v01/export/T_KnockerA_rig_v02.png`: albedo atlas (the FBX names it by file name only, so keep it beside the FBX)
- `reports/art/tripo/prod-v01/export/T_KnockerA_rig_v02_emit.png`: emission mask (only the slit, #FF3B2E; black elsewhere)
- Source: `prod-v01/PH_KnockerA_anim_v04.blend` (actions, not in git), `prod-v01/PH_KnockerA_rig_v02.blend` (rig), `prod-v01/PH_KnockerA_prod_clean_v01.blend` (step 1)

## Mesh

| Item | Value |
|---|---|
| Triangles | 5,037 (budget about 5k; Tripo raw 9,323) |
| Vertices | 3,063 |
| Size | 4.14 x 2.2 x 5.29 m (W x D x H); the s1 v02 height of 5.3 m |
| Origin | between the feet, on the ground (the feet midpoint was moved to x = 0) |
| Materials | 1 (`M_KnockerA_prod_v01`) |
| Texture | 1024 x 1024, about 74 px/m (stage 1 target 64), 16 colours. Set Filter Mode = Point, no mipmaps or Point mips, Compression none |
| Emission | use `_emit.png` as the emission map, colour #FF3B2E, strength about 3 |
| Open edges | 335 on thin single-sided plates; left as they are (no holes at game distance). Use a two-sided or cull-off shader only if gaps show |

## Axis and import settings

- Built facing Blender -Y with Z up (the project rule, as in `tools/blender/make_creatures_s0.py`).
- Exported with Forward -Z, Up Y, Apply Scalings = FBX All, scale 1.0, Apply Unit on, no leaf bones.
- In Unity it faces **+Z** (LookRotation forward) with its feet at the root. Import with Scale Factor 1 and Convert Units on. Checked by re-importing the FBX into Blender: head on the front side, height 5.30 m, scale 1.0.

## Rig

- 12 bones: root, hips, spine, head, shoulder_R, hammer, claw_upper, claw_lower, thigh_R, shin_R, thigh_L, shin_L. `root` does not deform; it carries the death fall.
- Hierarchy: root > hips > spine > head / shoulder_R > hammer / claw_upper > claw_lower; hips > thigh > shin (per side).
- `hammer` pivots at the shoulder bracket and carries the whole column, the bracket, the top spikes and the spiked head.
- Rigid weights: every part sits whole on one bone at weight 1.0; 0 unweighted vertices. The 228 tiny parts (rivets, spikes, chain links) follow the bone of the nearest big part (hammer-zone parts always go to `hammer`).
- Parts per bone: claw_lower 7, claw_upper 3, hammer 63, head 24, hips 25, shin_L 17, shin_R 17, shoulder_R 4, spine 64, thigh_L 12, thigh_R 13.
- Animation type: Generic (not Humanoid).

## Actions in anim v04 (30 fps; Blender's importer shows each range one frame later, starting at 1)

| Action | Frames | Length | Loop | Notes |
|---|---|---|---|---|
| idle | 0-60 | 2.00 s | yes | breathing sway, loop |
| walk | 0-40 | 1.33 s | yes | in place, 2 steps per loop, about 1.2 m per step; feet contact at 0 (right fwd) and 20 (left fwd). Built for 1.8 m/s: play at **1.33x** for 2.4 m/s |
| smash | 0-52 | 1.73 s | no | **hit frame 30 (1.00 s)**: hammer head stops 0.02 m above the ground (v03 sank 0.49 m), 1.44 m in front; wind-up top 18-22 |
| punch (NEW) | 0-40 | 1.33 s | no | **hit frame 18 (0.60 s)**: claw tip 2.30 m in front; draw-back to 12, aim at 15, forearm fires out 0.5 m 15-18, hold to 24 |
| hit_react | 0-20 | 0.67 s | no | hit from the front; peak at 4 |
| death | 0-75 | 2.50 s | no | stagger at 5, slump 12-34, topple 34-45, face down at 45, bounce at 49, still from 53 |

**Hit frames: smash frame 30 (1.00 s, reach 1.2-1.7 m), punch frame 18 (0.60 s, reach 2.3 m).** Put the damage or shake events there. The smash wind-up is 1.0 s and the cycle 1.73 s, as the code follows.

Walk is in place (no root motion); the root and hips stay over the origin. Drive the move speed from code: each step is about 1.2 m (thigh swing +/-20 deg on a 1.8 m leg), 2 steps per 1.33 s loop, so about 1.8 m/s keeps the feet from sliding. The live Knocker walks at 2.4 m/s: play the walk at 1.33x (same stride, 1.0 s loop), checked in `animref/sbs/walk_133x_v04.gif`.

## Known limits

- The death fall uses `root` rotation, so turn root motion off in Unity, or the capsule will tip over.
- The front tabard is on `hips`, so it does not swing on its own.
- No blend shapes, no IK, no LODs.
- Smash: the rest pose has the hammer head resting on the ground, so on the way up (frames 40-50) and in the wind-up dip (frame 5) it passes up to 0.06 m under the ground for about 0.2 s. The hit frame is clean.
- Punch: in the third-person view the claw points almost straight at the camera, so it reads smaller there than in the 3/4 view.
