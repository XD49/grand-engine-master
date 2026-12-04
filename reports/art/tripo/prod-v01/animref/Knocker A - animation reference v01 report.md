# Knocker A: animation from a ComfyUI reference (v01 workflow, anim v03)

Director's ask: make reference videos with ComfyUI first, then animate to match them. The rig is the same 12-bone rig v02. No Tripo or Meshy credits were used, and nothing was downloaded or installed.

## What ran

1. **Start stills**: `knocker_animref_stills_v01.py` renders `start_side_v01.png` and `start_threeq_v01.png` (Eevee, flat grey background, rest pose). They are cropped tighter to `start_threeqc_v01.png` and `start_sidec_v01.png`, because the uncropped stills melted.
2. **Wan 2.2 TI2V 5B image-to-video** runs through the local ComfyUI HTTP API on 127.0.0.1, using core nodes only (`comfy_wan_ref_v01.py`). Settings: 480x480, 49-81 frames at 24 fps, 30 steps, uni_pc, cfg 5, locked-camera prompt. Each clip took 60-105 s on the RTX 3070 (the first one, with the model load, took 180 s).
   - 15 clips were made in three rounds: `refs/<clip>/<clip>.mp4`. The frame PNGs (213 MB) stay out of git.
3. **Key poses**: `art-knocker-animref-keyposes-v01.png` shows the picked frames with ref @24 fps → @30 fps numbers. Green means used; red means unusable.
4. **Re-key**: `knocker_anim_v03.py` writes `PH_KnockerA_anim_v03.blend` (not in git), `export/KnockerA_anim_v03.fbx` and `stats_anim_v03.json`.
5. **Compare**: `compose_animref_v01.py` writes `sbs/sbs_<action>_v03.mp4` (reference on the left, resampled to 30 fps; ours on the right, through a camera matched to the cropped still) and `art-knocker-anim-v03-contact.png`.

## Which clips were usable

| Move | Clips | Verdict |
|---|---|---|
| smash | s101, s102, s103, s104, s109, s110 | **s109 is usable to f27**: dip forward f4, top f8-16, down f20, contact f24. Then the claw turns into a shield. s103 confirms the overhead-to-ground speed (4-8 frames). s102 shows a side lift but turns away. s101, s104 and s110 melt or flash. |
| death | s108 | **Usable**: a still lead-in to f12, stagger f16, slump f20-36 with the hammer hanging forward, a fast topple f40-48, lands f48 (mild melt), then still. |
| hit | s107, s112, s114 | Not usable: an outside object enters and the body morphs, the clip stays static, or it shows a tiny dip and then turns around. |
| walk | s105, s111, s115 | Not usable: the clip stays static, or the body melts into a four-legged beast. |
| idle | s106, s113 | Static (fine as "breathing", but it gives no information). |

## Changes in v03 (30 fps)

- **smash 0-52** (was 0-48):
  - Forward dip at 5.
  - Overhead top 18-22.
  - The hammer comes **over the top** and down in 8 frames (eased in, then linear into the hit).
  - **HIT at frame 30 (1.00 s). It was 26 in v02, so move the damage/shake event.**
  - Hold to 36, back to rest at 52. The recovery has no usable reference.
- **Found and fixed a v02 bug**: in v02 the hammer went from +125° (wind-up) to -22° (hit), and the quaternion keys took the short way, so the hammer swung **back and under**, not overhead. v03 adds an over-the-top key at 26 and keeps each bone's quaternion sign continuous.
- **death 0-75** (was 0-70): the reference timing with the Wan lead-in dropped.
  - Stagger at 5.
  - Slump 12-34 with the hammer hanging forward.
  - Topple 34-45: 11 frames, where v02 took 22 (the reference shows about 10).
  - Lands face down at 45, bounce at 49, still from 53.
  - The root rotation still carries the fall, so keep root motion off in Unity.
- **walk, idle, hit_react**: unchanged from v02. The clip names are unchanged, so the Unity controller needs no rename.
- FBX settings are the same as v02 (-Z forward / Y up, FBX_SCALE_ALL, no leaf bones, all actions baked). It still uses `export/T_KnockerA_rig_v02.png` and `_emit.png`, because the mesh and texture did not change.

## Did the reference help?

- **Partly.** Wan 2.2 5B gave real timing for the two big one-shot moves:
  - **Smash**: the anticipation dip, the hold at the top and the speed of the slam. It also exposed the v02 underarm swing, which no one had caught.
  - **Death**: a fast topple after a long slump.
- **It did not help** with cyclic or small moves. Over 8 clips, walk, idle and hit were static or melted the body.
- Every clip drifts off-model after 1-2 seconds: extra parts, turning around, melting. So use only the first part of a clip for timing, never for the shape of the poses.
- **Worth keeping** for big one-shot actions. For walk cycles and hit reacts, hand-keying, or a real-footage reference, is faster.

Not checked: the v03 FBX has not been imported into Unity. The side-by-side for death crops the body once it is on the ground, because the camera matches the tight start still.

## Anim v04 (after Home's Unity test of v03)

- **Hammer sink fixed.** Measured on the skinned mesh, v03 sank the hammer 0.49 m at the hit (Home saw 0.48 m). The v03 crouch also pushed both feet 0.49 m under the ground. The v04 hit pose stands straight with the feet re-planted, and the hammer head stops 0.02 m above the ground, 1.44 m in front. Hit frame 30, 0-52, 1.73 s: unchanged. See `art-knocker-anim-v04-hitfix.png`.
- **New `punch` (2nd attack), 0-40, hit frame 18 (0.60 s), claw tip 2.30 m in front.**
  - Reference: `refs/punch_threeqc_s117`. s116 turned and morphed by f6. s117 has a draw-back at f6-12, the arm out at f12-14, a hold, and a pull-back at f42-46; it breaks up from f47.
  - Ours: draw-back to 12, aim near horizontal at 15, then the forearm fires out 0.5 m like a piston (15-18), holds to 24, and is back at rest by 40. The reference hold (1 s) was cut short for play.
  - Compare: `sbs/sbs_punch_v04.gif` (reference | ours 3/4 | third person).
- **Walk unchanged.** At 1.33x it is a 1.0 s loop covering 2.4 m/s with the same stride, so there is no foot slide. See `sbs/walk_133x_v04.gif`.
- **Third-person shot** (new Locked rule): every v04 sheet has a 28 mm camera at eye height (1.7 m), behind a 1.8 m Master stand-in standing 2.6 m in front of the Knocker.
- **Left as is:** the hammer passes up to 0.06 m under the ground near the rest pose (wind-up frame 5, recovery frames 40-50), because the rest pose has the head on the ground. Outward-swing keys were tried and jittered, so they were dropped.
- Export: `export/KnockerA_anim_v04.fbx` (6 actions, same settings). Not checked in Unity.
