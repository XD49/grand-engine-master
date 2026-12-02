# Knocker A, production v01: export checklist

Source: the director's Tripo Studio model (`studio-director-v01`), cleaned, rigged and animated by hand in Blender 5.1. No Tripo or Meshy credits.

## Files (all out of git; the Office Lead decides how they reach the Unity coder)

- `reports/art/tripo/prod-v01/export/KnockerA_rig_v02.fbx`: armature + mesh + all 5 actions
- `reports/art/tripo/prod-v01/export/T_KnockerA_rig_v02.png`: albedo atlas (the FBX names it by file name only, so keep it beside the FBX)
- `reports/art/tripo/prod-v01/export/T_KnockerA_rig_v02_emit.png`: emission mask (only the slit, #FF3B2E; black elsewhere)
- Source: `prod-v01/PH_KnockerA_rig_v02.blend` (rig and actions), `prod-v01/PH_KnockerA_prod_clean_v01.blend` (step 1)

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

## Actions (30 fps; Blender's importer shows each range one frame later, starting at 1)

| Action | Frames | Length | Loop | Notes |
|---|---|---|---|---|
| idle | 0-60 | 2.00 s | yes | breathing sway, loop |
| walk | 0-40 | 1.33 s | yes | in place, 2 steps per loop, about 1.2 m per step; feet contact at 0 (right fwd) and 20 (left fwd) |
| smash | 0-48 | 1.60 s | no | hit frame 26 (0.87 s): hammer head on the ground in front of the right foot; wind-up top at 16 |
| hit_react | 0-20 | 0.67 s | no | hit from the front; peak at 4 |
| death | 0-70 | 2.33 s | no | staggers back, knees buckle at 24, falls forward on its face at 46, small bounce, still from 58 |

**Hit frame: smash frame 26 (0.867 s)**. Put the damage or shake event here. The wind-up top is at frame 16; the swing eases in, so it speeds up into the hit.

Walk is in place (no root motion); the root and hips stay over the origin. Drive the move speed from code: each step is about 1.2 m (thigh swing +/-20 deg on a 1.8 m leg), 2 steps per 1.33 s loop, so about 1.8 m/s keeps the feet from sliding.

## Known limits

- The death fall uses `root` rotation, so turn root motion off in Unity, or the capsule will tip over.
- The front tabard is on `hips`, so it does not swing on its own.
- No blend shapes, no IK, no LODs.
