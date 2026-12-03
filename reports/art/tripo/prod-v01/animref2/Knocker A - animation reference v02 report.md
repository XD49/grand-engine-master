# Knocker A: animation reference v02 (concept pose start + model comparison)

The director's note on v04: start from the pose, match the first concept, try other image-to-video models, and check the videos before any animation is made.
**This round stops at the videos.** No animation or retargeting was made from them.

## 1. The pose (Blender, Eevee)
- `knocker_concept_pose_v01.py` poses the rigged Knocker A (from `PH_KnockerA_anim_v04.blend`, not saved) to match `reports/art/codex/codex_knocker_a_pose_artpass_v02.png`:
  - wide straddle with the knees a little bent and the feet re-planted on the ground (0.000 m gap)
  - hammer arm held out and up to its side
  - body leaning forward
  - claw low and forward, with the piston forearm retracted
- Stills (960 px, flat grey): `start_pose_{side,front,threeq,tp}_v01.png`.
  - `tp` is the third-person view: eye height, behind a Master stand-in.
  - Side is the hammer side, so the hammer points at the camera.
- Comparison with the concept: `pose_vs_concept_v01.png`.
- Punch end frame: `knocker_punch_endpose_v02.py` → `end_punch_*_v02.png`.
  - Same pose with the claw punched forward-out and the piston fired (v04 values: forearm slid +0.244 m, a 0.5 m stroke).
  - v02 aims the arm outward so the punch reads in 3/4.

## 2. Wan 2.2 TI2V 5B from the new stills (2 s clips, three views)
- `comfy_wan_ref_v02.py`: smash, punch and walk × front, 3/4 and third person, seeds 118–126.
- Output: `refs/`, with the side-by-side view GIFs and a contact sheet in `sbs_v02/`.

## 3. Model comparison (the director's test)
All three models got the same 3/4 start still, the same prompts and the same seed per move (smash 201, punch 202, walk 203), at 480 × 480 for 5 s each.
- Driver: `comfy_video_compare_v03.py`.
- Clips: `refs3/` (mp4 + job.json per clip).
- Sheets: `compare_v03/compare_{smash,punch,walk}_v03s.gif` (+ `.mp4`), `compare_contact_v03.png` and `compare_log_v03.md`.
- The end frame (the punch pose) was used where the model supports it: Wan 14B (WanFirstLastFrameToVideo) and LTX-2.3 (LTXVAddGuide on the last frame, as in the official ComfyUI First-Last-Frame LTX-2.3 blueprint). The 5B latent node has no end-frame input.

| move | Wan 2.2 TI2V 5B (fp16) | Wan 2.2 I2V 14B (fp8 + 4-step LoRA) | LTX-2.3 22B distilled (fp8) |
|---|---|---|---|
| smash | poor: the hammer comes off and lies on the ground | **best**: raises the hammer, smashes the ground, recovers to the start pose | lifts the hammer and holds it; never smashes |
| punch | broken: a room appears in the background and the hammer morphs | **best**: the body stays put and the claw fires out to the end pose (subtle) | the hammer waves about; the end pose is reached at the end |
| walk | barely moves | legs step, but it turns toward the camera | walks toward the camera and grows in frame (dolly-like) |

**My read: Wan 2.2 14B is the most reliable for this creature**, clearly so on smash and punch. None of the walks are usable yet: they all turn or approach the camera. A walk-in-place prompt or an end frame would be the next try. The director decides.

Per-clip minutes and peak VRAM are in `compare_v03/compare_log_v03.md`. Every model peaks at 7.3–7.9 GB of the 3070's 8 GB, using RAM offload.

## Downloads (director approved: "try both Wan 14B and LTX-2.3")
I used official fp8 safetensors, not GGUF. The GGUF loader is a third-party custom node (city96/ComfyUI-GGUF), which is outside the "official ComfyUI or model maker" rule. The fp8 files run on core ComfyUI 0.21.1 nodes, so **no custom nodes were installed**. Each model is in its own folder.

| file | source (Hugging Face) | size | folder |
|---|---|---|---|
| wan2.2_i2v_high_noise_14B_fp8_scaled | Comfy-Org/Wan_2.2_ComfyUI_Repackaged (official ComfyUI repack of Wan-AI/Wan2.2-I2V-A14B) | 14.3 GB | D:\ComfyUI-models\diffusion_models\wan22_14b_fp8 |
| wan2.2_i2v_low_noise_14B_fp8_scaled | same | 14.3 GB | same |
| wan_2.1_vae | same | 0.25 GB | D:\ComfyUI-models\vae\wan21_vae |
| wan2.2_i2v_lightx2v_4steps_lora_v1 high + low | same | 2 × 1.23 GB | Documents\ComfyUI\models\loras\wan22_14b_lightx2v |
| ltx-2.3-22b-distilled-fp8 | Lightricks/LTX-2.3-fp8 (model maker) | 29.5 GB | D:\ComfyUI-models\checkpoints\ltx23_fp8 |
| gemma_3_12B_it_fp8_scaled (LTX text encoder) | Comfy-Org/ltx-2 | 13.2 GB | D:\ComfyUI-models\text_encoders\gemma3_12b_fp8 |

The total is about 74 GB. The Wan first+last-frame mode uses the same I2V 14B weights, so no extra download was needed for it.

