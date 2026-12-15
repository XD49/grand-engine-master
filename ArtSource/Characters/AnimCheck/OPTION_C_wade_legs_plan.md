# Option C: hand-keyed 2 s wade leg cycle (PLAN, not started)

Status: waiting for the Lead's go. Written 2026-12-10, 23:00.

## Goal
Build one looping 2.0 s leg cycle for the deep-snow wade, on our own rig, keyed by hand in Blender. The approved AI video is the timing and pose reference. This replaces the leg channels that Rokoko could not read from the buried-leg clip. The upper body comes from a conversion if one works, or is keyed in the same pass if not.

## Inputs
- Rig: the A2b armature (`A2b/BodyA2b.fbx`, Humanoid bone names: Hips, Left_UpperLeg, Left_LowerLeg, Left_Foot, Left_Toes, ...).
- Timing reference: `_ref/gen/w14_snow_plain_s11.mp4` (approved: about 1.0 s per step, heavy lean, arms out).
- Pose reference for the leg shapes the snow hides: `w14c_B_plain_s33` (legs visible, high knee lift, same timing).

## Cycle (30 fps, 60 frames, in place)
One step is 30 frames; the left step is frames 0–30, the right step mirrors it at 30–60.

| Frame | Pose (left leg leading) |
|---|---|
| 0 | Left plant: left foot down at the bottom of the hole. The right leg trails, hip extended, toes dragging. |
| 8 | Right knee drives up: right hip flexes about 80°, knee bent about 100°, foot lifted clear of the snow line. |
| 15 | Passing: the right thigh is near horizontal, the shin hangs, the pelvis is highest. |
| 22 | Reach: the right shin swings forward, the knee opens to about 40°. |
| 30 | Right plant: the foot plunges down, and the body drops about 6 cm and rolls toward the planted leg. |

- **Pelvis:** bob about 6 cm, roll ±5° toward the stance leg, yaw ±6° with the swing leg. The forward lean of 25–30° stays on the spine, not the pelvis.
- **Trailing leg:** the foot drags (toes down) for the first third of the swing, which sells the snow resistance.
- **Depth:** the feet plant on the hard ground under the snow. The knee lift sets how deep the snow looks. I'll make two variants from one cycle: knee-deep (hip flexion about 65°) and thigh-deep (about 85°), by scaling the swing-leg hip and knee curves.
- **Root motion:** none in the clip. I'll give the forward speed separately (about 0.35 m/s thigh-deep, about 0.5 m/s knee-deep, read from the reference) so the game's foot code or mover drives it.

## Steps and time (about 3–4 h)
1. Trace the reference: sheet the approved clip every 1/16 s, mark the four key poses, and measure hip and knee angles on the visible-leg take. (30 min)
2. Key the left step, mirror it to the right, and close the loop. Bezier curves with a slow lift and a fast plunge. (1.5 h)
3. Pelvis and trailing drag; check for feet sliding at the plants. (45 min)
4. Make the depth variants and check them with the mesh skinned (A2b): watch for knee pops and coat stretch at high flexion. (30 min)
5. Export: an FBX with the clip only (`Wade_Legs_KneeDeep_2s`, `Wade_Legs_ThighDeep_2s`). Gate sheet and an Eevee side-by-side MP4 against the reference. (30 min)

## Risks (cons first)
- Hand keys look stiff without polish. A 3–4 h pass gives a solid block-out, not mocap-grade weight.
- Mixed with a converted upper body, the timing must match exactly (cycle 2.0 s, step 1.0 s) or it will look like two animations.
- The game's foot code must not also fight the legs. The Coder decides which drives what; this clip assumes it plays as-is on the legs.
- The coat skinning on A2b stretches at hip flexion above about 85° (round 5 measured up to 31 cm edges at the high-knee pose). The thigh-deep variant may show it.

Nothing is delivered into Unity; the Coder imports.
