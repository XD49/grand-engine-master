# Knocker director reference v01 (log)

**Brief.** This is the director's own request, through the Lead. The director is building the Knocker themself and needs a clean reference of THEIR image, `_codex/director_ref/knocker_director_ref_v01.jpg`:
1. a high-res clean version of the exact pose, 2048 px or more;
2. a front / side / back sheet at the same scale and height, with a 1.8 m man and a flat light grey background.

The method is Codex image gen (approved; no GPU, no credits), at most 10 images.

**Run.** 4 images (out of the 10 allowed). Each prompt attaches the director's image and describes only the picture: no names, studio or paths.

| Raw (in `_codex/`, untracked) | What | Used? |
|---|---|---|
| `kdref_hires_a_v01.png` 1024x1536 | Redraw: same pose, framing and soldiers, dark night-blue background | **Yes**: the hi-res. Closest match to the director's image (pose, parts, colours, scale about 3.3x the soldiers). |
| `kdref_hires_b_v01.png` 1024x1536 | Same pose on light grey, more surface detail | No: the soldier is drawn too big (the creature is only ~2x his height) and as a knight. Kept as a detail read only. |
| `kdref_3view_a_v01.png` 1536x1024 | Front / side / back | No: it came out at the wrong scale (3.6x the man) and the views are less consistent. |
| `kdref_3view_b_v01.png` 1536x1024 | Front / side (hammer-arm side) / back | **Yes**: the 3-view. Same height in all views; 3.06x the man, so about 5.5 m to the spike tips. |

Prompts are in `_codex/prompt_kd1..kd4.txt` and the Codex logs in `_codex/log_kd*.txt`. The script is `knocker_dir.ps1`, in the session scratchpad.

## Outputs (`compose_v01.py`)
- **`knocker_director_hires_v01.png` (2048x3072):** the pick, upscaled 2x (Lanczos), with an AI label strip. Codex outputs at most 1536 px on the long side, so the upscale adds no detail.
- **`knocker_director_3view_v01.png` (3072x2048):**
  - the pick, upscaled 2x;
  - view labels (FRONT, SIDE from the hammer-arm side, BACK);
  - height lines: ground, 1.8 m, and the spike tips at about 5.5 m;
  - the pose note and an AI label.
- **Pose:** relaxed, arms hanging as in the director's image. The hammer head rests on the ground, and the claw hand hangs open.

## Known differences from the director's image
- **The back pack:** the director's image shows it only from the front. The back view is Codex's guess: the drum tank, the spoked wheel, two gears, rods, and a back plate with a torn skirt.
- **The side view:** the hood and the eye slit are hidden behind the hammer arm.