**Licences:**
- Wan 2.2: Apache 2.0.
- LTX-2.3: LTX-2 Community License Agreement (github.com/Lightricks/LTX-2/blob/main/LICENSE-2). Free use; a paid agreement is needed above $10M annual revenue. Recorded only.
- Gemma 3 text encoder: Gemma Terms of Use.
- lightx2v LoRAs: from the Comfy-Org repack (Apache 2.0 upstream).

No credits were used and no paid services (Kling, Tripo, Meshy) were touched.

## GPU log (window released until Fri 12:00 +07)
| run | what | GPU minutes |
|---|---|---|
| Blender Eevee | pose stills + punch end frame + quick tests | ~3 |
| Wan 5B 2 s clips | 9 clips, 49 frames, 30 steps | 16.8 |
| Comparison | 9 clips, 5 s (Wan 5B, Wan 14B, LTX-2.3) | 56.5 |
| Blender Eevee | logistics mock-up v02 (JOB B), 3 × 75 frames + tests | ~3 |
| **total** | ComfyUI was up from 23:19 to 00:34 (+07) and is now stopped | **~79** |

## GM review, round 1 (2026-12-04)
- **APPROVED as a test result:** the pose, and the Wan 2.2 14B smash and punch. Wan 2.2 14B is the pick.
- **Walk: NOT approved, no usable result.** Marked on `compare_v03/compare_contact_v03_gm1.png` and `compare_v03/compare_walk_v03s_gm1.gif` (made by `mark_gm_round1_v03.py`).
- GM's next step for the walk: a side-on or locked camera, or keyframe the walk from the rig.

## v03 idle redo (director's idle pose, 2026-12-04)
Target: the LEFT front figure of `codex_knocker_design3_artpass_v01.png`. The hammer block rests on the floor, the body leans to its own left to carry the heavy right arm, the claw hangs loose, the stance is wide, and nothing is raised.
- `knocker_idle_pose_v03.py`: poses rig v04. Lean 14°, hammer out 30°. The shoulder droop is solved so the hammer block touches the floor (shoulder_R -32.3°, hips +0.077 m). Writes `idle_pose_{front,threeq,side,tp}_v03.png` and `.json`.
- `idle_v04/pose_vs_concept_idle_v03.png`: the concept next to the rig front, 3/4 and side.
- Wan 2.2 14B only (`comfy_video_idle_v04.py`). The idle is both the start frame and the end frame:

| clip | GPU min | result |
|---|---|---|
| smash s301 (3/4) | 5.67 | lifts, smashes, returns to idle: good |
| punch s302 (3/4) | 6.59 | claw jabs forward and returns to idle: subtle |
| walk s303 (side, start frame only) | 6.01 | FAILED: turns to face the camera |
| walk s304 (side, idle as start and end, walk-in-place prompt) | 2.92 | stays side-on, legs step in place, no travel |

- Blender pose and renders: about 1 min.
- Outputs: `idle_v04/wan14b_{smash,punch,walk}_idle_v04.gif/.mp4`, `wan14b_idle_contact_v04.png`, `wan14b_walk_side_s304.gif/.mp4` and `_contact.png`.

### GM review, round 1 (2026-12-04): APPROVED for the board
- Idle: matches design3's left figure. It reads as a heavy, lazy brute until it wakes.
- Smash: approved. This is the clearest result and the timing reference.
- Punch: approved as a reference. When it is animated, push the anticipation (a small pull-back) and add a hold at full reach.
- Walk: this is a rig keyframe job. s303 = no usable result. s304 is kept only as a weight and stride-timing reference (walk-in-place, side-on).
- Marked sheets: `idle_v04/wan14b_idle_contact_v04_gm1.png`, `idle_v04/wan14b_walk_side_s304_contact_gm1.png`.

## v05 idle fix: both feet planted (director, 2026-12-04)
The director's note on v04 was that the right foot was lifted, and an idle can't have a foot off the ground. Cause: v03/v04 planted only the lower of the two feet (one min over both), so the right foot floated.
- `knocker_idle_pose_v05.py`: each foot is solved on its own. The hammer-side right leg stays straight and takes the weight. The left knee bends 27° forward until its sole reaches the floor. Rig v04 has no ankle bone, so each shin's world tilt is cancelled and the whole sole sits flat. Hips -0.097 m, shoulder_R -26.6°, hammer block resting on the floor (-0.02 m). Everything else matches the v03 pose.
- **Breathing idle loop:** 3 s, 90 frames @ 30 fps. Only the upper body moves (spine, head and claw); legs and hips are locked. The hammer shoulder is re-solved every frame so the block stays resting on the floor.
- **Feet checked on every frame** (`idle_v05/feet_check_v05.json`): foot gap 0.000 m on both feet, and the soles are flat (no lift beyond the sole's own 4 cm unevenness at rest) in 90 of 90 frames.
- **Wan 2.2 14B re-run** from the fixed 3/4 idle as start and end frame (`comfy_video_idle_v05.py`, same settings as v04, prompt adds "both feet planted flat"):
  - smash s501: 3.76 GPU min
  - punch s502: 2.42 GPU min
  - Clips (job.json + mp4) are in `refs5/`.
- **Outputs (`idle_v05/`):**
  - `knocker_idle_v05_sheet.png`
  - `knocker_idle_loop_v05.gif/.mp4`
  - `wan14b_{smash,punch}_idle_v05.gif/.mp4`
  - `idle_pose_{front,threeq,side,tp}_v05.png`
- v04 is kept unchanged. The walk is still a rig keyframe job (GM round 1), so it was not re-run.
